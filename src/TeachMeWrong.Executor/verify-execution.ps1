param(
    [string]$ExecutorUrl = 'http://localhost:5169',
    [string]$BackendUrl = 'http://localhost:5015',
    [switch]$SkipBackend
)

$ErrorActionPreference = 'Stop'

$script:root = Split-Path -Parent $MyInvocation.MyCommand.Path
$script:executorSecrets = Join-Path $script:root 'appsettings.Secrets.json'
$script:backendSecrets = Join-Path (Join-Path (Join-Path (Join-Path $script:root '..') '..') 'src') 'TeachMeWrong.Api\appsettings.Secrets.json'
$script:results = [System.Collections.Generic.List[object]]::new()

function Assert-True {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) { throw $Message }
}

function Add-CheckResult {
    param([string]$Name, [bool]$Passed, [string]$Details)
    $resultText = if ($Passed) { 'PASS' } else { 'FAIL' }
    $script:results.Add([pscustomobject]@{ Check = $Name; Result = $resultText; Details = $Details })
}

function Invoke-Check {
    param([string]$Name, [scriptblock]$Body)
    try {
        $details = & $Body
        if ([string]::IsNullOrWhiteSpace([string]$details)) { $details = 'ok' }
        Add-CheckResult $Name $true $details
    }
    catch {
        Add-CheckResult $Name $false $_.Exception.Message
    }
}

function Invoke-Executor {
    param([string]$Path, [hashtable]$Headers = @{})
    $allHeaders = @{ 'X-Executor-Key' = $script:executorSecret } + $Headers
    return Invoke-RestMethod -Uri ($script:executorUrl + $Path) -Headers $allHeaders -TimeoutSec 90
}

function ExecuteDirect {
    param([string]$Language, [string]$Code, [string]$Stdin = '', [int]$TimeoutMs = 10000)
    $body = @{ Language = $Language; Code = $Code; Stdin = $Stdin; TimeoutMs = $TimeoutMs } | ConvertTo-Json
    return Invoke-RestMethod `
        -Uri ($script:executorUrl + '/execute') `
        -Method Post `
        -Headers @{ 'X-Executor-Key' = $script:executorSecret; 'Content-Type' = 'application/json' } `
        -Body $body `
        -TimeoutSec 90
}

if (-not (Test-Path $script:executorSecrets)) { throw 'Executor secrets file is missing.' }
$script:executorSecret = (Get-Content $script:executorSecrets -Raw | ConvertFrom-Json).CodeExecutor.SharedSecret
if ([string]::IsNullOrWhiteSpace($script:executorSecret)) { throw 'Executor shared secret is missing.' }
$script:executorUrl = $ExecutorUrl.TrimEnd('/')
$script:backendUrl = $BackendUrl.TrimEnd('/')

Invoke-Check 'executor health' {
    $health = Invoke-Executor '/health'
    Assert-True ($health.status -eq 'ok') "Unexpected health status: $($health.status)"
    "mode=$($health.mode)"
}

Invoke-Check 'executor language registry' {
    $languages = Invoke-Executor '/languages'
    $names = @($languages | ForEach-Object { $_.Name.ToLowerInvariant() })
    foreach ($expected in @('csharp', 'python', 'javascript', 'typescript', 'java', 'go')) {
        Assert-True ($names -contains $expected) "Missing language: $expected"
    }
    "languages=$($names -join ',')"
}

$goSuccessCode = @'
package main
import ("fmt"; "os")
func main() { var name string; fmt.Scanln(&name); fmt.Println("hello", name); fmt.Fprintln(os.Stderr, "warn") }
'@
$goCompileCode = @'
package main
func main() { broken( }
'@
$goRuntimeErrorCode = @'
package main
func main() { panic("boom") }
'@

$successCases = @(
    @{ Language = 'csharp'; Code = 'Console.WriteLine("hello " + Console.ReadLine()); Console.Error.WriteLine("warn");' },
    @{ Language = 'python'; Code = 'name = input()' + "`n" + 'print("hello", name)' + "`n" + 'import sys' + "`n" + 'print("warn", file=sys.stderr)' },
    @{ Language = 'javascript'; Code = "const name = require('fs').readFileSync(0, 'utf8').trim(); console.log('hello', name); console.error('warn');" },
    @{ Language = 'typescript'; Code = "const name: string = require('fs').readFileSync(0, 'utf8').trim(); console.log('hello', name); console.error('warn');" },
    @{ Language = 'java'; Code = 'import java.util.Scanner; public class Main { public static void main(String[] args) { String name = new Scanner(System.in).nextLine(); System.out.println("hello " + name); System.err.println("warn"); } }' },
    @{ Language = 'go'; Code = $goSuccessCode }
)

foreach ($case in $successCases) {
    Invoke-Check "$($case.Language) success/stdin/stdout/stderr" {
        $result = ExecuteDirect $case.Language $case.Code 'world' 20000
        Assert-True ($result.Status -eq 'Succeeded') "Status=$($result.Status); details=$($result.Details); stderr=$($result.Stderr)"
        Assert-True ($result.Stdout.Trim() -eq 'hello world') "Unexpected stdout: $($result.Stdout)"
        Assert-True ($result.Stderr -match 'warn') "Unexpected stderr: $($result.Stderr)"
        "runner=$($result.Runtime); durationMs=$($result.DurationMs)"
    }
}

$compileCases = @(
    @{ Language = 'csharp'; Code = 'class Broken { void M( { } }' },
    @{ Language = 'python'; Code = "print('unterminated'" },
    @{ Language = 'javascript'; Code = 'const value = ;' },
    @{ Language = 'typescript'; Code = 'const value: number = ;' },
    @{ Language = 'java'; Code = 'public class Main { public static void main(String[] args) { broken(); } }' },
    @{ Language = 'go'; Code = $goCompileCode }
)

foreach ($case in $compileCases) {
    Invoke-Check "$($case.Language) compilation error" {
        $result = ExecuteDirect $case.Language $case.Code '' 20000
        Assert-True ($result.Status -eq 'CompilationError') "Status=$($result.Status); details=$($result.Details)"
        "exitCode=$($result.ExitCode)"
    }
}

$runtimeCases = @(
    @{ Language = 'csharp'; Code = 'throw new InvalidOperationException("boom");' },
    @{ Language = 'python'; Code = "raise RuntimeError('boom')" },
    @{ Language = 'javascript'; Code = "throw new Error('boom');" },
    @{ Language = 'typescript'; Code = "throw new Error('boom');" },
    @{ Language = 'java'; Code = 'public class Main { public static void main(String[] args) { throw new RuntimeException("boom"); } }' },
    @{ Language = 'go'; Code = $goRuntimeErrorCode }
)

foreach ($case in $runtimeCases) {
    Invoke-Check "$($case.Language) runtime error" {
        $result = ExecuteDirect $case.Language $case.Code '' 20000
        Assert-True ($result.Status -eq 'RuntimeError') "Status=$($result.Status); details=$($result.Details)"
        "exitCode=$($result.ExitCode)"
    }
}

Invoke-Check 'infinite loop timeout' {
    $result = ExecuteDirect 'python' 'while True: pass' '' 1500
    Assert-True ($result.Status -eq 'TimedOut') "Status=$($result.Status)"
    "durationMs=$($result.DurationMs)"
}

Invoke-Check 'output limit' {
    $result = ExecuteDirect 'python' "print('x' * 100000)" '' 10000
    Assert-True ($result.Status -eq 'OutputLimitExceeded') "Status=$($result.Status)"
    "stdoutBytes=$([System.Text.Encoding]::UTF8.GetByteCount($result.Stdout))"
}

Invoke-Check 'workspace cleanup' {
    $config = Get-Content $script:executorSecrets -Raw | ConvertFrom-Json
    $workRoot = $config.CodeExecutor.WorkRoot
    $leftovers = @(Get-ChildItem -Path $workRoot -Directory -Filter 'run-*' -ErrorAction SilentlyContinue)
    Assert-True ($leftovers.Count -eq 0) "Leftover workspaces: $($leftovers.Name -join ',')"
    "workRoot=$workRoot"
}

if (-not $SkipBackend) {
    Invoke-Check 'backend proxy and persistence' {
        if (-not (Test-Path $script:backendSecrets)) { throw 'Backend secrets file is missing.' }
        $backendSecrets = Get-Content $script:backendSecrets -Raw | ConvertFrom-Json
        $login = @{ Email = $backendSecrets.SeedAdmin.Email; Password = $backendSecrets.SeedAdmin.Password } | ConvertTo-Json
        $auth = Invoke-RestMethod -Uri ($script:backendUrl + '/api/Auth/login') -Method Post `
            -Headers @{ 'Content-Type' = 'application/json' } -Body $login -TimeoutSec 30
        $headers = @{ 'Authorization' = 'Bearer ' + $auth.Data.Token }

        $languages = Invoke-RestMethod -Uri ($script:backendUrl + '/api/CodeExecution/languages') -Headers $headers -TimeoutSec 30
        Assert-True (@($languages.Data).Count -ge 6) 'Backend language list is incomplete.'

        $body = @{ Language = 'python'; Code = 'print("api ok")'; Stdin = ''; TimeoutMs = 10000 } | ConvertTo-Json
        $run = Invoke-RestMethod -Uri ($script:backendUrl + '/api/CodeExecution/execute') -Method Post `
            -Headers ($headers + @{ 'Content-Type' = 'application/json' }) -Body $body -TimeoutSec 60
        Assert-True ($run.Data.Status -eq 'Succeeded') "Backend status=$($run.Data.Status)"
        Assert-True ($run.Data.Stdout.Trim() -eq 'api ok') "Backend stdout=$($run.Data.Stdout)"

        $stored = Invoke-RestMethod -Uri ($script:backendUrl + "/api/CodeExecution/runs/$($run.Data.CodeExecutionRunId)") `
            -Headers $headers -TimeoutSec 30
        Assert-True ($stored.Data.CodeExecutionRunId -eq $run.Data.CodeExecutionRunId) 'Run id mismatch.'
        Assert-True ($stored.Data.Status -eq 'Succeeded') 'Persisted run status mismatch.'
        "runId=$($run.Data.CodeExecutionRunId); runner=$($run.Data.Runner)"
    }
}

$script:results | Format-Table -AutoSize
$failed = @($script:results | Where-Object { $_.Result -eq 'FAIL' })
if ($failed.Count -gt 0) {
    throw "$($failed.Count) execution check(s) failed."
}
'All execution checks passed.'
