using Microsoft.Extensions.Hosting;

namespace TeachMeWrong.Executor;

/// <summary>
/// Removes run workspaces left behind after a process crash. Active runs are never touched.
/// </summary>
public sealed class WorkspaceCleanupService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(30);

    private readonly ExecutorOptions _options;
    private readonly ILogger<WorkspaceCleanupService> _logger;

    public WorkspaceCleanupService(ExecutorOptions options, ILogger<WorkspaceCleanupService> logger)
    {
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Cleanup(_options.WorkRoot, MaxAge, _logger);
        using var timer = new PeriodicTimer(Interval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            Cleanup(_options.WorkRoot, MaxAge, _logger);
        }
    }

    public static int Cleanup(string workRoot, TimeSpan maxAge, ILogger? logger = null)
    {
        if (!Directory.Exists(workRoot)) return 0;

        var cutoff = DateTimeOffset.UtcNow - maxAge;
        var removed = 0;
        foreach (var directory in Directory.EnumerateDirectories(workRoot, "run-*"))
        {
            try
            {
                var info = new DirectoryInfo(directory);
                if (info.LastWriteTimeUtc > cutoff.UtcDateTime) continue;
                info.Delete(recursive: true);
                removed++;
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Unable to remove stale workspace {Workspace}", directory);
            }
        }

        return removed;
    }
}
