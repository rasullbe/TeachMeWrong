using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class AiPromptVersion
{
    public long AiPromptVersionId { get; set; }
    public PromptAgentType AgentType { get; set; }
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; }

    [Required]
    public string Instructions { get; set; } = string.Empty;

    public string? ChangeSummary { get; set; }
    public long? CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public User? CreatedByUser { get; set; }
}
