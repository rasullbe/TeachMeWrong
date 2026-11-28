using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class FriendDto
{
    public long FriendshipId { get; set; }
    public long UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTimeOffset? Since { get; set; }
}

public class FriendRequestDto
{
    public long FriendshipId { get; set; }
    public long UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}

public class SendFriendRequestDto
{
    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = string.Empty;
}
