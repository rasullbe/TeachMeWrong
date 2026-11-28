using System.Text;
using System.Text.Json;

namespace TeachMeWrong.Api.Services;

/// <summary>
/// Recovers structured AI output without accepting corrupt content as success.
/// Providers sometimes emit raw newlines inside JSON string values even when JSON is requested.
/// </summary>
public static class AiJsonRecovery
{
    public static T DeserializeObject<T>(string text, JsonSerializerOptions options, string source)
    {
        var start = text.IndexOf('{');
        var end = text.LastIndexOf('}');
        if (start < 0 || end <= start)
        {
            throw new InvalidOperationException($"{source} response did not contain a JSON object.");
        }

        var candidate = text[start..(end + 1)];
        try
        {
            return Deserialize<T>(candidate, options, source);
        }
        catch (JsonException)
        {
            var repaired = EscapeRawControlCharacters(candidate);
            if (string.Equals(repaired, candidate, StringComparison.Ordinal))
            {
                throw;
            }

            return Deserialize<T>(repaired, options, source);
        }
    }

    private static T Deserialize<T>(string json, JsonSerializerOptions options, string source) =>
        JsonSerializer.Deserialize<T>(json, options)
        ?? throw new InvalidOperationException($"{source} response could not be parsed.");

    private static string EscapeRawControlCharacters(string json)
    {
        var builder = new StringBuilder(json.Length + 16);
        var inString = false;
        var escaped = false;

        foreach (var character in json)
        {
            if (escaped)
            {
                builder.Append(character);
                escaped = false;
                continue;
            }

            if (character == '\\' && inString)
            {
                builder.Append(character);
                escaped = true;
                continue;
            }

            if (character == '"')
            {
                inString = !inString;
                builder.Append(character);
                continue;
            }

            if (inString && character < ' ')
            {
                builder.Append(character switch
                {
                    '\n' => "\\n",
                    '\r' => "\\r",
                    '\t' => "\\t",
                    '\b' => "\\b",
                    '\f' => "\\f",
                    _ => $"\\u{(int)character:x4}"
                });
                continue;
            }

            builder.Append(character);
        }

        return builder.ToString();
    }
}
