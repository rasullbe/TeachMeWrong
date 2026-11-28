using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Entities;

public class UserLearningDirection
{
    public long UserLearningDirectionId { get; set; }
    public long UserId { get; set; }

    [Required]
    public string Direction { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
