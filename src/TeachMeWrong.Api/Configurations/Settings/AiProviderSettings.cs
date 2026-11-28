namespace TeachMeWrong.Api.Configurations.Settings;

public abstract class AiProviderSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string DefaultModel { get; set; } = string.Empty;
    public string[] FallbackModels { get; set; } = [];
    public AiApiStyle ApiStyle { get; set; } = AiApiStyle.ChatCompletions;

    public decimal CostPer1kInputTokens { get; set; }
    public decimal CostPer1kOutputTokens { get; set; }

    public int TimeoutSeconds { get; set; } = 120;
    public int MaxOutputTokens { get; set; } = 4096;
    public decimal Temperature { get; set; } = 0.2m;
    public string ReasoningEffort { get; set; } = string.Empty;
    public bool JsonMode { get; set; }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ApiKey) &&
        !ApiKey.StartsWith("REPLACE_", StringComparison.OrdinalIgnoreCase) &&
        !string.Equals(ApiKey, "CHANGE_ME", StringComparison.OrdinalIgnoreCase);
}

public enum AiApiStyle
{
    ChatCompletions,
    XAiResponses
}
