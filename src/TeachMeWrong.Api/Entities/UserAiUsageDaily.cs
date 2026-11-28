namespace TeachMeWrong.Api.Entities;

public class UserAiUsageDaily
{
    public long UserAiUsageDailyId { get; set; }
    public long UserId { get; set; }
    public DateOnly UtcDate { get; set; }
    public AiUsageOperation OperationType { get; set; }
    public int Count { get; set; }

    public User User { get; set; } = null!;
}
