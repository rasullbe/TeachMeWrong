using TeachMeWrong.Api.Dtos;

namespace TeachMeWrong.Api.Mappings;

public static class UserMapper
{
    public static UserGetDto ToGetDto(this Entities.User user) => new()
    {
        UserId = user.UserId,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        Role = user.Role,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
        LastLoginAt = user.LastLoginAt
    };

    public static AuthResponseDto ToAuthResponseDto(
        this Entities.User user,
        string token,
        DateTimeOffset expiresAt) => new()
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.UserId,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role
        };
}
