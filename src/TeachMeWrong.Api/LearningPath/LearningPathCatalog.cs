using System.Text.Json;

namespace TeachMeWrong.Api.LearningPath;

public sealed class LearningPathCatalog : ILearningPathCatalog
{
    private readonly IReadOnlyList<LearningPath> _learningPaths;

    public LearningPathCatalog()
        : this(Path.Combine(AppContext.BaseDirectory, "LearningPath"))
    {
    }

    public LearningPathCatalog(string directory)
    {
        if (!Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException($"Learning path directory was not found: {directory}");
        }

        _learningPaths = Directory.GetFiles(directory, "*.json")
            .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
            .Select(Load)
            .ToList()
            .AsReadOnly();

        if (_learningPaths.Count == 0)
        {
            throw new InvalidDataException($"No learning path JSON files were found in: {directory}");
        }

        var duplicateId = _learningPaths
            .GroupBy(path => path.Id, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => string.IsNullOrWhiteSpace(group.Key) || group.Count() > 1);

        if (duplicateId is not null)
        {
            throw new InvalidDataException($"Learning path id is empty or duplicated: '{duplicateId.Key}'.");
        }
    }

    public IReadOnlyList<LearningPath> GetAll() => _learningPaths;

    public LearningPath? FindById(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return _learningPaths.FirstOrDefault(path => path.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    public LearningTopic? FindTopic(string learningPathId, int topicOrder) =>
        FindById(learningPathId)?.Modules
            .SelectMany(module => module.Topics)
            .FirstOrDefault(topic => topic.Order == topicOrder);

    private static LearningPath Load(string file)
    {
        var json = File.ReadAllText(file);
        var learningPath = JsonSerializer.Deserialize<LearningPath>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidDataException($"Learning path JSON is empty or invalid: {file}");

        Validate(learningPath, file);
        return learningPath;
    }

    private static void Validate(LearningPath learningPath, string file)
    {
        if (string.IsNullOrWhiteSpace(learningPath.Id) ||
            string.IsNullOrWhiteSpace(learningPath.Name) ||
            string.IsNullOrWhiteSpace(learningPath.Area) ||
            string.IsNullOrWhiteSpace(learningPath.ProgrammingLanguage) ||
            string.IsNullOrWhiteSpace(learningPath.ContentLanguage) ||
            learningPath.Modules.Count == 0)
        {
            throw new InvalidDataException($"Learning path metadata or modules are incomplete: {file}");
        }

        var expectedModuleOrder = 1;
        var expectedTopicOrder = 1;

        foreach (var module in learningPath.Modules)
        {
            if (module.Order != expectedModuleOrder++ ||
                string.IsNullOrWhiteSpace(module.Title) ||
                module.Topics.Count == 0)
            {
                throw new InvalidDataException($"Learning path modules must have sequential order, a title, and topics: {file}");
            }

            foreach (var topic in module.Topics)
            {
                if (topic.Order != expectedTopicOrder++ || string.IsNullOrWhiteSpace(topic.Title))
                {
                    throw new InvalidDataException($"Learning path topics must have sequential order and a title: {file}");
                }
            }
        }
    }
}
