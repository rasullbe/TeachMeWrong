namespace TeachMeWrong.Api.Entities;

public class CodeExecutionRun
{
    public long CodeExecutionRunId { get; set; }
    public long UserId { get; set; }
    public string Language { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Stdin { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ExitCode { get; set; }
    public string Stdout { get; set; } = string.Empty;
    public string Stderr { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string Runner { get; set; } = string.Empty;
    public int TimeoutMs { get; set; }
    public long DurationMs { get; set; }
    public DateTimeOffset RequestedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    public User User { get; set; } = null!;
}
