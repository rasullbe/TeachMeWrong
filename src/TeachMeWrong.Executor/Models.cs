using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Executor;

public sealed class ExecuteRequest
{
    [Required]
    [MaxLength(40)]
    public string Language { get; set; } = string.Empty;

    [Required]
    [MaxLength(200_000)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(16_384)]
    public string? Stdin { get; set; }

    [Range(1000, 30_000)]
    public int TimeoutMs { get; set; } = 10_000;
}

public enum ExecutionStatus
{
    Succeeded,
    CompilationError,
    RuntimeError,
    TimedOut,
    OutputLimitExceeded,
    InfrastructureError,
    UnsupportedLanguage,
}

public sealed class ExecuteResult
{
    public string Language { get; set; } = string.Empty;
    public ExecutionStatus Status { get; set; }
    public int ExitCode { get; set; }
    public string Stdout { get; set; } = string.Empty;
    public string Stderr { get; set; } = string.Empty;
    public long DurationMs { get; set; }
    public string Details { get; set; } = string.Empty;
    public string Runtime { get; set; } = string.Empty;
}

public sealed record LanguageInfo(
    string Name,
    string DisplayName,
    bool Available,
    string? UnavailableReason);
