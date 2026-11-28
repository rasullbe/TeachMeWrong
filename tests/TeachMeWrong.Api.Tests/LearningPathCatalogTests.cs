using System.Text.Json;
using System.Text.RegularExpressions;
using TeachMeWrong.Api.LearningPath;

namespace TeachMeWrong.Api.Tests;

public class LearningPathCatalogTests
{
    private static readonly string CatalogDirectory = Path.Combine(AppContext.BaseDirectory, "LearningPath");
    private static readonly string[] Locales = ["ru", "en", "uz"];
    private static readonly Dictionary<string, int> ExpectedTopicCounts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["csharp-dotnet-10"] = 221,
        ["python-3-14"] = 291,
        ["javascript-backend"] = 364,
        ["java-backend"] = 413,
        ["go-backend"] = 380,
    };

    [Fact]
    public void Catalog_HasFifteenCompleteFiles()
    {
        var directories = Directory.GetDirectories(CatalogDirectory)
            .Where(dir => Directory.GetFiles(dir, "*.json").Length > 0)
            .ToList();

        Assert.Equal(5, directories.Count);
        Assert.Equal(15, Directory.GetFiles(CatalogDirectory, "*.json", SearchOption.AllDirectories).Length);

        foreach (var directory in directories)
        {
            var files = Directory.GetFiles(directory, "*.json")
                .Select(Path.GetFileNameWithoutExtension)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToArray();

            Assert.Equal(Locales.OrderBy(name => name, StringComparer.Ordinal), files);
        }
    }

    [Theory]
    [InlineData("ru")]
    [InlineData("en")]
    [InlineData("uz")]
    public void Catalog_LoadsEachLocaleWithFivePathsAndAllTopics(string locale)
    {
        var catalog = new LearningPathCatalog(CatalogDirectory);
        var paths = catalog.GetAll(locale);

        Assert.Equal(5, paths.Count);
        Assert.Equal(5, paths.Select(path => path.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(ExpectedTopicCounts.OrderBy(entry => entry.Key, StringComparer.Ordinal).Select(entry => entry.Key),
            paths.Select(path => path.Id).OrderBy(id => id, StringComparer.Ordinal));

        foreach (var path in paths)
        {
            Assert.Equal("ru", path.ContentLanguage);
            Assert.NotEmpty(path.ContentPolicy);
            Assert.NotEmpty(path.TechnologyStack);
            Assert.Equal(ExpectedTopicCounts[path.Id], path.Modules.Sum(module => module.Topics.Count));
            Assert.All(path.Modules, module =>
            {
                Assert.False(string.IsNullOrWhiteSpace(module.Title));
                Assert.NotEmpty(module.Topics);
                Assert.All(module.Topics, topic => Assert.False(string.IsNullOrWhiteSpace(topic.Title)));
            });
        }
    }

    [Fact]
    public void AllLocales_HaveIdenticalStructureAndStableIds()
    {
        var catalog = new LearningPathCatalog(CatalogDirectory);

        foreach (var expected in catalog.GetAll("ru"))
        {
            foreach (var locale in new[] { "en", "uz" })
            {
                var actual = catalog.FindById(expected.Id, locale);
                Assert.NotNull(actual);
                Assert.Equal(expected.Id, actual.Id);
                Assert.Equal(expected.Area, actual.Area);
                Assert.Equal(expected.ProgrammingLanguage, actual.ProgrammingLanguage);
                Assert.Equal(expected.LanguageVersion, actual.LanguageVersion);
                Assert.Equal(expected.TechnologyStack, actual.TechnologyStack);
                Assert.Equal(expected.ContentPolicy, actual.ContentPolicy);
                Assert.Equal(expected.Modules.Count, actual.Modules.Count);

                for (var index = 0; index < expected.Modules.Count; index++)
                {
                    Assert.Equal(expected.Modules[index].Order, actual.Modules[index].Order);
                    Assert.Equal(
                        expected.Modules[index].Topics.Select(topic => topic.Order),
                        actual.Modules[index].Topics.Select(topic => topic.Order));
                }
            }
        }
    }

    [Fact]
    public void UzbekFiles_UseNaturalTitlesInsteadOfEnglishCopies()
    {
        var catalog = new LearningPathCatalog(CatalogDirectory);
        var csharp = catalog.FindById("csharp-dotnet-10", "uz");

        Assert.NotNull(csharp);
        Assert.Contains(
            csharp.Modules.SelectMany(module => module.Topics),
            topic => topic.Order == 24 && topic.Title == "Abstract classlar va interfacelar");
        Assert.DoesNotContain(
            csharp.Modules.SelectMany(module => module.Topics),
            topic => topic.Order == 24 && topic.Title == "Abstract classes and interfaces");
    }

    [Fact]
    public void FindTopic_UsesStablePathIdAndOrderAcrossLocales()
    {
        var catalog = new LearningPathCatalog(CatalogDirectory);
        var expected = catalog.FindById("csharp-dotnet-10", "ru")!.Modules[1].Topics[2];

        foreach (var locale in Locales)
        {
            var actual = catalog.FindTopic("csharp-dotnet-10", expected.Order, locale);
            Assert.NotNull(actual);
            Assert.Equal(expected.Order, actual.Order);
            Assert.False(string.IsNullOrWhiteSpace(actual.Title));
        }
    }

    [Fact]
    public void UnsupportedLocale_FallsBackToRussian()
    {
        var catalog = new LearningPathCatalog(CatalogDirectory);

        Assert.Equal(catalog.GetAll("ru").Select(path => path.Name), catalog.GetAll("fr").Select(path => path.Name));
    }

    [Fact]
    public void CatalogFiles_HaveNoTranslationDictionariesOrMalformedText()
    {
        var chinese = new Regex("[\\u3400-\\u4dbf\\u4e00-\\u9fff]");

        foreach (var file in Directory.GetFiles(CatalogDirectory, "*.json", SearchOption.AllDirectories))
        {
            var json = File.ReadAllText(file);
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            Assert.False(root.TryGetProperty("nameTranslations", out _), $"Legacy translations in {file}.");
            Assert.False(chinese.IsMatch(json), $"Chinese text found in {file}.");

            foreach (var module in root.GetProperty("modules").EnumerateArray())
            {
                Assert.False(module.TryGetProperty("titleTranslations", out _), $"Legacy translations in {file}.");
                foreach (var topic in module.GetProperty("topics").EnumerateArray())
                {
                    Assert.False(topic.TryGetProperty("titleTranslations", out _), $"Legacy translations in {file}.");
                }
            }
        }
    }

    [Fact]
    public void Catalog_RejectsMissingLocaleFile()
    {
        var root = Path.Combine(Path.GetTempPath(), $"tmw-catalog-{Guid.NewGuid():N}");
        var pathDirectory = Path.Combine(root, "csharp-dotnet-10");
        Directory.CreateDirectory(pathDirectory);

        try
        {
            var source = Directory.GetDirectories(CatalogDirectory).First(dir => dir.EndsWith("csharp-dotnet-10"));
            foreach (var locale in new[] { "ru", "en" })
            {
                File.Copy(Path.Combine(source, $"{locale}.json"), Path.Combine(pathDirectory, $"{locale}.json"));
            }

            Assert.Throws<InvalidDataException>(() => new LearningPathCatalog(root));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void Catalog_RejectsStructuralMismatchBetweenLocales()
    {
        var root = Path.Combine(Path.GetTempPath(), $"tmw-catalog-{Guid.NewGuid():N}");
        var pathDirectory = Path.Combine(root, "csharp-dotnet-10");
        Directory.CreateDirectory(pathDirectory);

        try
        {
            var source = Directory.GetDirectories(CatalogDirectory).First(dir => dir.EndsWith("csharp-dotnet-10"));
            foreach (var locale in Locales)
            {
                File.Copy(Path.Combine(source, $"{locale}.json"), Path.Combine(pathDirectory, $"{locale}.json"));
            }

            var englishPath = Path.Combine(pathDirectory, "en.json");
            var json = File.ReadAllText(englishPath);
            File.WriteAllText(englishPath, json.Replace("\"order\": 221", "\"order\": 222"));

            Assert.Throws<InvalidDataException>(() => new LearningPathCatalog(root));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
