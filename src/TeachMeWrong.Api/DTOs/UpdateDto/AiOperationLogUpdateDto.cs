using System.ComponentModel.DataAnnotations;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class AiOperationLogUpdateDto
{
    public AiOperationStatus Status { get; set; }

    [Range(0, int.MaxValue)]
    public int InputTokens { get; set; }

    [Range(0, int.MaxValue)]
    public int OutputTokens { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Cost { get; set; }
}
