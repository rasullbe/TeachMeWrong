namespace TeachMeWrong.Api.Configurations.Settings;

public class CodeExecutorSettings
{
    public const string SectionName = "CodeExecutor";

    public string BaseUrl { get; set; } = "http://localhost:5169";
    public string SharedSecret { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 45;
}
