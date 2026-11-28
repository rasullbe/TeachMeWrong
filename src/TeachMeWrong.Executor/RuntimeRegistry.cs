using System.Diagnostics;

namespace TeachMeWrong.Executor;

public sealed record LanguageRuntime(
    string Name,
    string DisplayName,
    string? LocalExecutable,
    string? DockerImage,
    bool LocalAvailable,
    bool DockerAvailable,
    string? UnavailableReason)
{
    public bool Available => DockerAvailable || LocalAvailable;
}

public sealed class RuntimeRegistry
{
    private static readonly IReadOnlyList<LanguageDefinition> Definitions =
    [
        new("csharp", "C#", "dotnet", "mcr.microsoft.com/dotnet/sdk:10.0"),
        new("python", "Python", "python", "python:3.13-slim"),
        new("javascript", "JavaScript", "node", "node:22-alpine"),
        new("typescript", "TypeScript", "node", "node:22-alpine"),
        new("java", "Java", "javac", "eclipse-temurin:25-jdk"),
        new("go", "Go", "go", "golang:1.25-alpine", "version"),
    ];

    private readonly ExecutorOptions _options;
    private readonly IReadOnlyDictionary<string, LanguageRuntime> _runtimes;
    private readonly bool _dockerAvailable;

    public RuntimeRegistry(ExecutorOptions options)
    {
        _options = options;
        _dockerAvailable = DetectDocker(options);
        _runtimes = Definitions.ToDictionary(
            definition => definition.Name,
            definition => BuildRuntime(definition),
            StringComparer.OrdinalIgnoreCase);
    }

    public bool DockerAvailable => _dockerAvailable;

    public LanguageRuntime? Get(string language)
    {
        _runtimes.TryGetValue(language.Trim().ToLowerInvariant(), out var runtime);
        return runtime;
    }

    public IReadOnlyList<LanguageRuntime> GetAll() => _runtimes.Values.ToArray();

    private LanguageRuntime BuildRuntime(LanguageDefinition definition)
    {
        var localAvailable = definition.LocalExecutable is not null &&
                             ExecutableExists(definition.LocalExecutable, definition.VersionArgument);
        var dockerAvailable = _dockerAvailable &&
                              _options.Images.TryGetValue(definition.Name, out var configuredImage) &&
                              !string.IsNullOrWhiteSpace(configuredImage);

        string? reason = null;
        if (!dockerAvailable && !localAvailable)
        {
            reason = _dockerAvailable
                ? $"No runtime or Docker image is configured for {definition.DisplayName}."
                : "Docker daemon is unavailable and no local runtime is installed.";
        }

        return new LanguageRuntime(
            definition.Name,
            definition.DisplayName,
            definition.LocalExecutable,
            _options.Images.TryGetValue(definition.Name, out var image) ? image : definition.DockerImage,
            localAvailable,
            dockerAvailable,
            reason);
    }

    private static bool ExecutableExists(string executable, string versionArgument = "--version")
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = executable,
                Arguments = versionArgument,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = Process.Start(startInfo);
            if (process is null) return false;
            if (!process.WaitForExit(5000))
            {
                process.Kill(entireProcessTree: true);
                return false;
            }

            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }

    private static bool DetectDocker(ExecutorOptions options)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = options.DockerBinary,
                Arguments = "version --format {{.Server.Version}}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = Process.Start(startInfo);
            if (process is null) return false;
            if (!process.WaitForExit(5000))
            {
                process.Kill(entireProcessTree: true);
                return false;
            }

            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }

    private sealed record LanguageDefinition(
        string Name,
        string DisplayName,
        string? LocalExecutable,
        string? DockerImage,
        string VersionArgument = "--version");
}
