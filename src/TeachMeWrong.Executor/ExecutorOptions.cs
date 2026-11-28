namespace TeachMeWrong.Executor;

public enum ExecutionMode
{
    Auto,
    Docker,
    LocalProcess,
}

public sealed class ExecutorOptions
{
    public ExecutionMode Mode { get; init; } = ExecutionMode.Auto;
    public string SharedSecret { get; init; } = string.Empty;
    public string DockerBinary { get; init; } = "docker";
    public bool AllowLocalProcessExecution { get; init; }
    public int MaxStdoutBytes { get; init; } = 65_536;
    public int MaxStderrBytes { get; init; } = 65_536;
    public int MaxContainerMemoryMb { get; init; } = 256;
    public int MaxLocalProcessMemoryMb { get; init; } = 1024;
    public double MaxCpuCount { get; init; } = 0.5;
    public int MaxProcesses { get; init; } = 64;
    public string WorkRoot { get; init; } = Path.Combine(Path.GetTempPath(), "tmw-executor");
    public IReadOnlyDictionary<string, string> Images { get; init; } = new Dictionary<string, string>();

    public static ExecutorOptions From(IConfiguration configuration)
    {
        var section = configuration.GetSection("CodeExecutor");
        var images = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["csharp"] = "mcr.microsoft.com/dotnet/sdk:10.0",
            ["python"] = "python:3.13-slim",
            ["javascript"] = "node:22-alpine",
            ["typescript"] = "node:22-alpine",
            ["java"] = "eclipse-temurin:25-jdk",
            ["go"] = "golang:1.25-alpine",
        };
        foreach (var item in section.GetSection("Images").GetChildren())
        {
            if (!string.IsNullOrWhiteSpace(item.Value)) images[item.Key] = item.Value!;
        }

        return new ExecutorOptions
        {
            Mode = Enum.TryParse<ExecutionMode>(section["Mode"], ignoreCase: true, out var mode)
                ? mode
                : ExecutionMode.Auto,
            SharedSecret = section["SharedSecret"] ?? string.Empty,
            DockerBinary = section["DockerBinary"] ?? "docker",
            AllowLocalProcessExecution = section.GetValue<bool>("AllowLocalProcessExecution"),
            MaxStdoutBytes = section.GetValue("MaxStdoutBytes", 65_536),
            MaxStderrBytes = section.GetValue("MaxStderrBytes", 65_536),
            MaxContainerMemoryMb = section.GetValue("MaxContainerMemoryMb", 256),
            MaxLocalProcessMemoryMb = section.GetValue("MaxLocalProcessMemoryMb", 1024),
            MaxCpuCount = section.GetValue("MaxCpuCount", 0.5),
            MaxProcesses = section.GetValue("MaxProcesses", 64),
            WorkRoot = string.IsNullOrWhiteSpace(section["WorkRoot"])
                ? Path.Combine(Path.GetTempPath(), "tmw-executor")
                : section["WorkRoot"]!,
            Images = images,
        };
    }
}
