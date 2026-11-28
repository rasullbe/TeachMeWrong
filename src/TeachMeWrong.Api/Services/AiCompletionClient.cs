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
    private const int AttemptsPerModel = 2;
    private const int MaxRounds = 2;
    private static readonly TimeSpan MaxRetryDelay = TimeSpan.FromSeconds(15);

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

        using var overallTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        overallTimeout.CancelAfter(TimeSpan.FromSeconds(Math.Max(60, settings.TimeoutSeconds * 2)));
        var perRequestDelay = TimeSpan.FromSeconds(Math.Clamp(settings.TimeoutSeconds / 4, 10, 60));

        var models = new[] { settings.DefaultModel }
            .Concat(settings.FallbackModels ?? [])
            .Where(model => !string.IsNullOrWhiteSpace(model))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        Exception? lastError = null;
        Exception? fatalError = null;

        for (var round = 1; round <= MaxRounds; round++)
        {
            var retryableThisRound = false;
            TimeSpan? retryAfter = null;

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
                        using var requestTimeout = CancellationTokenSource.CreateLinkedTokenSource(overallTimeout.Token);
                        requestTimeout.CancelAfter(perRequestDelay);
                        using var response = await httpClient.SendAsync(request, requestTimeout.Token);

                        if (response.IsSuccessStatusCode)
                        {
                            var responseBody = await response.Content.ReadAsStringAsync(requestTimeout.Token);
                            return settings.ApiStyle == AiApiStyle.XAiResponses
                                ? ParseResponsesResponse(responseBody, model)
                                : ParseChatResponse(responseBody, model);
                        }

                        var statusCode = (int)response.StatusCode;

                        // Never persist raw provider bodies: error payloads can echo request snippets or secrets.
                        lastError = new InvalidOperationException($"AI provider returned {statusCode}.");

                        if (!RetryableStatusCodes.Contains(statusCode))
                        {
                            _logger.LogWarning(
                                "AI provider {Provider} ({Model}) failed with {Status}",
                                settings.ApiStyle,
                                model,
                                statusCode);
                            fatalError = lastError;
                            break;
                        }

                        if (statusCode == 429)
                        {
                            // A rate limit is provider-wide. Try the next model instead of burning quota here.
                            retryableThisRound = true;
                            retryAfter ??= ParseRetryAfter(response.Headers.RetryAfter);
                            _logger.LogWarning(
                                "AI provider {Provider} ({Model}) rate limited in round {Round}",
                                settings.ApiStyle,
                                model,
                                round);
                            break;
                        }

                        retryableThisRound = true;

                        if (attempt == AttemptsPerModel)
                        {
                            _logger.LogWarning(
                                "AI provider {Provider} ({Model}) failed with {Status} after {Attempts} attempts",
                                settings.ApiStyle,
                                model,
                                statusCode,
                                AttemptsPerModel);
                            break;
                        }

                        await DelayBeforeRetryAsync(attempt, null, overallTimeout.Token);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested || overallTimeout.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (OperationCanceledException ex)
                    {
                        // A single hung model must not consume the whole operation budget.
                        lastError = ex;
                        retryableThisRound = true;
                        _logger.LogWarning(
                            "AI provider {Provider} ({Model}) timed out after {Seconds}s in round {Round}",
                            settings.ApiStyle,
                            model,
                            perRequestDelay.TotalSeconds,
                            round);

                        if (attempt == AttemptsPerModel)
                        {
                            break;
                        }

                        await DelayBeforeRetryAsync(attempt, null, overallTimeout.Token);
                    }
                    catch (Exception ex)
                    {
                        lastError = ex;
                        retryableThisRound = true;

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

                        await DelayBeforeRetryAsync(attempt, null, overallTimeout.Token);
                    }
                }

                if (fatalError != null)
                {
                    break;
                }
            }

            if (fatalError != null || !retryableThisRound)
            {
                break;
            }

            if (round < MaxRounds)
            {
                await DelayBeforeRetryAsync(round, retryAfter, overallTimeout.Token);
            }
        }

        if (fatalError != null)
        {
            throw fatalError;
        }

        throw lastError ?? new InvalidOperationException("AI provider returned no response.");
    }

    private static TimeSpan? ParseRetryAfter(System.Net.Http.Headers.RetryConditionHeaderValue? value)
    {
        if (value?.Delta is { } delta)
        {
            return delta;
        }

        if (value?.Date is { } date)
        {
            var remaining = date - DateTimeOffset.UtcNow;
            return remaining > TimeSpan.Zero ? remaining : null;
        }

        return null;
    }

    private static async Task DelayBeforeRetryAsync(
        int attempt,
        TimeSpan? retryAfter,
        CancellationToken cancellationToken)
    {
        var fallback = TimeSpan.FromMilliseconds(500 * Math.Pow(3, Math.Max(0, attempt - 1)));
        var delay = retryAfter is { } requested && requested > TimeSpan.Zero && requested <= MaxRetryDelay
            ? requested
            : fallback < MaxRetryDelay ? fallback : MaxRetryDelay;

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
