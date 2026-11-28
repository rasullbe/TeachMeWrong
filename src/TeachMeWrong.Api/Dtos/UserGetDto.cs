namespace TeachMeWrong.Api.Dtos;

public class UserGetDto
{
    public long UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public DateTimeOffset? EmailVerifiedAt { get; set; }
    public int ExperiencePoints { get; set; }
    public string? Bio { get; set; }
    public IReadOnlyList<string> LearningDirections { get; set; } = [];
    public bool ProfileIsPublic { get; set; }
    public bool ShowEmailToFriends { get; set; }
    public bool AllowFriendRequests { get; set; }
    public bool EmailNotificationsEnabled { get; set; }
    public bool AchievementNotificationsEnabled { get; set; }
    public bool FriendRequestNotificationsEnabled { get; set; }
}
