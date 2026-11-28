namespace TeachMeWrong.Api.Configurations.Settings;

public class AiTeacherSettings : AiProviderSettings
{
    public const string SectionName = "AiTeacher";

    public AiTeacherSettings()
    {
        BaseUrl = "https://generativelanguage.googleapis.com/v1beta/openai/";
        DefaultModel = "gemini-4-hydrogen";
        FallbackModels =
        [
            "gemini-3.8-flash",
            "gemini-3.6-flash",
            "gemini-3.5-flash-lite"
        ];
        ApiStyle = AiApiStyle.ChatCompletions;
        CostPer1kInputTokens = 0m;
        CostPer1kOutputTokens = 0m;
        TimeoutSeconds = 180;
        MaxOutputTokens = 8192;
        Temperature = 0.4m;
        ReasoningEffort = "low";
        JsonMode = false;
    }
}
