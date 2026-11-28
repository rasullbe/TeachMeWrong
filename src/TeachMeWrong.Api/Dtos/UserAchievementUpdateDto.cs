using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class UserAchievementUpdateDto
{
    [Range(1, long.MaxValue)]
    public long AchievementId { get; set; }
}
