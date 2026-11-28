using System.Text;

namespace TeachMeWrong.Executor;

public sealed class DockerRunner : CodeRunnerBase
{
    private readonly RuntimeRegistry _registry;

    public DockerRunner(ExecutorOptions options, RuntimeRegistry registry) : base(options)
    {
        _registry = registry;
    }

    public override string Mode => "container";

    public override bool CanExecute(LanguageRuntime runtime) =>
        _registry.DockerAvailable && !string.IsNullOrWhiteSpace(runtime.DockerImage);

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
                "Docker daemon or language image is unavailable.");
        }

        var workspace = CreateWorkspace();
        try
        {
            WriteSource(workspace, runtime.Name, request.Code);
            var command = BuildCommand(runtime.Name);
            var arguments = BuildArguments(workspace, runtime.DockerImage!, command);
            var run = await ProcessExecution.RunAsync(
                Options.DockerBinary,
                arguments,
                workspace,
                request.TimeoutMs,
                Options.MaxStdoutBytes,
                Options.MaxStderrBytes,
                request.Stdin,
                cancellationToken: cancellationToken);

            if (run.ExitCode == 125 && !run.TimedOut)
            {
                var infrastructureFailure = Failure(
                    request,
                    runtime,
                    ExecutionStatus.InfrastructureError,
                    Trim($"Docker could not start the sandbox: {run.Stderr}"));
                infrastructureFailure.Stderr = run.Stderr;
                infrastructureFailure.DurationMs = run.DurationMs;
                return infrastructureFailure;
            }

            return MapResult(run, request, runtime, "run");
        }
        finally
        {
            Cleanup(workspace);
        }
    }

    private static string BuildCommand(string language) => language switch
    {
        "csharp" => "export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 DOTNET_CLI_HOME=/tmp && " +
                    "dotnet new console --force -o app >/dev/null && cp Program.cs app/Program.cs && " +
                    "cd app && dotnet run",
        "python" => "python /workspace/main.py",
        "javascript" => "node /workspace/index.js",
        "typescript" => "node /workspace/index.ts",
        "java" => "javac /workspace/Main.java && java -cp /workspace Main",
        "go" => "GO111MODULE=off GOCACHE=/tmp/gocache go run /workspace/main.go",
        _ => throw new InvalidOperationException($"Unsupported language: {language}"),
    };

    private string BuildArguments(string workspace, string image, string command)
    {
        var args = new StringBuilder();
        args.Append("run --rm -i");
        args.Append(" --network none");
        args.Append($" --cpus {Options.MaxCpuCount.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
        args.Append($" --memory {Options.MaxContainerMemoryMb}m");
        args.Append($" --memory-swap {Options.MaxContainerMemoryMb}m");
        args.Append($" --pids-limit {Options.MaxProcesses}");
        args.Append(" --read-only");
        args.Append(" --tmpfs /tmp:rw,size=64m,mode=1777");
        args.Append(" --cap-drop ALL");
        args.Append(" --security-opt no-new-privileges");
        args.Append(" --user 65534:65534");
        args.Append($" -v {Quote(workspace)}:/workspace:rw");
        args.Append(" -w /workspace");
        args.Append($" {Quote(image)} sh -c {Quote(command)}");
        return args.ToString();
    }

    private static string Quote(string value) => $"\"{value.Replace("\"", "\\\"")}\"";

    private static string Trim(string value) =>
        value.Length <= 2000 ? value : value[..2000] + "...";
}
