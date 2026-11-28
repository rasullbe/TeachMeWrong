namespace TeachMeWrong.Executor;

public interface ICodeRunner
{
    string Mode { get; }
    bool CanExecute(LanguageRuntime runtime);
    Task<ExecuteResult> ExecuteAsync(
        ExecuteRequest request,
        LanguageRuntime runtime,
        CancellationToken cancellationToken);
}

public abstract class CodeRunnerBase : ICodeRunner
{
    protected readonly ExecutorOptions Options;

    protected CodeRunnerBase(ExecutorOptions options)
    {
        Options = options;
    }

    public abstract string Mode { get; }

    public abstract bool CanExecute(LanguageRuntime runtime);

    public abstract Task<ExecuteResult> ExecuteAsync(
        ExecuteRequest request,
        LanguageRuntime runtime,
        CancellationToken cancellationToken);

    protected static string SourceFileName(string language) => language.ToLowerInvariant() switch
    {
        "python" => "main.py",
        "javascript" => "index.js",
        "typescript" => "index.ts",
        "java" => "Main.java",
        "go" => "main.go",
        _ => "Program.cs",
    };

    protected static string WriteSource(string directory, string language, string code)
    {
        var path = Path.Combine(directory, SourceFileName(language));
        File.WriteAllText(path, code);
        return path;
    }

    protected ExecuteResult MapResult(
        ProcessRunResult run,
        ExecuteRequest request,
        LanguageRuntime runtime,
        string stage,
        string? compileOutput = null)
    {
        var stdout = string.IsNullOrEmpty(compileOutput) ? run.Stdout : compileOutput + run.Stdout;
        var stderr = run.Stderr;

        var status = run.OutputLimitExceeded
            ? ExecutionStatus.OutputLimitExceeded
            : run.TimedOut
                ? ExecutionStatus.TimedOut
                : run.ExitCode == 0
                    ? ExecutionStatus.Succeeded
                    : stage == "compile" || LooksLikeSyntaxError(stderr)
                        ? ExecutionStatus.CompilationError
                        : ExecutionStatus.RuntimeError;

        var details = status switch
        {
            ExecutionStatus.TimedOut => $"Execution exceeded the {request.TimeoutMs} ms limit during {stage}.",
            ExecutionStatus.OutputLimitExceeded => "Output exceeded the configured byte limit.",
            ExecutionStatus.CompilationError => $"Compilation or parsing failed in {Mode} mode.",
            ExecutionStatus.RuntimeError => $"Program exited with code {run.ExitCode} during {stage}.",
            _ => string.Empty,
        };

        return new ExecuteResult
        {
            Language = runtime.Name,
            Status = status,
            ExitCode = run.ExitCode,
            Stdout = stdout,
            Stderr = stderr,
            DurationMs = run.DurationMs,
            Details = details,
            Runtime = Mode,
        };
    }

    private static bool LooksLikeSyntaxError(string stderr) =>
        stderr.Contains("SyntaxError", StringComparison.OrdinalIgnoreCase) ||
        stderr.Contains("error TS", StringComparison.OrdinalIgnoreCase) ||
        stderr.Contains("unexpected token", StringComparison.OrdinalIgnoreCase);

    protected ExecuteResult Failure(
        ExecuteRequest request,
        LanguageRuntime runtime,
        ExecutionStatus status,
        string details) => new()
        {
            Language = runtime.Name,
            Status = status,
            ExitCode = -1,
            Details = details,
            Runtime = Mode,
        };

    protected string CreateWorkspace()
    {
        Directory.CreateDirectory(Options.WorkRoot);
        var path = Path.Combine(Options.WorkRoot, $"run-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    protected static void Cleanup(string workspace)
    {
        try
        {
            if (Directory.Exists(workspace)) Directory.Delete(workspace, recursive: true);
        }
        catch
        {
            // Leftovers are removed by the periodic cleanup job.
        }
    }
}
