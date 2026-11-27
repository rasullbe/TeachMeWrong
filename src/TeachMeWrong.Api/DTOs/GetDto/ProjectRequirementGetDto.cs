namespace TeachMeWrong.Api.DTOs.GetDto;

public class ProjectRequirementGetDto
{
    public long ProjectRequirementId { get; set; }
    public long LearningProjectId { get; set; }
    public int Order { get; set; }
    public bool IsCritical { get; set; }
    public string Description { get; set; } = string.Empty;
}
