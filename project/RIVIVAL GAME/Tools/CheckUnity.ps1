$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    New-Item -ItemType Directory -Force -Path Builds | Out-Null
    $data='C:\Program Files\Unity 6000.3.11f1\Editor\Data'
    $mono="$data\MonoBleedingEdge"
    $refs=@("/r:$data\NetStandard\compat\2.1.0\shims\netfx\mscorlib.dll","/r:$data\NetStandard\ref\2.1.0\netstandard.dll","/r:$data\Managed\UnityEditor.dll")
    $refs+=Get-ChildItem "$data\Managed\UnityEngine" -Filter '*.dll' | ForEach-Object { "/r:$($_.FullName)" }
    $refs+="/r:$data\Resources\PackageManager\BuiltInPackages\com.unity.ext.nunit\net40\unity-custom\nunit.framework.dll"
    & "$mono\bin\mono.exe" "$mono\lib\mono\4.5\csc.exe" /nologo /nostdlib /noconfig /codepage:65001 /define:UNITY_EDITOR /target:library /out:Builds\UnityReferenceCheck.dll @refs /recurse:Assets\_RIVAL\*.cs
    if ($LASTEXITCODE) { throw 'Unity reference check failed' }
    'Unity runtime, editor and test sources compiled against local assemblies.'
} finally { Pop-Location }

