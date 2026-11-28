namespace TeachMeWrong.Api.Configurations.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "TeachMeWrong";
    public string Audience { get; set; } = "TeachMeWrongClient";
    public int ExpiryMinutes { get; set; } = 1440; // 24 hours
}
