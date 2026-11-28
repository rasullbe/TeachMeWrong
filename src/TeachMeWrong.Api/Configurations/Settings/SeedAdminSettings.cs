using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Configurations.Settings;

public class SeedAdminSettings
{
    public const string SectionName = "SeedAdmin";

    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = "CHANGE_ME";
    public string Role { get; set; } = Roles.Owner.ToString();

    // Explicit opt-in needed to promote/reactivate an account that already exists.
    public bool PromoteExisting { get; set; }
}
