using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class RubricGetDto
{
    public long RubricId { get; set; }
    public string Name { get; set; } = string.Empty;
    public AssessmentTargetType TargetType { get; set; }
    public int Version { get; set; }
    public bool IsActive { get; set; }
}
