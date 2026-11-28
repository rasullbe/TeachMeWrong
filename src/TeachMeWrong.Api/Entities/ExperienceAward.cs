namespace TeachMeWrong.Api.Entities;

/// <summary>
/// Immutable ledger row. The unique (UserId, SourceType, SourceId) index is the
/// database-level guarantee that one source can never award XP twice.
/// </summary>
public class ExperienceAward
{
    public long ExperienceAwardId { get; set; }
    public long UserId { get; set; }
    public ExperienceAwardSource SourceType { get; set; }
    public long SourceId { get; set; }
    public int Points { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTimeOffset AwardedAt { get; set; }

    public User User { get; set; } = null!;
}
