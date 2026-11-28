using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Dtos;

public class LanguageTrackGetDto
{
    public long LanguageTrackId { get; set; }
    public Languages Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Version { get; set; }
    public PublicationStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
}
