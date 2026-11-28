namespace TeachMeWrong.Api.Configurations.Settings;

public class CorsSettings
{
    public const string SectionName = "Cors";

    public string[] AllowedOrigins { get; set; } =
    [
        "http://localhost:5015",
        "https://localhost:7274",
        "http://127.0.0.1:5015",
        "https://127.0.0.1:7274"
    ];
}
