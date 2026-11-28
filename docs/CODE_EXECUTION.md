# Code execution

TEACH ME WRONG executes learner code in a separate service. The API never compiles or runs student code in its own process.

## Architecture

- `TeachMeWrong.Executor` is an ASP.NET Core service. It exposes `/health`, `/languages`, and `/execute`.
- Every endpoint requires `X-Executor-Key`. The key is a shared secret stored in ignored `appsettings.Secrets.json` files or environment variables.
- `TeachMeWrong.Api` proxies authenticated requests to the executor and persists every request as a `CodeExecutionRun` row.
- The API exposes:
  - `GET /api/CodeExecution/languages`
  - `POST /api/CodeExecution/execute`
  - `GET /api/CodeExecution/runs/{runId}` for runs owned by the current user

## Modes

| Mode | Behavior |
|---|---|
| `Docker` | Production mode. Requires a reachable Docker daemon. Uses `--network none`, CPU/memory/PID limits, read-only filesystem, dropped capabilities, `no-new-privileges`, non-root user, tmpfs, output caps, timeouts, and workspace cleanup. |
| `LocalProcess` | Explicit opt-in development fallback. Uses a per-run temporary workspace, Windows job object limits for memory and child processes, output caps, timeouts, kill-tree, and cleanup. It does **not** isolate the network. |
| `Auto` | Docker first, local fallback only when `AllowLocalProcessExecution=true`. |

Set the mode with `CodeExecutor:Mode` in `TeachMeWrong.Executor/appsettings.Secrets.json`. Production deployments should use `Docker` and leave local process execution disabled.

## Limits

- Code: 200,000 characters. Stdin: 16,384 characters. Timeout: 1,000 to 30,000 ms.
- stdout and stderr: 65,536 bytes each by default.
- Container: 0.5 CPU, 256 MB memory, 64 processes by default.
- Each run uses a unique workspace under `CodeExecutor:WorkRoot`, deleted in a `finally` block. A hosted cleanup service removes stale `run-*` directories left by crashes after 30 minutes.

## Statuses

`Succeeded`, `CompilationError`, `RuntimeError`, `TimedOut`, `OutputLimitExceeded`, `InfrastructureError`, `UnsupportedLanguage`.

Syntax errors in interpreted languages are reported as `CompilationError`; exceptions and non-zero exits are `RuntimeError`. `InfrastructureError` maps to HTTP 503 from the executor.

## Verification

With both services running:

```powershell
$env:PATH = 'C:\Users\rasul\AppData\Local\Programs\Python\Python313;C:\Program Files\Eclipse Adoptium\jdk-25.0.5.10002-hotspot\bin;C:\Program Files\Go\bin;' + $env:PATH
dotnet test D:\Coding\TeachMeWrong\tests\TeachMeWrong.Executor.Tests\TeachMeWrong.Executor.Tests.csproj
powershell -File D:\Coding\TeachMeWrong\src\TeachMeWrong.Executor\verify-execution.ps1
```

The script checks success, stdin/stdout/stderr, compile errors, runtime errors, infinite-loop timeout, output limit, workspace cleanup, backend proxy, and persisted runs. It reads secrets from ignored local files and never prints them.

## External dependencies

Docker images must be available for the daemon mode: `mcr.microsoft.com/dotnet/sdk:10.0`, `python:3.13-slim`, `node:22-alpine`, `eclipse-temurin:25-jdk`, `golang:1.25-alpine`. Local mode needs matching installed runtimes on the executor host. Missing runtimes are reported in `/languages` with `Available=false` and a reason; the UI disables Run for those languages.
