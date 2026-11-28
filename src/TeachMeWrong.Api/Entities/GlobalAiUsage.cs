namespace TeachMeWrong.Api.Entities;

public class GlobalAiUsage
{
    public long GlobalAiUsageId { get; set; }
    public AiUsageProvider Provider { get; set; }
    public AiUsageWindow Window { get; set; }
    public DateTimeOffset WindowStartUtc { get; set; }
    public int Requests { get; set; }
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
}
