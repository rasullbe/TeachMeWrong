using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class LanguageTrack
{
    public long LanguageTrackId { get; set; }
    public Languages Language { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public PublicationStatus Status { get; set; } = PublicationStatus.Draft;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public ICollection<CourseModule> Modules { get; set; } = new List<CourseModule>();
}
