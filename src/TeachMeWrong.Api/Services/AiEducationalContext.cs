using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.LearningPath;
using TeachMeWrong.Api.Localization;
using LearningPathItem = TeachMeWrong.Api.LearningPath.LearningPath;

namespace TeachMeWrong.Api.Services;

/// <summary>
/// Shared educational instruction and curriculum context for every programming direction.
/// The catalog is loaded per application locale; no language-specific assumptions belong here.
/// </summary>
public static class AiEducationalContext
{
    public static string LanguageDirective(string locale) => RequestLocale.FromHeader(locale) switch
    {
        "en" => "Write all educational text in English.",
        "uz" => "Write all educational text in natural Uzbek. Keep standard programming terminology in English where it is normally used by software engineers. Never translate syntax, identifiers, API names or framework names.",
        _ => "Write all educational text in Russian. Keep code, identifiers, API names and framework names in their original form."
    };

    public static string FallbackNotice(string locale) => RequestLocale.FromHeader(locale) switch
    {
        "en" => "Provider unavailable. This is an unverified study skeleton, not a finished lesson.",
        "uz" => "Provayder mavjud emas. Bu tasdiqlanmagan o'quv rejasi, tayyor dars emas.",
        _ => "Провайдер недоступен. Это непроверенный план изучения, а не готовый урок."
    };

    /// <summary>
    /// Resolves the authoritative catalog title for the requested application locale.
    /// Fallback text must never expose the Russian source title in English or Uzbek mode.
    /// </summary>
    public static string LocalizedTopicTitle(ILearningPathCatalog catalog, Topic topic, string locale) =>
        ResolveLocalizedTopicTitle(catalog, topic, RequestLocale.FromHeader(locale)) ?? topic.Title;

    public static string TeacherRules => """
        Teaching method:
        - Start with the idea in plain language, then explain why the concept exists.
        - Introduce terminology only after the idea is clear, and explain each new term.
        - Use an analogy only when it genuinely improves understanding.
        - Show one focused example, explain it step by step, and state the expected result.
        - Add complexity only when it is required by this topic.
        - Already learned concepts may be used naturally. Current concepts must be explained. Future concepts stay out of scope.
        - The official learning path is the source of truth. Do not add, remove, reorder or redefine topics.
        - Teach only the assigned topic. Do not turn an introductory topic into documentation about the whole ecosystem.
        - Never mention, summarize, preview or teach later topics. Later topic titles are intentionally not supplied.
        - Do not add a "what comes next" section or suggest topics outside the assigned title.
        - Code must be valid for the configured language and version. Use only APIs from the configured stack.
        - Explain every unfamiliar element used in code. Prefer small examples for beginners.
        - Lesson text contains explanation only. Never add quizzes, answer keys or interactive assessment questions.
        - Use Markdown headings, paragraphs, lists, inline code and fenced code blocks with a language tag.
        """;

    public static string ExaminerRules => """
        Evaluation rules:
        - Evaluate only the assigned topic, its objectives and its listed prerequisites.
        - Accept correct alternative wording and approaches. Do not require a memorized sentence.
        - Distinguish incorrect understanding, incomplete understanding, terminology mistakes, logic mistakes and syntax mistakes.
        - Never penalize a student for not knowing concepts outside the current assessment scope.
        - Give specific educational feedback. Explain the misunderstanding without revealing unnecessary advanced material.
        - Feedback must follow the requested application language.
        - Do not introduce later topics or concepts outside the assigned topic and its prerequisites.
        """;

    public static string Build(
        ILearningPathCatalog catalog,
        Topic topic,
        IReadOnlyList<TopicProgress> progress,
        IReadOnlyList<string> recentMistakes,
        string locale,
        string? lessonContent = null)
    {
        locale = RequestLocale.FromHeader(locale);
        var trackName = topic.CourseModule?.LanguageTrack?.Name ?? "Programming";
        var path = FindPath(catalog, topic, locale);

        var order = topic.LearningPathTopicOrder ?? topic.Order;
        var catalogTopic = path is null ? null : catalog.FindTopic(path.Id, order, locale);
        var catalogModule = path?.Modules.FirstOrDefault(m => m.Topics.Any(t => t.Order == order));
        var catalogTopics = path?.Modules.SelectMany(m => m.Topics).OrderBy(t => t.Order).ToList() ?? [];
        var previous = catalogTopics.Where(t => t.Order < order).OrderByDescending(t => t.Order).Take(3).ToList();

        var learned = progress
            .Where(p => p.Status == LearningProgressStatus.Mastered || p.MasteryScore >= 80)
            .Select(p => ResolveLocalizedTopicTitle(catalog, p.Topic, locale) ?? $"topic {p.TopicId}")
            .Distinct()
            .Take(12)
            .ToList();
        var needsReview = progress
            .Where(p => p.Status == LearningProgressStatus.NeedsReview)
            .Select(p => ResolveLocalizedTopicTitle(catalog, p.Topic, locale) ?? $"topic {p.TopicId}")
            .Distinct()
            .Take(8)
            .ToList();
        var prerequisites = topic.Prerequisites
            .Select(p => ResolveLocalizedTopicTitle(catalog, p.PrerequisiteTopic, locale) ?? $"topic {p.PrerequisiteTopicId}")
            .Distinct()
            .Take(8)
            .ToList();

        var objectives = topic.Objectives.Count == 0
            ? ["No approved objective was supplied. Treat the official topic title as the only authoritative scope."]
            : topic.Objectives.Take(8).Select(o => o.Description).ToList();

        var challenges = topic.Exercises.Count == 0
            ? ["No published challenge was supplied."]
            : topic.Exercises.Take(3).Select(e => $"{e.Title}: {e.Prompt}").ToList();
        var taughtContent = string.IsNullOrWhiteSpace(lessonContent)
            ? "No lesson explanation was supplied. Do not assume concepts that were not taught."
            : lessonContent.Trim().Length <= 8000
                ? lessonContent.Trim()
                : lessonContent.Trim()[..8000] + "\n(lesson text truncated)";

        return $$"""
            Application language directive:
            {{LanguageDirective(locale)}}

            {{TeacherRules}}

            Official curriculum context:
            Learning path: {{path?.Name ?? trackName}}
            Path id: {{path?.Id ?? "(unmapped)"}}
            Content policy: {{string.Join(" | ", path?.ContentPolicy ?? [])}}
            Language version: {{path?.LanguageVersion ?? "(not supplied)"}}
            Technology stack: {{string.Join(", ", path?.TechnologyStack ?? [])}}
            Module: {{catalogModule?.Title ?? topic.CourseModule?.Title ?? "(not supplied)"}}
            Module order: {{catalogModule?.Order.ToString() ?? "(not supplied)"}}
            Topic: {{catalogTopic?.Title ?? topic.Title}}
            Topic order: {{order}}

            Learning objectives:
            {{BulletList(objectives)}}

            Prerequisite topics:
            {{BulletList(prerequisites)}}

            Previous topics, already covered in the official path:
            {{BulletList(previous.Select(t => t.Title).ToList())}}

            Evidence of student knowledge:
            Mastered topics: {{BulletList(learned)}}
            Topics needing review: {{BulletList(needsReview)}}
            Current topic status: {{progress.FirstOrDefault(p => p.TopicId == topic.TopicId)?.Status.ToString() ?? "NotStarted"}}

            Recent mistakes from previous assessments:
            {{BulletList(recentMistakes)}}

            Published challenge exercises, for context only. Do not embed them into lesson text:
            {{BulletList(challenges)}}

            Topic description:
            {{topic.Description}}

            Taught concepts, examples and explanations from the current lesson:
            {{taughtContent}}
            """;
    }

    private static LearningPathItem? FindPath(ILearningPathCatalog catalog, Topic topic, string locale)
    {
        var trackName = topic.CourseModule?.LanguageTrack?.Name ?? "Programming";
        return (!string.IsNullOrWhiteSpace(topic.LearningPathId)
            ? catalog.FindById(topic.LearningPathId, locale)
            : null) ?? catalog.GetAll(locale).FirstOrDefault(p =>
            string.Equals(p.Name, trackName, StringComparison.OrdinalIgnoreCase));
    }

    private static string? ResolveLocalizedTopicTitle(ILearningPathCatalog catalog, Topic? topic, string locale)
    {
        if (topic is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(topic.LearningPathId) &&
            topic.LearningPathTopicOrder is int order &&
            catalog.FindTopic(topic.LearningPathId, order, locale) is { } catalogTopic)
        {
            return catalogTopic.Title;
        }

        return topic.Title;
    }

    private static string BulletList(IReadOnlyList<string> items) =>
        items.Count == 0 ? "- (none)" : string.Join("\n", items.Select(item => $"- {item}"));
}
