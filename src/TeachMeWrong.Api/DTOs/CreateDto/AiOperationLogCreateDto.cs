using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class AiOperationLogCreateDto
{
    public long? UserId { get; set; }
    public long? PromptVersionId { get; set; }
    public PromptAgentType AgentType { get; set; }
    public AiOperationStatus Status { get; set; }

    [MaxLength(200)]
    public string? Model { get; set; }

    [MaxLength(200)]
    public string? CorrelationId { get; set; }

    [Range(0, int.MaxValue)]
    public int InputTokens { get; set; }

    [Range(0, int.MaxValue)]
    public int OutputTokens { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Cost { get; set; }
}
