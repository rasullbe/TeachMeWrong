using System.Diagnostics;
using System.Text;

namespace TeachMeWrong.Executor;

public sealed record ProcessRunResult(
    int ExitCode,
    string Stdout,
    string Stderr,
    bool TimedOut,
    long DurationMs,
    bool OutputLimitExceeded);

public static class ProcessExecution
{
    public static async Task<ProcessRunResult> RunAsync(
        string executable,
        string arguments,
        string workingDirectory,
        int timeoutMs,
        int maxStdoutBytes,
        int maxStderrBytes,
        string? stdin = null,
        IReadOnlyDictionary<string, string>? environment = null,
        Func<Process, IDisposable>? onStarted = null,
        CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = executable,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };

        if (environment is not null)
        {
            foreach (var pair in environment)
            {
                startInfo.Environment[pair.Key] = pair.Value;
            }
        }

        using var process = new Process { StartInfo = startInfo };
        IDisposable? processGuard = null;
        var stopwatch = Stopwatch.StartNew();
        try
        {
            process.Start();
            processGuard = onStarted?.Invoke(process);
        }
        catch
        {
            processGuard?.Dispose();
            throw;
        }

        try
        {
            var stdout = new OutputBuffer(maxStdoutBytes);
            var stderr = new OutputBuffer(maxStderrBytes);

            var stdoutTask = stdout.PumpAsync(process.StandardOutput.BaseStream, cancellationToken);
            var stderrTask = stderr.PumpAsync(process.StandardError.BaseStream, cancellationToken);

            if (stdin is not null)
            {
                await process.StandardInput.WriteAsync(stdin.AsMemory(), cancellationToken);
            }
            process.StandardInput.Close();

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(timeoutMs);

            var timedOut = false;
            try
            {
                await process.WaitForExitAsync(timeoutCts.Token);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                Kill(process);
                await process.WaitForExitAsync(CancellationToken.None);
                throw;
            }
            catch (OperationCanceledException)
            {
                timedOut = true;
                Kill(process);
                await process.WaitForExitAsync(CancellationToken.None);
            }

            await Task.WhenAll(stdoutTask, stderrTask);
            stopwatch.Stop();

            return new ProcessRunResult(
                process.ExitCode,
                stdout.GetText(),
                stderr.GetText(),
                timedOut,
                stopwatch.ElapsedMilliseconds,
                stdout.LimitExceeded || stderr.LimitExceeded);
        }
        finally
        {
            processGuard?.Dispose();
        }
    }

    private static void Kill(Process process)
    {
        try
        {
            process.Kill(entireProcessTree: true);
        }
        catch
        {
            // Process may have exited between the timeout and the kill call.
        }
    }

    private sealed class OutputBuffer(int limit)
    {
        private readonly MemoryStream _stream = new();
        private readonly object _sync = new();
        private bool _limitExceeded;

        public bool LimitExceeded => _limitExceeded;

        public async Task PumpAsync(Stream source, CancellationToken cancellationToken)
        {
            var buffer = new byte[4096];
            while (true)
            {
                var read = await source.ReadAsync(buffer, cancellationToken);
                if (read == 0) break;

                lock (_sync)
                {
                    var remaining = limit - (int)_stream.Length;
                    if (remaining <= 0)
                    {
                        _limitExceeded = true;
                        continue;
                    }

                    var write = Math.Min(read, remaining);
                    _stream.Write(buffer, 0, write);
                    if (write < read) _limitExceeded = true;
                }
            }
        }

        public string GetText()
        {
            lock (_sync)
            {
                return Encoding.UTF8.GetString(_stream.ToArray());
            }
        }
    }
}
