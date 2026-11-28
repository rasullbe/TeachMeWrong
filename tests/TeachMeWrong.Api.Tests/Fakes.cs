using System.Linq.Expressions;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Repositories;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public AppDbContext Context => null!;
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(0);
    }

    public Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> BeginTransactionAsync(
        CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public void Dispose()
    {
    }
}

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly Dictionary<long, User> _users;

    public FakeUserRepository(params User[] users)
    {
        _users = users.ToDictionary(user => user.UserId);
    }

    public Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.GetValueOrDefault(id));

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<User>>(_users.Values.ToList());

    public Task<IReadOnlyList<User>> FindAsync(Expression<Func<User, bool>> predicate, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<User>>(_users.Values.AsQueryable().Where(predicate).ToList());

    public Task<User> AddAsync(User entity, CancellationToken cancellationToken = default)
    {
        _users[entity.UserId] = entity;
        return Task.FromResult(entity);
    }

    public Task AddRangeAsync(IEnumerable<User> entities, CancellationToken cancellationToken = default)
    {
        foreach (var entity in entities)
        {
            _users[entity.UserId] = entity;
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(User entity, CancellationToken cancellationToken = default)
    {
        _users[entity.UserId] = entity;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(User entity, CancellationToken cancellationToken = default)
    {
        _users.Remove(entity.UserId);
        return Task.CompletedTask;
    }

    public IQueryable<User> Query() => _users.Values.AsQueryable();

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Values.FirstOrDefault(u =>
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Values.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));

    public Task<User?> GetUserWithProgressAsync(long userId, CancellationToken cancellationToken = default) =>
        GetByIdAsync(userId, cancellationToken);

    public Task<User?> GetUserWithAchievementsAsync(long userId, CancellationToken cancellationToken = default) =>
        GetByIdAsync(userId, cancellationToken);
}

internal sealed class FakeGamificationRepository : IGamificationRepository
{
    public List<ExperienceAward> Awards { get; } = [];
    public List<UserAchievement> UserAchievements { get; } = [];
    public List<Achievement> Achievements { get; } = [];

    public Task<IReadOnlyList<Achievement>> GetAllAchievementsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Achievement>>(Achievements);

    public Task<Achievement?> GetAchievementByIdAsync(long id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Achievements.FirstOrDefault(a => a.AchievementId == id));

    public Task<IReadOnlyList<UserAchievement>> GetUserAchievementsAsync(long userId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<UserAchievement>>(UserAchievements.Where(ua => ua.UserId == userId).ToList());

    public Task<bool> HasAchievementAsync(long userId, long achievementId, CancellationToken cancellationToken = default) =>
        Task.FromResult(UserAchievements.Any(ua => ua.UserId == userId && ua.AchievementId == achievementId));

    public Task AwardAchievementAsync(UserAchievement userAchievement, CancellationToken cancellationToken = default)
    {
        UserAchievements.Add(userAchievement);
        return Task.CompletedTask;
    }

    public Task<bool> HasExperienceAwardAsync(
        long userId,
        ExperienceAwardSource sourceType,
        long sourceId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(Awards.Any(a =>
            a.UserId == userId && a.SourceType == sourceType && a.SourceId == sourceId));

    public Task AwardExperienceAsync(ExperienceAward award, CancellationToken cancellationToken = default)
    {
        award.ExperienceAwardId = Awards.Count + 1L;
        Awards.Add(award);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<User>> GetLeaderboardAsync(int top = 20, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<User>>([]);
}

internal sealed class FakeAccountTokenRepository : IAccountTokenRepository
{
    public List<AccountToken> Tokens { get; } = [];

    public Task AddAsync(AccountToken token, CancellationToken cancellationToken = default)
    {
        token.AccountTokenId = Tokens.Count + 1L;
        Tokens.Add(token);
        return Task.CompletedTask;
    }

    public Task<AccountToken?> FindAsync(string tokenHash, AccountTokenType type, CancellationToken cancellationToken = default) =>
        Task.FromResult(Tokens.FirstOrDefault(t => t.TokenHash == tokenHash && t.TokenType == type));

    public Task<IReadOnlyList<AccountToken>> GetActiveAsync(
        long userId,
        AccountTokenType type,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<AccountToken>>(Tokens
            .Where(t => t.UserId == userId && t.TokenType == type && t.UsedAt == null)
            .ToList());
}

internal sealed class FakeEmailSender : IEmailSender
{
    public bool IsConfigured { get; set; } = true;
    public string? LastTo { get; private set; }
    public string? LastBody { get; private set; }

    public Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        LastTo = toEmail;
        LastBody = htmlBody;
        return Task.CompletedTask;
    }
}

internal sealed class FakeCurrentUserService : ICurrentUserService
{
    public FakeCurrentUserService(long? userId)
    {
        UserId = userId;
    }

    public long? UserId { get; }
    public string? Email => null;
    public string? Role => null;
    public bool IsAuthenticated => UserId.HasValue;
    public bool IsAdmin => false;
}

internal sealed class RecordingCodeExecutionService : ICodeExecutionService
{
    public int CallCount { get; private set; }

    public Task<CodeExecutionResultDto> ExecuteAsync(
        long userId,
        ExecuteCodeRequestDto request,
        CancellationToken cancellationToken)
    {
        CallCount++;
        return Task.FromResult(new CodeExecutionResultDto
        {
            CodeExecutionRunId = 1,
            Language = request.Language,
            Status = "Succeeded",
            ExitCode = 0,
        });
    }

    public Task<IReadOnlyList<CodeExecutorLanguageDto>> GetLanguagesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CodeExecutorLanguageDto>>([]);

    public Task<CodeExecutionResultDto?> GetRunAsync(long userId, long runId, CancellationToken cancellationToken) =>
        Task.FromResult<CodeExecutionResultDto?>(null);
}
