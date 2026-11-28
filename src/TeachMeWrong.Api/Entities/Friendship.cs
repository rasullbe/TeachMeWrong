namespace TeachMeWrong.Api.Entities;

/// <summary>
/// One row per unordered user pair. LowUserId/HighUserId are normalised so a
/// reverse request cannot create a second relationship.
/// </summary>
public class Friendship
{
    public long FriendshipId { get; set; }
    public long RequesterId { get; set; }
    public long AddresseeId { get; set; }
    public long LowUserId { get; set; }
    public long HighUserId { get; set; }
    public FriendshipStatus Status { get; set; } = FriendshipStatus.Pending;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? RespondedAt { get; set; }

    public User Requester { get; set; } = null!;
    public User Addressee { get; set; } = null!;
}
