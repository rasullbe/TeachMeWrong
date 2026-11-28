using System.Text.Json;

namespace TeachMeWrong.Api.LearningPath;

/// <summary>
/// Loads one complete physical JSON file per learning path and locale.
/// Russian remains the stable source for database reconciliation; all three
/// locale catalogs share identical structural metadata and topic ids (orders).
/// </summary>
public sealed class LearningPathCatalog : ILearningPathCatalog
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly Dictionary<string, Dictionary<string, LearningPath>> _pathsByLocale;
    private readonly string[] _orderedPathIds;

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

        var directories = Directory.GetDirectories(directory)
            .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (directories.Count == 0)
        {
            throw new InvalidDataException($"No learning path directories were found in: {directory}");
        }

        _pathsByLocale = LearningPathLocalization.SupportedLanguages.ToDictionary(
            locale => locale,
            _ => new Dictionary<string, LearningPath>(StringComparer.OrdinalIgnoreCase),
            StringComparer.Ordinal);

        var orderedPathIds = new List<string>();

        foreach (var pathDirectory in directories)
        {
            LoadPathDirectory(pathDirectory, orderedPathIds);
        }

        var duplicateId = _pathsByLocale[LearningPathLocalization.Normalize(null)]
            .GroupBy(entry => entry.Key, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicateId is not null)
        {
            throw new InvalidDataException($"Learning path id is duplicated: '{duplicateId.Key}'.");
        }

        _orderedPathIds = orderedPathIds.ToArray();
    }

    public IReadOnlyList<LearningPath> GetAll(string? locale = null)
    {
        var paths = LocalePaths(locale);
        return _orderedPathIds
            .Where(paths.ContainsKey)
            .Select(id => paths[id])
            .ToList()
            .AsReadOnly();
    }

    public LearningPath? FindById(string id, string? locale = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return LocalePaths(locale).GetValueOrDefault(id);
    }

    public LearningTopic? FindTopic(string learningPathId, int topicOrder, string? locale = null) =>
        FindById(learningPathId, locale)?.Modules
            .SelectMany(module => module.Topics)
            .FirstOrDefault(topic => topic.Order == topicOrder);

    private Dictionary<string, LearningPath> LocalePaths(string? locale) =>
        _pathsByLocale[LearningPathLocalization.Normalize(locale)];

    private void LoadPathDirectory(string pathDirectory, List<string> orderedPathIds)
    {
        var directoryName = Path.GetFileName(pathDirectory);
        var files = Directory.GetFiles(pathDirectory, "*.json")
            .ToDictionary(file => Path.GetFileNameWithoutExtension(file), StringComparer.OrdinalIgnoreCase);

        var unexpected = files.Keys
            .Where(file => !LearningPathLocalization.SupportedLanguages.Contains(file, StringComparer.OrdinalIgnoreCase))
            .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (unexpected.Count > 0)
        {
            throw new InvalidDataException(
                $"Learning path directory '{directoryName}' contains unsupported locale files: {string.Join(", ", unexpected)}.");
        }

        var missing = LearningPathLocalization.SupportedLanguages
            .Where(locale => !files.ContainsKey(locale))
            .ToList();

        if (missing.Count > 0)
        {
            throw new InvalidDataException(
                $"Learning path directory '{directoryName}' is missing locale files: {string.Join(", ", missing)}.");
        }

        string? expectedSignature = null;

        foreach (var locale in LearningPathLocalization.SupportedLanguages)
        {
            var path = Load(files[locale], locale);
            var signature = StructuralSignature(path);

            if (locale == LearningPathLocalization.Normalize(null))
            {
                expectedSignature = signature;
                orderedPathIds.Add(path.Id);
            }
            else if (!string.Equals(signature, expectedSignature, StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    $"Learning path '{path.Id}' has different structure in '{locale}.json'. " +
                    "All locales must contain identical ids, metadata, module order and topic order.");
            }

            if (!_pathsByLocale[locale].TryAdd(path.Id, path))
            {
                throw new InvalidDataException($"Learning path id is duplicated for locale '{locale}': '{path.Id}'.");
            }
        }
    }

    private static LearningPath Load(string file, string locale)
    {
        LearningPath? learningPath;

        try
        {
            learningPath = JsonSerializer.Deserialize<LearningPath>(File.ReadAllText(file), JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException($"Learning path JSON is malformed: {file}", exception);
        }

        if (learningPath is null)
        {
            throw new InvalidDataException($"Learning path JSON is empty or invalid: {file}");
        }

        Validate(learningPath, locale, file);
        return learningPath;
    }

    private static void Validate(LearningPath learningPath, string locale, string file)
    {
        if (string.IsNullOrWhiteSpace(learningPath.Id) ||
            string.IsNullOrWhiteSpace(learningPath.Name) ||
            string.IsNullOrWhiteSpace(learningPath.Area) ||
            string.IsNullOrWhiteSpace(learningPath.ProgrammingLanguage) ||
            !string.Equals(learningPath.ContentLanguage, "ru", StringComparison.OrdinalIgnoreCase) ||
            learningPath.Modules.Count == 0)
        {
            throw new InvalidDataException($"Learning path metadata or modules are incomplete: {file}");
        }

        if (learningPath.TechnologyStack.Count == 0 ||
            learningPath.TechnologyStack.Any(string.IsNullOrWhiteSpace) ||
            learningPath.ContentPolicy.Count == 0 ||
            learningPath.ContentPolicy.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidDataException($"Learning path metadata lists are incomplete: {file}");
        }

        if (learningPath.Version <= 0)
        {
            throw new InvalidDataException($"Learning path version must be positive: {file}");
        }

        var expectedModuleOrder = 1;
        var expectedTopicOrder = 1;

        foreach (var module in learningPath.Modules)
        {
            if (module.Order != expectedModuleOrder++ ||
                string.IsNullOrWhiteSpace(module.Title) ||
                module.Topics.Count == 0)
            {
                throw new InvalidDataException(
                    $"Learning path modules must have sequential order, a title, and topics: {file}");
            }

            foreach (var topic in module.Topics)
            {
                if (topic.Order != expectedTopicOrder++ || string.IsNullOrWhiteSpace(topic.Title))
                {
                    throw new InvalidDataException(
                        $"Learning path topics must have sequential order and a non-empty localized title: {file}");
                }
            }
        }

        _ = locale;
    }

    private static string StructuralSignature(LearningPath path) => string.Join(
        "|",
        path.Id,
        path.Area,
        path.ProgrammingLanguage,
        path.ContentLanguage,
        path.LanguageVersion,
        path.Version,
        string.Join(",", path.TechnologyStack),
        string.Join(",", path.ContentPolicy),
        string.Join(";", path.Modules.Select(module =>
            $"{module.Order}:{string.Join(",", module.Topics.Select(topic => topic.Order))}")));
}
