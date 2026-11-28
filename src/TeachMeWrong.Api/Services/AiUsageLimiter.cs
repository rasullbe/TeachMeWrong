using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;

namespace TeachMeWrong.Api.Services;

/// <summary>
/// One reservation = one accepted AI operation. Request counters are incremented before the provider call;
/// real token counters are added after the call so fallback responses are counted too.
/// </summary>
public sealed record AiQuotaReservation(
    long UserId,
    AiUsageOperation Operation,
    AiUsageProvider Provider,
    DateOnly UtcDate,
    DateTimeOffset MinuteStartUtc,
    bool IsActive)
{
    public static AiUsageProvider ProviderFor(AiUsageOperation operation) =>
        operation == AiUsageOperation.Assessment
            ? AiUsageProvider.Examiner
            : AiUsageProvider.Teacher;

    public static AiQuotaReservation Create(long userId, AiUsageOperation operation, bool isActive)
    {
        var now = DateTimeOffset.UtcNow;
        return new AiQuotaReservation(
            userId,
            operation,
            ProviderFor(operation),
            DateOnly.FromDateTime(now.UtcDateTime),
            TruncateToMinute(now),
            isActive);
    }

    public static DateTimeOffset TruncateToMinute(DateTimeOffset value) =>
        new(value.Year, value.Month, value.Day, value.Hour, value.Minute, 0, TimeSpan.Zero);

    public static DateTimeOffset StartOfDay(DateOnly date) =>
        new(date.Year, date.Month, date.Day, 0, 0, 0, TimeSpan.Zero);
}

public interface IAiUsageLimiter
{
    Task<AiQuotaReservation> ReserveAsync(
        long userId,
        AiUsageOperation operation,
        CancellationToken cancellationToken = default);

    Task CompleteAsync(
        AiQuotaReservation reservation,
        int inputTokens,
        int outputTokens,
        CancellationToken cancellationToken = default);
}

public sealed class AiUsageLimiter : IAiUsageLimiter
{
    // Process gate plus a PostgreSQL advisory lock keep read-check-increment atomic across instances.
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private const long QuotaLockKey = 8172635445362718L;

    private readonly AppDbContext _db;
    private readonly AiUsageLimitSettings _settings;
    private readonly bool _enforceQuota;

    public AiUsageLimiter(
        AppDbContext db,
        IOptions<AiUsageLimitSettings> options,
        IWebHostEnvironment environment)
    {
        _db = db;
        _settings = options.Value;
        // The kill switch is dev-only; production always enforces quotas.
        _enforceQuota = _settings.Enabled || environment.IsProduction();
    }

    public async Task<AiQuotaReservation> ReserveAsync(
        long userId,
        AiUsageOperation operation,
        CancellationToken cancellationToken = default)
    {
        if (!_enforceQuota)
        {
            return AiQuotaReservation.Create(userId, operation, isActive: false);
        }

        if (userId <= 0)
        {
            throw new UnauthorizedException("AI features require an authenticated user.");
        }

        await Gate.WaitAsync(cancellationToken);
        try
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
                await _db.Database.ExecuteSqlRawAsync(
                    "SELECT pg_advisory_xact_lock({0})",
                    new object[] { QuotaLockKey },
                    cancellationToken);

                var reservation = AiQuotaReservation.Create(userId, operation, isActive: true);
                var now = DateTimeOffset.UtcNow;
                var minute = AiQuotaReservation.TruncateToMinute(now);
                var dayStart = AiQuotaReservation.StartOfDay(reservation.UtcDate);

                var role = await _db.Users
                    .AsNoTracking()
                    .Where(u => u.UserId == userId)
                    .Select(u => u.Role)
                    .FirstOrDefaultAsync(cancellationToken);

                if (role == null)
                {
                    throw new UnauthorizedException("AI features require an existing user account.");
                }

                var privileged = IsPrivileged(role);

                var dailyRows = await _db.UserAiUsagesDaily
                    .Where(x => x.UserId == userId && x.UtcDate == reservation.UtcDate)
                    .ToListAsync(cancellationToken);

                var operationRow = dailyRows.FirstOrDefault(x => x.OperationType == operation);
                var operationCount = operationRow?.Count ?? 0;
                var totalCount = dailyRows.Sum(x => x.Count);

                var operationLimit = GetUserOperationLimit(operation, privileged);
                var totalLimit = privileged
                    ? _settings.PrivilegedTotalOperationsPerDay
                    : _settings.FreeTotalOperationsPerDay;

                if (operationCount >= operationLimit)
                {
                    throw QuotaError(
                        $"{operation} daily limit",
                        operationLimit,
                        dayStart.AddDays(1),
                        SecondsUntilUtcMidnight(now));
                }

                if (totalCount >= totalLimit)
                {
                    throw QuotaError(
                        "total AI operations per day",
                        totalLimit,
                        dayStart.AddDays(1),
                        SecondsUntilUtcMidnight(now));
                }

                var globalDay = await FindGlobalAsync(reservation.Provider, AiUsageWindow.Day, dayStart, cancellationToken);
                var globalMinute = await FindGlobalAsync(reservation.Provider, AiUsageWindow.Minute, minute, cancellationToken);

                var (dayRequestLimit, dayTokenLimit, minuteRequestLimit, minuteTokenLimit) =
                    GetGlobalLimits(reservation.Provider);

                var dayTokens = Tokens(globalDay);
                var minuteTokens = Tokens(globalMinute);

                if ((globalDay?.Requests ?? 0) >= dayRequestLimit)
                {
                    throw QuotaError(
                        $"{reservation.Provider} global requests per day",
                        dayRequestLimit,
                        dayStart.AddDays(1),
                        SecondsUntilUtcMidnight(now));
                }

                if (dayTokens >= dayTokenLimit)
                {
                    throw QuotaError(
                        $"{reservation.Provider} global tokens per day",
                        dayTokenLimit,
                        dayStart.AddDays(1),
                        SecondsUntilUtcMidnight(now));
                }

                if ((globalMinute?.Requests ?? 0) >= minuteRequestLimit)
                {
                    throw QuotaError(
                        $"{reservation.Provider} global requests per minute",
                        minuteRequestLimit,
                        minute.AddMinutes(1),
                        SecondsUntilNextMinute(now));
                }

                if (minuteTokenLimit > 0 && minuteTokens >= minuteTokenLimit)
                {
                    throw QuotaError(
                        $"{reservation.Provider} global tokens per minute",
                        minuteTokenLimit,
                        minute.AddMinutes(1),
                        SecondsUntilNextMinute(now));
                }

                if (operationRow == null)
                {
                    _db.UserAiUsagesDaily.Add(new UserAiUsageDaily
                    {
                        UserId = userId,
                        UtcDate = reservation.UtcDate,
                        OperationType = operation,
                        Count = 1
                    });
                }
                else
                {
                    operationRow.Count++;
                }

                if (globalDay == null)
                {
                    _db.GlobalAiUsages.Add(new GlobalAiUsage
                    {
                        Provider = reservation.Provider,
                        Window = AiUsageWindow.Day,
                        WindowStartUtc = dayStart,
                        Requests = 1
                    });
                }
                else
                {
                    globalDay.Requests++;
                }

                if (globalMinute == null)
                {
                    _db.GlobalAiUsages.Add(new GlobalAiUsage
                    {
                        Provider = reservation.Provider,
                        Window = AiUsageWindow.Minute,
                        WindowStartUtc = minute,
                        Requests = 1
                    });
                }
                else
                {
                    globalMinute.Requests++;
                }

                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return reservation;
            });
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task CompleteAsync(
        AiQuotaReservation reservation,
        int inputTokens,
        int outputTokens,
        CancellationToken cancellationToken = default)
    {
        if (!reservation.IsActive || !_enforceQuota)
        {
            return;
        }

        await Gate.WaitAsync(cancellationToken);
        try
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
                await _db.Database.ExecuteSqlRawAsync(
                    "SELECT pg_advisory_xact_lock({0})",
                    new object[] { QuotaLockKey },
                    cancellationToken);

                var dayStart = AiQuotaReservation.StartOfDay(reservation.UtcDate);

                var globalDay = await FindGlobalAsync(reservation.Provider, AiUsageWindow.Day, dayStart, cancellationToken);
                var globalMinute = await FindGlobalAsync(
                    reservation.Provider,
                    AiUsageWindow.Minute,
                    reservation.MinuteStartUtc,
                    cancellationToken);

                var input = Math.Max(0, inputTokens);
                var output = Math.Max(0, outputTokens);

                if (globalDay != null)
                {
                    globalDay.InputTokens += input;
                    globalDay.OutputTokens += output;
                }

                if (globalMinute != null)
                {
                    globalMinute.InputTokens += input;
                    globalMinute.OutputTokens += output;
                }

                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            });
        }
        finally
        {
            Gate.Release();
        }
    }

    private Task<GlobalAiUsage?> FindGlobalAsync(
        AiUsageProvider provider,
        AiUsageWindow window,
        DateTimeOffset windowStartUtc,
        CancellationToken cancellationToken) =>
        _db.GlobalAiUsages.FirstOrDefaultAsync(
            x => x.Provider == provider &&
                 x.Window == window &&
                 x.WindowStartUtc == windowStartUtc,
            cancellationToken);

    private int GetUserOperationLimit(AiUsageOperation operation, bool privileged) => operation switch
    {
        AiUsageOperation.Assessment => privileged
            ? _settings.PrivilegedAssessmentsPerDay
            : _settings.FreeAssessmentsPerDay,
        AiUsageOperation.LessonGeneration => privileged
            ? _settings.PrivilegedLessonGenerationsPerDay
            : _settings.FreeLessonGenerationsPerDay,
        AiUsageOperation.Explanation => privileged
            ? _settings.PrivilegedExplanationsPerDay
            : _settings.FreeExplanationsPerDay,
        _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, null)
    };

    private (int DayRequests, int DayTokens, int MinuteRequests, int MinuteTokens) GetGlobalLimits(
        AiUsageProvider provider) => provider == AiUsageProvider.Examiner
            ? (
                _settings.GlobalAssessmentsPerDay,
                _settings.GlobalAssessmentTokensPerDay,
                _settings.GlobalAssessmentRequestsPerMinute,
                _settings.GlobalAssessmentTokensPerMinute)
            : (
                _settings.GlobalTeacherRequestsPerDay,
                _settings.GlobalTeacherTokensPerDay,
                _settings.GlobalTeacherRequestsPerMinute,
                0);

    private static int Tokens(GlobalAiUsage? usage) => usage == null ? 0 : usage.InputTokens + usage.OutputTokens;

    private static bool IsPrivileged(string? role) =>
        string.Equals(role, Roles.Admin.ToString(), StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, Roles.Owner.ToString(), StringComparison.OrdinalIgnoreCase);

    private AiQuotaExceededException QuotaError(
        string scope,
        int limit,
        DateTimeOffset resetsAtUtc,
        int retryAfterSeconds)
    {
        var retry = retryAfterSeconds > 0 ? retryAfterSeconds : Math.Max(1, _settings.RetryAfterSeconds);
        return new AiQuotaExceededException(
            $"AI quota exceeded: {scope} is {limit}. Resets at {resetsAtUtc:u}.",
            retry,
            new { scope, limit, resetsAtUtc });
    }

    private static int SecondsUntilUtcMidnight(DateTimeOffset now)
    {
        var nextMidnight = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.Zero).AddDays(1);
        return Math.Max(1, (int)Math.Ceiling((nextMidnight - now).TotalSeconds));
    }

    private static int SecondsUntilNextMinute(DateTimeOffset now)
    {
        var elapsedInMinute = TimeSpan.FromTicks(now.TimeOfDay.Ticks % TimeSpan.TicksPerMinute);
        return Math.Max(1, (int)Math.Ceiling((TimeSpan.FromMinutes(1) - elapsedInMinute).TotalSeconds));
    }
}
