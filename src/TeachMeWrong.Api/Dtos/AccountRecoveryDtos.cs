using System.ComponentModel.DataAnnotations;

namespace TeachMeWrong.Api.Dtos;

public class ForgotPasswordDto
{
    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordDto
{
    [Required, MaxLength(256)]
    public string Token { get; set; } = string.Empty;

    [Required, MinLength(8), MaxLength(128)]
    public string NewPassword { get; set; } = string.Empty;
}

public class VerifyEmailDto
{
    [Required, MaxLength(256)]
    public string Token { get; set; } = string.Empty;
}
