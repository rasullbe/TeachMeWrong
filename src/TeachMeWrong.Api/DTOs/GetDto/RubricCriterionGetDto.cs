namespace TeachMeWrong.Api.DTOs.GetDto;

public class RubricCriterionGetDto
{
    public long RubricCriterionId { get; set; }
    public long RubricId { get; set; }
    public int Order { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public bool IsCritical { get; set; }
}
