using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.CreateDto;

public class AutomatedCheckRunCreateDto
{
    [Range(1, long.MaxValue)]
    public long ProjectSubmissionId { get; set; }
}
