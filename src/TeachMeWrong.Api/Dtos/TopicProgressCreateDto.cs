using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class TopicProgressCreateDto
{
    [Range(1, long.MaxValue)]
    public long UserId { get; set; }

    [Range(1, long.MaxValue)]
    public long TopicId { get; set; }
}
