param(
    [switch]$SkipBuild,
    [switch]$OpenBrowser
)

$ErrorActionPreference = 'Stop'

$backendRoot = 'D:\Coding\TeachMeWrong'
$webRoot = 'D:\Coding\TeachMeWrong.Web'
$logRoot = 'C:\Users\rasul\AppData\Local\Temp\opencode\tmw-run-logs'
New-Item -ItemType Directory -Path $logRoot -Force | Out-Null

$env:PATH = 'C:\Users\rasul\AppData\Local\Programs\Python\Python313;C:\Program Files\Eclipse Adoptium\jdk-25.0.5.10002-hotspot\bin;C:\Program Files\Go\bin;' + $env:PATH

function Stop-PortListener {
    param([int]$Port)
    Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue |
        ForEach-Object { Stop-Process -Id $_.OwningProcess -Force -ErrorAction SilentlyContinue }
}

function Start-ServiceProcess {
    param(
        [string]$Name,
        [string]$FilePath,
        [string[]]$Arguments,
        [string]$WorkingDirectory,
        [int]$Port
    )

    $stdout = Join-Path $logRoot "$Name.out.log"
    $stderr = Join-Path $logRoot "$Name.err.log"
    $process = Start-Process `
        -FilePath $FilePath `
        -ArgumentList $Arguments `
        -WorkingDirectory $WorkingDirectory `
        -RedirectStandardOutput $stdout `
        -RedirectStandardError $stderr `
        -PassThru

    $deadline = (Get-Date).AddSeconds(90)
    while ((Get-Date) -lt $deadline) {
        if (Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue) {
            return [pscustomobject]@{ Name = $Name; Port = $Port; ProcessId = $process.Id; Log = $stdout }
        }
        Start-Sleep -Milliseconds 500
    }

    throw "$Name did not start on port $Port. See $stderr"
}

foreach ($port in @(5015, 5169, 5173)) { Stop-PortListener $port }

if (-not $SkipBuild) {
    Write-Host 'Building backend and executor...'
    dotnet build (Join-Path $backendRoot 'TeachMeWrong.slnx')
    if ($LASTEXITCODE -ne 0) { throw 'Backend build failed.' }

    Write-Host 'Checking frontend types...'
    & 'C:\Program Files\nodejs\npm.cmd' run typecheck --prefix $webRoot
    if ($LASTEXITCODE -ne 0) { throw 'Frontend typecheck failed.' }
}

$services = @(
    (Start-ServiceProcess -Name 'executor' -FilePath 'dotnet' `
        -Arguments @('run','--project','src/TeachMeWrong.Executor/TeachMeWrong.Executor.csproj','--no-build','--urls','http://localhost:5169') `
        -WorkingDirectory $backendRoot -Port 5169),
    (Start-ServiceProcess -Name 'api' -FilePath 'dotnet' `
        -Arguments @('run','--project','src/TeachMeWrong.Api/TeachMeWrong.Api.csproj','--no-build','--urls','http://localhost:5015') `
        -WorkingDirectory $backendRoot -Port 5015),
    (Start-ServiceProcess -Name 'web' -FilePath 'C:\Program Files\nodejs\npm.cmd' `
        -Arguments @('run','dev','--','--host','127.0.0.1','--port','5173') `
        -WorkingDirectory $webRoot -Port 5173)
)

$services | Format-Table -AutoSize
Write-Host 'Web:      http://localhost:5173'
Write-Host 'API:      http://localhost:5015/swagger'
Write-Host 'Executor: http://localhost:5169/health (requires X-Executor-Key)'
Write-Host "Logs:     $logRoot"

if ($OpenBrowser) { Start-Process 'http://localhost:5173' }
