using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;

namespace TeachMeWrong.Api.Services;

public interface ICodeExecutionService
{
    Task<CodeExecutionResultDto> ExecuteAsync(
        long userId,
        ExecuteCodeRequestDto request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<CodeExecutorLanguageDto>> GetLanguagesAsync(CancellationToken cancellationToken);
    Task<CodeExecutionResultDto?> GetRunAsync(long userId, long runId, CancellationToken cancellationToken);
}

public sealed class CodeExecutionService : ICodeExecutionService
{
    private static readonly HashSet<string> AllowedLanguages = new(StringComparer.OrdinalIgnoreCase)
    {
        "csharp", "python", "javascript", "typescript", "java", "go",
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly CodeExecutorSettings _settings;
    private readonly AppDbContext _db;
    private readonly ILogger<CodeExecutionService> _logger;

    public CodeExecutionService(
        IHttpClientFactory httpClientFactory,
        IOptions<CodeExecutorSettings> settings,
        AppDbContext db,
        ILogger<CodeExecutionService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _settings = settings.Value;
        _db = db;
        _logger = logger;
    }

    public async Task<CodeExecutionResultDto> ExecuteAsync(
        long userId,
        ExecuteCodeRequestDto request,
        CancellationToken cancellationToken)
    {
        var language = request.Language.Trim().ToLowerInvariant();
        if (!AllowedLanguages.Contains(language))
        {
            throw new ValidationException($"Unsupported language: {request.Language}.");
        }

        if (string.IsNullOrWhiteSpace(request.Code))
        {
            throw new ValidationException("Code is required.");
        }

        var run = new CodeExecutionRun
        {
            UserId = userId,
            Language = language,
            Code = request.Code,
            Stdin = request.Stdin,
            Status = "Pending",
            TimeoutMs = request.TimeoutMs,
            RequestedAt = DateTimeOffset.UtcNow,
        };
        _db.CodeExecutionRuns.Add(run);
        await _db.SaveChangesAsync(cancellationToken);

        try
        {
            var client = CreateClient();
            var payload = new
            {
                Language = language,
                Code = request.Code,
                Stdin = request.Stdin,
                TimeoutMs = request.TimeoutMs,
            };

            using var response = await client.PostAsJsonAsync("/execute", payload, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var executorResult = JsonSerializer.Deserialize<ExecutorExecuteResult>(body, JsonOptions)
                ?? throw new AppException(
                    "Code executor returned an empty response.",
                    HttpStatusCode.ServiceUnavailable,
                    errorCode: "EXECUTOR_UNAVAILABLE");

            run.Status = executorResult.Status?.ToString() ?? "InfrastructureError";
            run.ExitCode = executorResult.ExitCode;
            run.Stdout = Limit(executorResult.Stdout, 131_072);
            run.Stderr = Limit(executorResult.Stderr, 131_072);
            run.Details = Limit(executorResult.Details, 4_096);
            run.Runner = Limit(executorResult.Runtime, 50);
            run.DurationMs = executorResult.DurationMs;
            run.CompletedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);

            return ToDto(run);
        }
        catch (AppException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Code executor request failed for run {RunId}", run.CodeExecutionRunId);
            MarkFailed(run, "Code executor is unreachable.");
            await _db.SaveChangesAsync(cancellationToken);
            throw new AppException(
                "Code executor is unreachable. Check executor service configuration.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "EXECUTOR_UNAVAILABLE");
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Code executor timed out for run {RunId}", run.CodeExecutionRunId);
            MarkFailed(run, "Code executor timed out.");
            await _db.SaveChangesAsync(cancellationToken);
            throw new AppException(
                "Code execution timed out.",
                HttpStatusCode.GatewayTimeout,
                errorCode: "EXECUTOR_TIMEOUT");
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Invalid executor response for run {RunId}", run.CodeExecutionRunId);
            MarkFailed(run, "Code executor returned an invalid response.");
            await _db.SaveChangesAsync(cancellationToken);
            throw new AppException(
                "Code executor returned an invalid response.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "EXECUTOR_BAD_RESPONSE");
        }
    }

    public async Task<IReadOnlyList<CodeExecutorLanguageDto>> GetLanguagesAsync(CancellationToken cancellationToken)
    {
        try
        {
            var client = CreateClient();
            return await client.GetFromJsonAsync<List<CodeExecutorLanguageDto>>("/languages", JsonOptions, cancellationToken)
                   ?? [];
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogError(ex, "Unable to read code executor languages");
            throw new AppException(
                "Code executor is unavailable.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "EXECUTOR_UNAVAILABLE");
        }
    }

    public async Task<CodeExecutionResultDto?> GetRunAsync(
        long userId,
        long runId,
        CancellationToken cancellationToken)
    {
        var run = await _db.CodeExecutionRuns
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.CodeExecutionRunId == runId && item.UserId == userId, cancellationToken);
        return run is null ? null : ToDto(run);
    }

    private static CodeExecutionResultDto ToDto(CodeExecutionRun run) => new()
    {
        CodeExecutionRunId = run.CodeExecutionRunId,
        Language = run.Language,
        Status = run.Status,
        ExitCode = run.ExitCode,
        Stdout = run.Stdout,
        Stderr = run.Stderr,
        DurationMs = run.DurationMs,
        Details = run.Details,
        Runner = run.Runner,
        RequestedAt = run.RequestedAt,
        CompletedAt = run.CompletedAt,
    };

    private HttpClient CreateClient()
    {
        if (string.IsNullOrWhiteSpace(_settings.SharedSecret) ||
            _settings.SharedSecret.Equals("CHANGE_ME", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException(
                "Code executor is not configured.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "EXECUTOR_NOT_CONFIGURED");
        }

        var client = _httpClientFactory.CreateClient("CodeExecutor");
        client.BaseAddress = new Uri(_settings.BaseUrl.TrimEnd('/') + "/");
        client.DefaultRequestHeaders.Remove("X-Executor-Key");
        client.DefaultRequestHeaders.Add("X-Executor-Key", _settings.SharedSecret);
        return client;
    }

    private static void MarkFailed(CodeExecutionRun run, string details)
    {
        run.Status = "InfrastructureError";
        run.Details = details;
        run.CompletedAt = DateTimeOffset.UtcNow;
    }

    private static string Limit(string? value, int max) =>
        value is null ? string.Empty : value.Length <= max ? value : value[..max];

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
    };

    private sealed class ExecutorExecuteResult
    {
        public string? Language { get; set; }
        public string? Status { get; set; }
        public int ExitCode { get; set; }
        public string? Stdout { get; set; }
        public string? Stderr { get; set; }
        public long DurationMs { get; set; }
        public string? Details { get; set; }
        public string? Runtime { get; set; }
    }
}
