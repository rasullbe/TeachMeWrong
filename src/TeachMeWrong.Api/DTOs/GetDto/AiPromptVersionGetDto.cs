using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.GetDto;

public class AiPromptVersionGetDto
{
    public long AiPromptVersionId { get; set; }
    public PromptAgentType AgentType { get; set; }
    public int Version { get; set; }
    public bool IsActive { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public string? ChangeSummary { get; set; }
    public long? CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
