namespace TeachMeWrong.Api.Services;

/// <summary>
/// Makes user-controlled text visibly data in LLM prompts. This reduces, but does not eliminate, prompt injection.
/// Provider output is still validated and clamped server-side.
/// </summary>
public static class PromptSanitizer
{
    public static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value
            .Replace("<", "‹", StringComparison.Ordinal)
            .Replace(">", "›", StringComparison.Ordinal)
            .Replace("```", "'''", StringComparison.Ordinal);
    }
}
