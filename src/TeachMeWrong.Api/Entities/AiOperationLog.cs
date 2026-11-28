namespace TeachMeWrong.Api.Entities;

public class AiOperationLog
{
    public long AiOperationLogId { get; set; }
    public long? UserId { get; set; }
    public long? PromptVersionId { get; set; }
    public PromptAgentType AgentType { get; set; }
    public AiOperationStatus Status { get; set; }
    public string? Model { get; set; }
    public string? Provider { get; set; }
    public string? Operation { get; set; }
    public string? Locale { get; set; }
    public int LatencyMs { get; set; }
    public string? CorrelationId { get; set; }
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public decimal Cost { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public User? User { get; set; }
    public AiPromptVersion? PromptVersion { get; set; }
}
