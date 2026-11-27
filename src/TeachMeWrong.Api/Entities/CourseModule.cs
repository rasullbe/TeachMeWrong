using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class CourseModule
{
    public long CourseModuleId { get; set; }
    public long LanguageTrackId { get; set; }
    public int Order { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public LanguageTrack? LanguageTrack { get; set; }
    public ICollection<Topic> Topics { get; set; } = new List<Topic>();
    public ICollection<LearningProject> Projects { get; set; } = new List<LearningProject>();
}
