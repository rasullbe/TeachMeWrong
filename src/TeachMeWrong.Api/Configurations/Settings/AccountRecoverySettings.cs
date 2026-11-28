namespace TeachMeWrong.Api.Configurations.Settings;

public class AccountRecoverySettings
{
    public const string SectionName = "AccountRecovery";

    /// <summary>Public app URL used to build recovery links. No secrets belong here.</summary>
    public string FrontendBaseUrl { get; set; } = string.Empty;
    public int PasswordResetTokenMinutes { get; set; } = 30;
    public int EmailVerificationTokenMinutes { get; set; } = 1440;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(FrontendBaseUrl);
}
