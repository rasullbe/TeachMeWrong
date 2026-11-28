namespace TeachMeWrong.Api.Configurations.Settings;

public class AiExaminerSettings : AiProviderSettings
{
    public const string SectionName = "AiExaminer";

    public AiExaminerSettings()
    {
        BaseUrl = "https://api.groq.com/openai/v1/";
        DefaultModel = "openai/gpt-oss-120b";
        FallbackModels = ["qwen/qwen3.8-27b"];
        ApiStyle = AiApiStyle.ChatCompletions;
        CostPer1kInputTokens = 0.00015m;
        CostPer1kOutputTokens = 0.0006m;
        TimeoutSeconds = 120;
        MaxOutputTokens = 4096;
        Temperature = 0m;
        ReasoningEffort = string.Empty;
        JsonMode = true;
    }
}
