using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class AutomatedCheckRunCreateDto
{
    [Range(1, long.MaxValue)]
    public long ProjectSubmissionId { get; set; }
}
