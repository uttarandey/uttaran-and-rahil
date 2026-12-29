param([switch]$Smoke, [string]$Toolchain='D:\RivalToolchain')
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    New-Item -ItemType Directory -Path Builds -Force | Out-Null
    $env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
    $env:DOTNET_NOLOGO='1'
    if (Test-Path "$Toolchain\dotnet\dotnet.exe") {
        $env:DOTNET_ROOT="$Toolchain\dotnet"
        $env:PATH="$env:DOTNET_ROOT;$env:PATH"
        $env:DOTNET_CLI_HOME="$Toolchain\cli"
        $env:NUGET_PACKAGES="$Toolchain\packages"
    }
    dotnet build Tools\Windows\Rival.Windows.csproj -c Release -v:minimal
    if ($LASTEXITCODE) { throw 'Preview compilation failed' }
    Copy-Item -LiteralPath Tools\Windows\bin\Release\net48\RIVAL.exe -Destination Builds\RIVAL.exe -Force
    Copy-Item -LiteralPath Builds\RIVAL.exe -Destination Builds\RIVAL-Trial.exe -Force
    if ($Smoke) {
        $job=Start-Process -FilePath "$PWD\Builds\RIVAL.exe" -ArgumentList '--smoke' -WindowStyle Hidden -PassThru -Wait
        Get-Content Builds\Smoke.txt
        if ($job.ExitCode) { throw 'Preview smoke test failed' }
    }
} finally { Pop-Location }
