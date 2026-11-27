namespace TeachMeWrong.Api.DTOs.GetDto;

public class CourseModuleGetDto
{
    public long CourseModuleId { get; set; }
    public long LanguageTrackId { get; set; }
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
