using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using TeachMeWrong.Api.Configurations.Settings;

namespace TeachMeWrong.Api.Services;

public sealed record AiCompletionResult(
    string Text,
    string Model,
    int InputTokens,
    int OutputTokens);

public interface IAiCompletionClient
{
    Task<AiCompletionResult> CompleteAsync(
        AiProviderSettings settings,
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default);
}

public sealed class AiCompletionClient : IAiCompletionClient
{
    private const string HttpClientName = "TeachMeWrongAi";
    private const int AttemptsPerModel = 3;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private static readonly int[] RetryableStatusCodes = [408, 429, 500, 502, 503, 504];

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AiCompletionClient> _logger;

    public AiCompletionClient(
        IHttpClientFactory httpClientFactory,
        ILogger<AiCompletionClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<AiCompletionResult> CompleteAsync(
        AiProviderSettings settings,
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        if (!settings.IsConfigured)
        {
            throw new InvalidOperationException($"{settings.GetType().Name}: API key is not configured.");
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(Math.Max(30, settings.TimeoutSeconds)));

        var models = new[] { settings.DefaultModel }
            .Concat(settings.FallbackModels ?? [])
            .Where(model => !string.IsNullOrWhiteSpace(model))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        Exception? lastError = null;

        foreach (var model in models)
        {
            for (var attempt = 1; attempt <= AttemptsPerModel; attempt++)
            {
                try
                {
                    using var request = settings.ApiStyle == AiApiStyle.XAiResponses
                        ? BuildResponsesRequest(settings, model, systemPrompt, userPrompt)
                        : BuildChatRequest(settings, model, systemPrompt, userPrompt);

                    var httpClient = _httpClientFactory.CreateClient(HttpClientName);
                    using var response = await httpClient.SendAsync(request, timeout.Token);
                    var responseBody = await response.Content.ReadAsStringAsync(timeout.Token);

                    if (response.IsSuccessStatusCode)
                    {
                        return settings.ApiStyle == AiApiStyle.XAiResponses
                            ? ParseResponsesResponse(responseBody, model)
                            : ParseChatResponse(responseBody, model);
                    }

                    // Never persist raw provider bodies: error payloads can echo request snippets or secrets.
                    lastError = new InvalidOperationException(
                        $"AI provider returned {(int)response.StatusCode}.");

                    if (!RetryableStatusCodes.Contains((int)response.StatusCode) || attempt == AttemptsPerModel)
                    {
                        _logger.LogWarning(
                            "AI provider {Provider} ({Model}) failed with {Status}",
                            settings.ApiStyle,
                            model,
                            (int)response.StatusCode);
                        break;
                    }

                    await DelayBeforeRetryAsync(attempt, timeout.Token);
                }
                catch (OperationCanceledException) when (timeout.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    lastError = ex;

                    if (attempt == AttemptsPerModel)
                    {
                        _logger.LogWarning(
                            ex,
                            "AI provider {Provider} ({Model}) failed after {Attempts} attempts.",
                            settings.ApiStyle,
                            model,
                            AttemptsPerModel);
                        break;
                    }

                    await DelayBeforeRetryAsync(attempt, timeout.Token);
                }
            }
        }

        throw lastError ?? new InvalidOperationException("AI provider returned no response.");
    }

    private static async Task DelayBeforeRetryAsync(int attempt, CancellationToken cancellationToken)
    {
        var delay = attempt == 1 ? TimeSpan.FromMilliseconds(500) : TimeSpan.FromMilliseconds(1500);
        await Task.Delay(delay, cancellationToken);
    }

    private static HttpRequestMessage BuildChatRequest(
        AiProviderSettings settings,
        string model,
        string systemPrompt,
        string userPrompt)
    {
        var payload = new Dictionary<string, object?>
        {
            ["model"] = model,
            ["messages"] = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            ["temperature"] = settings.Temperature,
            ["max_tokens"] = settings.MaxOutputTokens,
            ["stream"] = false
        };

        if (!string.IsNullOrWhiteSpace(settings.ReasoningEffort))
        {
            payload["reasoning_effort"] = settings.ReasoningEffort;
        }

        if (settings.JsonMode)
        {
            payload["response_format"] = new { type = "json_object" };
        }

        return CreateRequest(settings, "chat/completions", payload);
    }

    private static HttpRequestMessage BuildResponsesRequest(
        AiProviderSettings settings,
        string model,
        string systemPrompt,
        string userPrompt)
    {
        var payload = new Dictionary<string, object?>
        {
            ["model"] = model,
            ["instructions"] = systemPrompt,
            ["input"] = userPrompt,
            ["temperature"] = settings.Temperature,
            ["max_output_tokens"] = settings.MaxOutputTokens,
            ["store"] = false,
            ["stream"] = false
        };

        if (!string.IsNullOrWhiteSpace(settings.ReasoningEffort))
        {
            payload["reasoning"] = new { effort = settings.ReasoningEffort };
        }

        return CreateRequest(settings, "responses", payload);
    }

    private static HttpRequestMessage CreateRequest(
        AiProviderSettings settings,
        string path,
        Dictionary<string, object?> payload)
    {
        var baseUrl = settings.BaseUrl.TrimEnd('/', '\\') + "/";
        var request = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(baseUrl), path))
        {
            Content = JsonContent.Create(payload, options: JsonOptions)
        };

        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", settings.ApiKey);
        return request;
    }

    private static AiCompletionResult ParseChatResponse(string body, string fallbackModel)
    {
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;

        var text = root.GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("AI provider returned an empty response.");
        }

        var usage = root.TryGetProperty("usage", out var value) ? value : default;

        return new AiCompletionResult(
            text,
            root.TryGetProperty("model", out var model) ? model.GetString() ?? fallbackModel : fallbackModel,
            GetUsageInt(usage, "prompt_tokens", "input_tokens"),
            GetUsageInt(usage, "completion_tokens", "output_tokens"));
    }

    private static AiCompletionResult ParseResponsesResponse(string body, string fallbackModel)
    {
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;

        string? text = null;

        if (root.TryGetProperty("output", out var output) && output.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in output.EnumerateArray())
            {
                if (!string.Equals(GetString(item, "type"), "message", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!item.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (var part in content.EnumerateArray())
                {
                    if (string.Equals(GetString(part, "type"), "output_text", StringComparison.OrdinalIgnoreCase))
                    {
                        var partText = GetString(part, "text");
                        if (!string.IsNullOrWhiteSpace(partText))
                        {
                            text = string.IsNullOrWhiteSpace(text) ? partText : text + "\n" + partText;
                        }
                    }
                }
            }
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            text = GetString(root, "output_text");
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("AI provider returned an empty response.");
        }

        var usage = root.TryGetProperty("usage", out var value) ? value : default;

        return new AiCompletionResult(
            text,
            GetString(root, "model") ?? fallbackModel,
            GetUsageInt(usage, "input_tokens", "prompt_tokens"),
            GetUsageInt(usage, "output_tokens", "completion_tokens"));
    }

    private static string? GetString(JsonElement element, string propertyName) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static int GetUsageInt(JsonElement usage, string primaryName, string fallbackName)
    {
        if (usage.ValueKind != JsonValueKind.Object)
        {
            return 0;
        }

        var name = usage.TryGetProperty(primaryName, out _) ? primaryName : fallbackName;
        return usage.TryGetProperty(name, out var value) && value.TryGetInt32(out var number) ? number : 0;
    }
}
