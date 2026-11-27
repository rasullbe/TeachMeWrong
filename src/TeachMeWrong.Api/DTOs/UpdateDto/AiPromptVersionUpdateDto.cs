using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class AiPromptVersionUpdateDto
{
    public PromptAgentType AgentType { get; set; }

    [Range(1, int.MaxValue)]
    public int Version { get; set; }

    public bool IsActive { get; set; }

    [Required, MaxLength(50000)]
    public string Instructions { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? ChangeSummary { get; set; }
}
