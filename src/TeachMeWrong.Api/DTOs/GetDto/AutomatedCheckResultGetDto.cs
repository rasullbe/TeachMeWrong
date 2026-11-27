namespace TeachMeWrong.Api.DTOs.GetDto;

public class AutomatedCheckResultGetDto
{
    public long AutomatedCheckResultId { get; set; }
    public long AutomatedCheckRunId { get; set; }
    public bool Passed { get; set; }
    public bool IsCritical { get; set; }
    public string CheckName { get; set; } = string.Empty;
    public string? Details { get; set; }
}
