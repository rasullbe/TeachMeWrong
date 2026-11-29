using System.Text;
using System.Text.Json;

namespace TeachMeWrong.Api.Services;

/// <summary>
/// Recovers structured AI output without accepting corrupt content as success.
/// Providers sometimes emit raw newlines inside JSON string values or add prose
/// after an otherwise valid JSON object, even when JSON output is requested.
/// </summary>
public static class AiJsonRecovery
{
    public static T DeserializeObject<T>(string text, JsonSerializerOptions options, string source)
    {
        Exception? lastError = null;

        foreach (var candidate in ExtractJsonObjects(text))
        {
            if (TryDeserialize<T>(candidate, out var result, options, source, ref lastError))
            {
                return result;
            }

            var repaired = EscapeRawControlCharacters(candidate);
            if (!string.Equals(repaired, candidate, StringComparison.Ordinal) &&
                TryDeserialize<T>(repaired, out result, options, source, ref lastError))
            {
                return result;
            }
        }

        if (lastError is JsonException jsonException)
        {
            throw jsonException;
        }

        throw new InvalidOperationException(
            $"{source} response did not contain a valid JSON object.",
            lastError);
    }

    private static bool TryDeserialize<T>(
        string json,
        out T result,
        JsonSerializerOptions options,
        string source,
        ref Exception? lastError)
    {
        try
        {
            result = JsonSerializer.Deserialize<T>(json, options)
                ?? throw new InvalidOperationException($"{source} response could not be parsed.");
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            result = default!;
            lastError = ex;
            return false;
        }
    }

    /// <summary>
    /// Yields complete top-level objects left to right. A provider often appends
    /// prose after the object; taking the first balanced object avoids swallowing it.
    /// The final whole-span candidate is kept for providers that close braces late.
    /// </summary>
    private static IEnumerable<string> ExtractJsonObjects(string text)
    {
        var depth = 0;
        var start = -1;
        var inString = false;
        var escaped = false;

        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];

            if (inString)
            {
                if (escaped)
                {
                    escaped = false;
                }
                else if (character == '\\')
                {
                    escaped = true;
                }
                else if (character == '"')
                {
                    inString = false;
                }

                continue;
            }

            if (character == '"')
            {
                inString = true;
                continue;
            }

            if (character == '{')
            {
                if (depth == 0)
                {
                    start = index;
                }

                depth++;
                continue;
            }

            if (character == '}' && depth > 0)
            {
                depth--;
                if (depth == 0 && start >= 0)
                {
                    yield return text[start..(index + 1)];
                    start = -1;
                }
            }
        }

        var first = text.IndexOf('{');
        var last = text.LastIndexOf('}');
        if (first >= 0 && last > first)
        {
            yield return text[first..(last + 1)];
        }
    }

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
