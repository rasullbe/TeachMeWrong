using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class AiOperationLogGetDto
{
    public long AiOperationLogId { get; set; }
    public long? UserId { get; set; }
    public long? PromptVersionId { get; set; }
    public PromptAgentType AgentType { get; set; }
    public AiOperationStatus Status { get; set; }
    public string? Model { get; set; }
    public string? CorrelationId { get; set; }
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public decimal Cost { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}
