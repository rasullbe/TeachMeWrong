using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class ExecuteCodeRequestDto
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

public class CodeExecutionResultDto
{
    public long CodeExecutionRunId { get; set; }
    public string Language { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int ExitCode { get; set; }
    public string Stdout { get; set; } = string.Empty;
    public string Stderr { get; set; } = string.Empty;
    public long DurationMs { get; set; }
    public string Details { get; set; } = string.Empty;
    public string Runner { get; set; } = string.Empty;
    public DateTimeOffset RequestedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

public class CodeExecutorLanguageDto
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool Available { get; set; }
    public string? UnavailableReason { get; set; }
}
