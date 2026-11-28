namespace TeachMeWrong.Api.Entities;

/// <summary>
/// Only a SHA-256 hash of a high-entropy token is stored. Raw tokens are sent
/// by email once and are never logged or persisted.
/// </summary>
public class AccountToken
{
    public long AccountTokenId { get; set; }
    public long UserId { get; set; }
    public AccountTokenType TokenType { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
