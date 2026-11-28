namespace TeachMeWrong.Executor;

public sealed class ExecutionDispatcher(
    ExecutorOptions options,
    RuntimeRegistry registry,
    DockerRunner dockerRunner,
    LocalProcessRunner localRunner)
{
    public async Task<ExecuteResult> ExecuteAsync(
        ExecuteRequest request,
        CancellationToken cancellationToken)
    {
        var runtime = registry.Get(request.Language);
        if (runtime is null)
        {
            return new ExecuteResult
            {
                Language = request.Language,
                Status = ExecutionStatus.UnsupportedLanguage,
                Details = $"Unsupported language: {request.Language}.",
                Runtime = "none",
            };
        }

        var runner = SelectRunner(runtime, out var reason);
        if (runner is null)
        {
            return new ExecuteResult
            {
                Language = runtime.Name,
                Status = ExecutionStatus.InfrastructureError,
                Details = reason ?? "No code runner is available.",
                Runtime = "none",
            };
        }

        return await runner.ExecuteAsync(request, runtime, cancellationToken);
    }

    private ICodeRunner? SelectRunner(LanguageRuntime runtime, out string? reason)
    {
        switch (options.Mode)
        {
            case ExecutionMode.Docker:
                if (dockerRunner.CanExecute(runtime))
                {
                    reason = null;
                    return dockerRunner;
                }

                reason = "Docker mode is required but the daemon or the language image is unavailable.";
                return null;

            case ExecutionMode.LocalProcess:
                if (localRunner.CanExecute(runtime))
                {
                    reason = null;
                    return localRunner;
                }

                reason = "Local process mode is disabled or the runtime is not installed.";
                return null;

            default:
                if (dockerRunner.CanExecute(runtime))
                {
                    reason = null;
                    return dockerRunner;
                }

                if (localRunner.CanExecute(runtime))
                {
                    reason = null;
                    return localRunner;
                }

                reason = runtime.UnavailableReason ?? "No isolated runner is available.";
                return null;
        }
    }
}
