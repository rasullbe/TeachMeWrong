using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.DTOs.UpdateDto;

public class UserUpdateDto
{
    [Required, MinLength(1), MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MinLength(1), MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Role { get; set; }

    public bool? IsActive { get; set; }

    [MinLength(8), MaxLength(128)]
    public string? NewPassword { get; set; }
}
