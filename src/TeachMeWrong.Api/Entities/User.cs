using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TeachMeWrong.Api.Entities;

public class User
{
    public long UserId { get; set; }

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = Roles.User.ToString();
    public bool IsActive { get; set; } = true;
    public int TokenVersion { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }

    public ICollection<TopicProgress> TopicProgress { get; set; } = new List<TopicProgress>();
    public ICollection<ExerciseAttempt> ExerciseAttempts { get; set; } = new List<ExerciseAttempt>();
    public ICollection<ProjectSubmission> ProjectSubmissions { get; set; } = new List<ProjectSubmission>();
    public ICollection<UserAchievement> Achievements { get; set; } = new List<UserAchievement>();
}
