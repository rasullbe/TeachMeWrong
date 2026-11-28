using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.LearningPath;
using TeachMeWrong.Api.Localization;

namespace TeachMeWrong.Api.Services;

/// <summary>
/// Localizes the generated stage exercises without touching authored exercises.
/// Authored exercises keep their original title and prompt.
/// </summary>
public static class ExerciseLocalization
{
    private const string PracticePrefix = "Within the official module";
    private const string TeachMeWrongPrefix = "Using only the authoritative scope";
    private const string KnowledgeCheckPrefix = "Without relying on memorized wording";

    public static Exercise Localize(
        Exercise exercise,
        Topic? topic,
        ILearningPathCatalog catalog,
        string locale)
    {
        locale = RequestLocale.FromHeader(locale);
        if (topic is null || !IsGenerated(exercise))
        {
            return exercise;
        }

        var path = string.IsNullOrWhiteSpace(topic.LearningPathId)
            ? null
            : catalog.FindById(topic.LearningPathId, locale);
        var order = topic.LearningPathTopicOrder ?? topic.Order;
        var catalogTopic = path is null ? null : catalog.FindTopic(path.Id, order, locale);
        if (path is null || catalogTopic is null)
        {
            return exercise;
        }

        var topicTitle = catalogTopic.Title;
        var module = path.Modules.FirstOrDefault(m => m.Topics.Any(t => t.Order == order));
        var moduleTitle = module?.Title ?? topicTitle;
        var stack = path.TechnologyStack.Count == 0
            ? "the configured technology stack"
            : string.Join(", ", path.TechnologyStack);

        var title = exercise.Type switch
        {
            ExerciseType.Coding => locale switch
            {
                "uz" => $"Amaliyot: {topicTitle}",
                "en" => $"Practice: {topicTitle}",
                _ => $"Практика: {topicTitle}"
            },
            ExerciseType.ErrorDetection => $"Teach Me Wrong: {topicTitle}",
            ExerciseType.ExplainError => locale switch
            {
                "uz" => $"Bilimni tekshirish: {topicTitle}",
                "en" => $"Knowledge check: {topicTitle}",
                _ => $"Проверка знаний: {topicTitle}"
            },
            _ => exercise.Title
        };

        var prompt = exercise.Type switch
        {
            ExerciseType.Coding => Practice(locale, topicTitle, moduleTitle, path.LanguageVersion, stack),
            ExerciseType.ErrorDetection => TeachMeWrong(locale, topicTitle, moduleTitle, path.LanguageVersion, stack),
            ExerciseType.ExplainError => KnowledgeCheck(locale, topicTitle, moduleTitle, path.LanguageVersion, stack),
            _ => exercise.Prompt
        };

        return new Exercise
        {
            ExerciseId = exercise.ExerciseId,
            TopicId = exercise.TopicId,
            RubricId = exercise.RubricId,
            Order = exercise.Order,
            Type = exercise.Type,
            Difficulty = exercise.Difficulty,
            MaximumScore = exercise.MaximumScore,
            IsPublished = exercise.IsPublished,
            Title = title,
            Prompt = prompt,
            ReferenceAnswer = exercise.ReferenceAnswer,
            Rubric = exercise.Rubric
        };
    }

    private static bool IsGenerated(Exercise exercise) =>
        exercise.Prompt.StartsWith(PracticePrefix, StringComparison.Ordinal) ||
        exercise.Prompt.StartsWith(TeachMeWrongPrefix, StringComparison.Ordinal) ||
        exercise.Prompt.StartsWith(KnowledgeCheckPrefix, StringComparison.Ordinal);

    private static string Practice(string locale, string topic, string module, string version, string stack) =>
        locale switch
        {
            "uz" => $"Rasmiy «{module}» moduli doirasida «{topic}» mavzusini {version} va {stack} uchun kichik vazifada qo‘llang. " +
                    "Kod yoki aniq bajariladigan qadamlar keltiring, kutilgan natijani ayting va yondashuv nima uchun bu mavzu uchun to‘g‘ri ekanini tushuntiring. " +
                    "Dars doirasidan chiqmang. Ekvivalent to‘g‘ri yechimlar qabul qilinadi.",
            "en" => $"Within the official module '{module}', apply the topic '{topic}' to a small task " +
                    $"valid for {version} with {stack}. Provide code or precise executable steps, state the expected result, " +
                    "and explain why the approach is correct for this topic. " +
                    "Stay inside the lesson scope. Equivalent correct solutions are accepted.",
            _ => $"В рамках официального модуля «{module}» примените тему «{topic}» в небольшой задаче для {version} со стеком {stack}. " +
                 "Приведите код или точные исполняемые шаги, укажите ожидаемый результат и объясните, почему подход корректен для этой темы. " +
                 "Оставайтесь в рамках урока. Эквивалентные корректные решения принимаются."
        };

    private static string TeachMeWrong(string locale, string topic, string module, string version, string stack) =>
        locale switch
        {
            "uz" => $"Rasmiy «{module}» moduli doirasida «{topic}» mavzusini {version} va {stack} sharoitida tahlil qiling. " +
                    "Bitta aniq noto‘g‘ri fikr yoki keng tarqalgan tushunmovchilikni toping. " +
                    "Xato fikrni ayting, nima uchun noto‘g‘ri ekanini tushuntiring, tuzatilgan variantni bering va tuzatishni tasdiqlovchi tamoyilni nomlang. " +
                    "Javob formati: 1. Xato. 2. Tuzatish. 3. Nima uchun muhim. Dars doirasida qoling. To‘g‘ri alternativalar qabul qilinadi.",
            "en" => $"Within the official module '{module}', analyse the topic '{topic}' " +
                    $"as it applies to {version} with {stack}. Identify one concrete incorrect claim or common misconception. " +
                    "State the mistaken claim, explain why it is wrong, give a corrected version, and name the principle that confirms the correction. " +
                    "Answer format: 1. Mistake. 2. Correction. 3. Why it matters. " +
                    "Stay inside the lesson scope. Correct alternatives are accepted.",
            _ => $"В рамках официального модуля «{module}» проанализируйте тему «{topic}» применительно к {version} со стеком {stack}. " +
                 "Найдите одно конкретное неверное утверждение или распространённое заблуждение. " +
                 "Сформулируйте ошибочное утверждение, объясните, почему оно неверно, дайте исправленный вариант и назовите принцип, подтверждающий исправление. " +
                 "Формат ответа: 1. Ошибка. 2. Исправление. 3. Почему это важно. Оставайтесь в рамках урока. Корректные альтернативы принимаются."
        };

    private static string KnowledgeCheck(string locale, string topic, string module, string version, string stack) =>
        locale switch
        {
            "uz" => $"Yodlangan iboralarga tayanmasdan, rasmiy «{module}» modulidagi «{topic}» mavzusini {version} va {stack} uchun tushuntiring. " +
                    "Bu mavzuning aniq chegarasini faqat shu mavzugacha kiritilgan tushunchalar bilan ko‘rsating. Keyingi mavzularni tushuntirmang va ularga tayanmang. " +
                    "So‘ng tushuntirishingiz qaysi tushunmovchilikning oldini olishini ayting. " +
                    "Ma’no aniq bo‘lsa, ekvivalent iboralar to‘g‘ri hisoblanadi.",
            "en" => $"Without relying on memorized wording, explain '{topic}' from the official module '{module}' " +
                    $"as it applies to {version} with {stack}. Show the precise boundary of this topic using only concepts " +
                    "introduced up to and including this topic. Do not describe or assume any later topic. " +
                    "Then name one misunderstanding your explanation prevents. " +
                    "Equivalent wording is correct when the meaning is accurate.",
            _ => $"Не опираясь на заученные формулировки, объясните тему «{topic}» из официального модуля «{module}» применительно к {version} со стеком {stack}. " +
                 "Покажите точную границу этой темы, используя только понятия, введённые до неё и в ней самой. " +
                 "Не описывайте и не предполагайте последующие темы. " +
                 "Затем назовите одно заблуждение, которое предотвращает ваше объяснение. " +
                 "Эквивалентные формулировки верны, если смысл точен."
        };
}
