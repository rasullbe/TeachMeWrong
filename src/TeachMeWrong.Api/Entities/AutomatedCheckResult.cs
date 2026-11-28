using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class AutomatedCheckResult
{
    public long AutomatedCheckResultId { get; set; }
    public long AutomatedCheckRunId { get; set; }
    public bool Passed { get; set; }
    public bool IsCritical { get; set; }
    public int DurationMs { get; set; }

    [Required]
    public string CheckName { get; set; } = string.Empty;

    public string? Details { get; set; }
    public AutomatedCheckRun? AutomatedCheckRun { get; set; }
}
