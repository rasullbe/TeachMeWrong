using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class UserSettingsDto
{
    [MaxLength(500)]
    public string? Bio { get; set; }

    [MaxLength(10)]
    public List<string> LearningDirections { get; set; } = [];

    public bool ProfileIsPublic { get; set; } = true;
    public bool ShowEmailToFriends { get; set; }
    public bool AllowFriendRequests { get; set; } = true;
    public bool EmailNotificationsEnabled { get; set; } = true;
    public bool AchievementNotificationsEnabled { get; set; } = true;
    public bool FriendRequestNotificationsEnabled { get; set; } = true;
}
