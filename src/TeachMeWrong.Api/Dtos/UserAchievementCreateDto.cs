using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class UserAchievementCreateDto
{
    [Range(1, long.MaxValue)]
    public long UserId { get; set; }

    [Range(1, long.MaxValue)]
    public long AchievementId { get; set; }
}
