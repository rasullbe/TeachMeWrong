using System.Text.Json;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class AiJsonRecoveryTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    [Fact]
    public void DeserializeObject_RepairsRawNewlineInsideString()
    {
        const string json = "{\"title\":\"Lesson\",\"content\":\"Line one\nLine two\"}";

        var payload = AiJsonRecovery.DeserializeObject<LessonPayload>(json, Options, "Test");

        Assert.Equal("Line one\nLine two", payload.Content);
    }

    [Fact]
    public void DeserializeObject_KeepsValidEscapesUnchanged()
    {
        const string json = "{\"title\":\"Lesson\",\"content\":\"Line one\\nLine two\"}";

        var payload = AiJsonRecovery.DeserializeObject<LessonPayload>(json, Options, "Test");

        Assert.Equal("Line one\nLine two", payload.Content);
    }

    [Fact]
    public void DeserializeObject_ExtractsObjectFromFencedText()
    {
        const string text = "```json\n{\"title\":\"Lesson\",\"content\":\"Body\"}\n```";

        var payload = AiJsonRecovery.DeserializeObject<LessonPayload>(text, Options, "Test");

        Assert.Equal("Lesson", payload.Title);
    }

    [Fact]
    public void DeserializeObject_IgnoresProviderProseAfterJson()
    {
        const string text = "{\"title\":\"Lesson\",\"content\":\"Body\"}\nHere is the lesson you asked for.";

        var payload = AiJsonRecovery.DeserializeObject<LessonPayload>(text, Options, "Test");

        Assert.Equal("Lesson", payload.Title);
        Assert.Equal("Body", payload.Content);
    }

    [Fact]
    public void DeserializeObject_RepairsRawNewlinesAndIgnoresTrailingProse()
    {
        const string text = "{\"title\":\"Lesson\",\"content\":\"Line one\nLine two\"}\nHope this helps.";

        var payload = AiJsonRecovery.DeserializeObject<LessonPayload>(text, Options, "Test");

        Assert.Equal("Line one\nLine two", payload.Content);
    }

    [Fact]
    public void DeserializeObject_RejectsTextWithoutObject()
    {
        Assert.Throws<InvalidOperationException>(() =>
            AiJsonRecovery.DeserializeObject<LessonPayload>("No JSON here", Options, "Test"));
    }

    private sealed class LessonPayload
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
