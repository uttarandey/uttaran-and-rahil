param([string]$Editor = 'C:\Program Files\Unity 6000.3.11f1\Editor\Unity.exe')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
if (!(Test-Path -LiteralPath $Editor)) { throw "Unity executable missing at $Editor" }
New-Item -ItemType Directory -Force -Path "$root\Logs","$root\Builds" | Out-Null
function Invoke-RivalUnityStep([string]$StepName,[string]$Options) {
    $log = "$root\Logs\$StepName.log"
    $arguments = "-batchmode -nographics -projectPath `"$root`" -buildTarget Android -logFile `"$log`" $Options"
    $process = Start-Process -FilePath $Editor -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
    if ($process.ExitCode -ne 0) {
        if (Test-Path -LiteralPath $log) { Get-Content -LiteralPath $log -Tail 10 }
        throw "$StepName failed with exit code $($process.ExitCode). See $log"
    }
}
$results = "$root\Logs\EditMode-$([guid]::NewGuid().ToString('N')).xml"
Invoke-RivalUnityStep 'EditMode' "-runTests -testPlatform EditMode -testResults `"$results`""
[xml]$report = Get-Content -LiteralPath $results -Raw
if ([int]$report.'test-run'.passed -lt 1 -or $report.'test-run'.result -ne 'Passed') { throw "Check test results at $results" }
$start = Get-Date
Invoke-RivalUnityStep 'Android' '-quit -executeMethod Rival.Editor.BuildRival.Android'
$apk = Get-Item -LiteralPath "$root\Builds\RIVAL-dev.apk"
if ($apk.LastWriteTime -lt $start -or !$apk.Length) { throw 'No fresh APK was generated' }
$apk | Select-Object FullName,Length,LastWriteTime
