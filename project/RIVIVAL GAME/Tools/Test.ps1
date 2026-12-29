$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    New-Item -ItemType Directory -Path Builds -Force | Out-Null
    $fx = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
    $unity = "C:\Program Files\Unity 6000.3.11f1\Editor"
    $roslyn = "$unity\Data\MonoBleedingEdge\lib\mono\4.5\csc.exe"
    $mono = "$unity\Data\MonoBleedingEdge\bin\mono.exe"
    & $mono $roslyn /nologo /debug:portable /noconfig /nostdlib "/r:$fx\mscorlib.dll" "/r:$fx\System.dll" "/r:$fx\System.Core.dll" /out:Builds\RivalTests.exe Assets\_RIVAL\Scripts\Simulation\*.cs Assets\_RIVAL\Scripts\View\*.cs Assets\_RIVAL\Tests\EditMode\BattleTests.cs Tools\Standalone\SteeringTests.cs Tools\Standalone\LobbyTests.cs Tools\Standalone\RivalTests.cs Tools\Standalone\FirstDuelTests.cs Tools\Tests.cs
    if ($LASTEXITCODE) { throw "Test compilation failed" }
    & .\Builds\RivalTests.exe
    if ($LASTEXITCODE) { throw "Tests failed" }
} finally { Pop-Location }

