using TeachMeWrong.Executor;

namespace TeachMeWrong.Executor.Tests;

public sealed class LocalProcessRunnerTests : IDisposable
{
    private readonly string _workRoot = Path.Combine(
        Path.GetTempPath(),
        $"tmw-executor-tests-{Guid.NewGuid():N}");

    [Theory]
    [InlineData("csharp", "var name = Console.ReadLine(); Console.WriteLine($\"hello {name}\"); Console.Error.WriteLine(\"warn\");")]
    [InlineData("python", "name = input()\nprint(f'hello {name}')\nimport sys\nprint('warn', file=sys.stderr)")]
    [InlineData("javascript", "const name = require('fs').readFileSync(0, 'utf8').trim(); console.log(`hello ${name}`); console.error('warn');")]
    [InlineData("typescript", "const name: string = require('fs').readFileSync(0, 'utf8').trim(); console.log(`hello ${name}`); console.error('warn');")]
    [InlineData("java", "import java.util.Scanner; public class Main { public static void main(String[] args) { String name = new Scanner(System.in).nextLine(); System.out.println(\"hello \" + name); System.err.println(\"warn\"); } }")]
    [InlineData("go", "package main\nimport (\"fmt\")\nfunc main() { var name string; fmt.Scanln(&name); fmt.Println(\"hello\", name); fmt.Fprintln(nil, \"\") }")]
    public async Task ExecutesSuccessfullyWithStdinStdoutAndStderr(string language, string code)
    {
        if (language == "go")
        {
            code = "package main\nimport (\"fmt\"; \"os\")\nfunc main() { var name string; fmt.Scanln(&name); fmt.Println(\"hello\", name); fmt.Fprintln(os.Stderr, \"warn\") }";
        }

        var (runner, runtime) = CreateRunner(language);
        Assert.True(runtime.LocalAvailable, $"Local runtime is not installed: {language}");

        var result = await runner.ExecuteAsync(
            new ExecuteRequest { Language = language, Code = code, Stdin = "world\n", TimeoutMs = 20_000 },
            runtime,
            CancellationToken.None);

        Assert.Equal(ExecutionStatus.Succeeded, result.Status);
        Assert.Equal(0, result.ExitCode);
        Assert.Equal("hello world" + Environment.NewLine, result.Stdout.Replace("\r\n", "\n").Replace("\n", Environment.NewLine));
        Assert.Contains("warn", result.Stderr);
        Assert.Empty(Directory.GetDirectories(_workRoot, "run-*"));
    }

    [Theory]
    [InlineData("csharp", "class Broken { void M( { } }")]
    [InlineData("python", "print('unterminated'")]
    [InlineData("javascript", "const value = ;")]
    [InlineData("typescript", "const value: number = ;")]
    [InlineData("java", "public class Main { public static void main(String[] args) { broken(); } }")]
    [InlineData("go", "package main\nfunc main() { broken( }")]
    public async Task ReportsCompilationErrors(string language, string code)
    {
        var (runner, runtime) = CreateRunner(language);
        Assert.True(runtime.LocalAvailable, $"Local runtime is not installed: {language}");

        var result = await runner.ExecuteAsync(
            new ExecuteRequest { Language = language, Code = code, TimeoutMs = 20_000 },
            runtime,
            CancellationToken.None);

        Assert.Equal(ExecutionStatus.CompilationError, result.Status);
        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(Directory.GetDirectories(_workRoot, "run-*"));
    }

    [Theory]
    [InlineData("csharp", "throw new InvalidOperationException('boom');")]
    [InlineData("python", "raise RuntimeError('boom')")]
    [InlineData("javascript", "throw new Error('boom');")]
    [InlineData("typescript", "throw new Error('boom');")]
    [InlineData("java", "public class Main { public static void main(String[] args) { throw new RuntimeException(\"boom\"); } }")]
    [InlineData("go", "package main\nfunc main() { panic(\"boom\") }")]
    public async Task ReportsRuntimeErrors(string language, string code)
    {
        if (language == "csharp")
        {
            code = "throw new InvalidOperationException(\"boom\");";
        }

        var (runner, runtime) = CreateRunner(language);
        Assert.True(runtime.LocalAvailable, $"Local runtime is not installed: {language}");

        var result = await runner.ExecuteAsync(
            new ExecuteRequest { Language = language, Code = code, TimeoutMs = 20_000 },
            runtime,
            CancellationToken.None);

        Assert.Equal(ExecutionStatus.RuntimeError, result.Status);
        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(Directory.GetDirectories(_workRoot, "run-*"));
    }

    [Fact]
    public async Task StopsInfiniteLoopAndCleansWorkspace()
    {
        var (runner, runtime) = CreateRunner("python");
        Assert.True(runtime.LocalAvailable, "Local Python runtime is not installed.");

        var result = await runner.ExecuteAsync(
            new ExecuteRequest { Language = "python", Code = "while True: pass", TimeoutMs = 1_500 },
            runtime,
            CancellationToken.None);

        Assert.Equal(ExecutionStatus.TimedOut, result.Status);
        Assert.Empty(Directory.GetDirectories(_workRoot, "run-*"));
    }

    [Fact]
    public async Task CallerCancellationKillsProcessAndCleansWorkspace()
    {
        var (runner, runtime) = CreateRunner("python");
        Assert.True(runtime.LocalAvailable, "Local Python runtime is not installed.");
        using var cancellation = new CancellationTokenSource(200);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => runner.ExecuteAsync(
            new ExecuteRequest { Language = "python", Code = "while True: pass", TimeoutMs = 10_000 },
            runtime,
            cancellation.Token));

        Assert.Empty(Directory.GetDirectories(_workRoot, "run-*"));
    }

    [Fact]
    public async Task EnforcesOutputLimitAndCleansWorkspace()
    {
        var options = CreateOptions(_workRoot, maxStdoutBytes: 512);
        var registry = new RuntimeRegistry(options);
        var runtime = registry.Get("python")!;
        var runner = new LocalProcessRunner(options);
        Assert.True(runtime.LocalAvailable, "Local Python runtime is not installed.");

        var result = await runner.ExecuteAsync(
            new ExecuteRequest { Language = "python", Code = "print('x' * 100000)", TimeoutMs = 10_000 },
            runtime,
            CancellationToken.None);

        Assert.Equal(ExecutionStatus.OutputLimitExceeded, result.Status);
        Assert.Empty(Directory.GetDirectories(_workRoot, "run-*"));
    }

    [Fact]
    public void StaleWorkspaceCleanupKeepsActiveRuns()
    {
        var stale = Path.Combine(_workRoot, "run-stale");
        var active = Path.Combine(_workRoot, "run-active");
        Directory.CreateDirectory(stale);
        Directory.CreateDirectory(active);
        Directory.SetLastWriteTimeUtc(stale, DateTime.UtcNow.AddHours(-2));

        var removed = WorkspaceCleanupService.Cleanup(_workRoot, TimeSpan.FromMinutes(30));

        Assert.Equal(1, removed);
        Assert.False(Directory.Exists(stale));
        Assert.True(Directory.Exists(active));
    }

    [Fact]
    public void RejectsUnsupportedLanguages()
    {
        var options = CreateOptions(_workRoot);
        var registry = new RuntimeRegistry(options);
        Assert.Null(registry.Get("ruby"));
    }

    private (LocalProcessRunner Runner, LanguageRuntime Runtime) CreateRunner(string language)
    {
        var options = CreateOptions(_workRoot);
        var registry = new RuntimeRegistry(options);
        return (new LocalProcessRunner(options), registry.Get(language)!);
    }

    private static ExecutorOptions CreateOptions(string workRoot, int maxStdoutBytes = 65_536) => new()
    {
        Mode = ExecutionMode.LocalProcess,
        AllowLocalProcessExecution = true,
        WorkRoot = workRoot,
        MaxStdoutBytes = maxStdoutBytes,
        MaxStderrBytes = 65_536,
        MaxContainerMemoryMb = 256,
        MaxProcesses = 32,
    };

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_workRoot)) Directory.Delete(_workRoot, recursive: true);
        }
        catch
        {
            // Temp leftovers do not affect assertions.
        }
    }
}
