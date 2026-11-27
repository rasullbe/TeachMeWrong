using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class UserAchievementUpdateDto
{
    [Range(1, long.MaxValue)]
    public long AchievementId { get; set; }
}
