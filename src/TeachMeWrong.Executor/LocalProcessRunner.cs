using System.Diagnostics;

namespace TeachMeWrong.Executor;

public sealed class LocalProcessRunner(ExecutorOptions options) : CodeRunnerBase(options)
{
    public override string Mode => "local-process";

    public override bool CanExecute(LanguageRuntime runtime) =>
        Options.AllowLocalProcessExecution && runtime.LocalAvailable;

    public override async Task<ExecuteResult> ExecuteAsync(
        ExecuteRequest request,
        LanguageRuntime runtime,
        CancellationToken cancellationToken)
    {
        if (!CanExecute(runtime))
        {
            return Failure(
                request,
                runtime,
                ExecutionStatus.InfrastructureError,
                "Local process execution is disabled or the runtime is not installed.");
        }

        var workspace = CreateWorkspace();
        try
        {
            return runtime.Name switch
            {
                "csharp" => await RunCSharpAsync(request, runtime, workspace, cancellationToken),
                "python" => await RunSimpleAsync(request, runtime, workspace, "python", "main.py", cancellationToken),
                "javascript" => await RunSimpleAsync(request, runtime, workspace, "node", "index.js", cancellationToken),
                "typescript" => await RunSimpleAsync(request, runtime, workspace, "node", "index.ts", cancellationToken),
                "java" => await RunJavaAsync(request, runtime, workspace, cancellationToken),
                "go" => await RunGoAsync(request, runtime, workspace, cancellationToken),
                _ => Failure(request, runtime, ExecutionStatus.UnsupportedLanguage, $"Unsupported language: {runtime.Name}."),
            };
        }
        finally
        {
            Cleanup(workspace);
        }
    }

    private async Task<ExecuteResult> RunSimpleAsync(
        ExecuteRequest request,
        LanguageRuntime runtime,
        string workspace,
        string executable,
        string fileName,
        CancellationToken cancellationToken)
    {
        var source = WriteSource(workspace, runtime.Name, request.Code);
        var run = await RunAsync(
            executable,
            Quote(workspace + Path.DirectorySeparatorChar + fileName),
            workspace,
            request.TimeoutMs,
            stdin: request.Stdin,
            cancellationToken: cancellationToken);

        return MapResult(run, request, runtime, "run");
    }

    private async Task<ExecuteResult> RunCSharpAsync(
        ExecuteRequest request,
        LanguageRuntime runtime,
        string workspace,
        CancellationToken cancellationToken)
    {
        WriteSource(workspace, "csharp", request.Code);
        var project = Path.Combine(workspace, "runner.csproj");
        await File.WriteAllTextAsync(project,
            """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>disable</Nullable>
                <AssemblyName>runner</AssemblyName>
              </PropertyGroup>
            </Project>
            """, cancellationToken);

        var emptySource = Path.Combine(Options.WorkRoot, "empty-nuget-source");
        Directory.CreateDirectory(emptySource);
        var environment = new Dictionary<string, string>
        {
            ["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1",
            ["DOTNET_NOLOGO"] = "1",
            ["DOTNET_SKIP_FIRST_TIME_EXPERIENCE"] = "1",
            ["NUGET_PACKAGES"] = Path.Combine(Options.WorkRoot, "nuget-packages"),
        };

        var compileTimeout = Math.Min(request.TimeoutMs, 20_000);
        var restore = await RunAsync(
            "dotnet",
            $"restore {Quote(project)} --source {Quote(emptySource)} --ignore-failed-sources",
            workspace,
            compileTimeout,
            environment: environment,
            cancellationToken: cancellationToken);
        if (restore.ExitCode != 0 && !restore.TimedOut)
        {
            var result = MapResult(restore, request, runtime, "compile");
            result.Details = "C# project restore failed.";
            return result;
        }

        var build = await RunAsync(
            "dotnet",
            $"build {Quote(project)} -c Release --no-restore -v quiet",
            workspace,
            compileTimeout,
            environment: environment,
            cancellationToken: cancellationToken);
        if (build.ExitCode != 0 || build.TimedOut || build.OutputLimitExceeded)
        {
            return MapResult(build, request, runtime, "compile");
        }

        var dll = Path.Combine(workspace, "bin", "Release", "net10.0", "runner.dll");
        var run = await RunAsync(
            "dotnet",
            $"exec {Quote(dll)}",
            workspace,
            request.TimeoutMs,
            stdin: request.Stdin,
            environment: environment,
            cancellationToken: cancellationToken);
        return MapResult(run, request, runtime, "run");
    }

    private async Task<ExecuteResult> RunJavaAsync(
        ExecuteRequest request,
        LanguageRuntime runtime,
        string workspace,
        CancellationToken cancellationToken)
    {
        var source = WriteSource(workspace, "java", request.Code);
        var compile = await RunAsync(
            "javac",
            Quote(source),
            workspace,
            Math.Min(request.TimeoutMs, 20_000),
            cancellationToken: cancellationToken);
        if (compile.ExitCode != 0 || compile.TimedOut || compile.OutputLimitExceeded)
        {
            return MapResult(compile, request, runtime, "compile");
        }

        var run = await RunAsync(
            "java",
            "-cp . Main",
            workspace,
            request.TimeoutMs,
            stdin: request.Stdin,
            cancellationToken: cancellationToken);
        return MapResult(run, request, runtime, "run");
    }

    private async Task<ExecuteResult> RunGoAsync(
        ExecuteRequest request,
        LanguageRuntime runtime,
        string workspace,
        CancellationToken cancellationToken)
    {
        var source = WriteSource(workspace, "go", request.Code);
        var environment = new Dictionary<string, string>
        {
            ["GO111MODULE"] = "off",
            ["GOCACHE"] = Path.Combine(Options.WorkRoot, "go-cache"),
            ["GOPATH"] = Path.Combine(Options.WorkRoot, "go-path"),
            ["GOTMPDIR"] = workspace,
        };

        var output = Path.Combine(workspace, "runner" + (OperatingSystem.IsWindows() ? ".exe" : ""));
        var compile = await RunAsync(
            "go",
            $"build -o {Quote(output)} {Quote(source)}",
            workspace,
            Math.Min(request.TimeoutMs, 20_000),
            environment: environment,
            cancellationToken: cancellationToken);
        if (compile.ExitCode != 0 || compile.TimedOut || compile.OutputLimitExceeded)
        {
            return MapResult(compile, request, runtime, "compile");
        }

        var run = await RunAsync(
            output,
            string.Empty,
            workspace,
            request.TimeoutMs,
            stdin: request.Stdin,
            environment: environment,
            cancellationToken: cancellationToken);
        return MapResult(run, request, runtime, "run");
    }

    private Task<ProcessRunResult> RunAsync(
        string executable,
        string arguments,
        string workspace,
        int timeoutMs,
        string? stdin = null,
        IReadOnlyDictionary<string, string>? environment = null,
        CancellationToken cancellationToken = default) =>
        ProcessExecution.RunAsync(
            executable,
            arguments,
            workspace,
            timeoutMs,
            Options.MaxStdoutBytes,
            Options.MaxStderrBytes,
            stdin,
            environment,
            process => WindowsJobGuard.TryAttach(
                process,
                Options.MaxLocalProcessMemoryMb,
                Options.MaxProcesses) ?? NullGuard.Instance,
            cancellationToken);

    private static string Quote(string value) => $"\"{value.Replace("\"", "\\\"")}\"";

    private sealed class NullGuard : IDisposable
    {
        public static readonly NullGuard Instance = new();
        public void Dispose() { }
    }
}
