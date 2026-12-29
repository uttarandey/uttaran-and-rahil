param(
    [string]$Toolchain='D:\RivalToolchain',
    [string]$Sdk,
    [string]$Java,
    [switch]$Trial,
    [switch]$Setup
)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
Push-Location $root
try {
    $env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
    $env:DOTNET_NOLOGO='1'
    if (Test-Path "$Toolchain\dotnet\dotnet.exe") {
        $env:DOTNET_ROOT="$Toolchain\dotnet"
        $env:PATH="$env:DOTNET_ROOT;$env:PATH"
        $env:DOTNET_CLI_HOME="$Toolchain\cli"
        $env:NUGET_PACKAGES="$Toolchain\packages"
    }
    if (!$Sdk) {
        foreach ($path in @($env:ANDROID_HOME,$env:ANDROID_SDK_ROOT,"$env:LOCALAPPDATA\Android\Sdk")) {
            if ($path -and (Test-Path "$path\platforms\android-36\android.jar")) {
                $Sdk=(Resolve-Path $path).Path
                break
            }
        }
    }
    if (!$Java) {
        foreach ($path in @($env:JAVA_HOME,'C:\Program Files\Android\Android Studio\jbr','C:\Program Files\Microsoft\jdk-17.0.18.8-hotspot')) {
            if ($path -and (Test-Path "$path\bin\javac.exe")) { $Java=$path; break }
        }
    }
    if (!$Sdk -or !$Java) { throw 'Set -Sdk to an Android SDK with platform 36 and -Java to a JDK installation.' }
    $env:ANDROID_HOME=$Sdk
    $env:ANDROID_SDK_ROOT=$Sdk
    $env:JAVA_HOME=$Java
    $env:PATH="$Java\bin;$Sdk\platform-tools;$env:PATH"
    if ($Setup) {
        dotnet workload install android --skip-manifest-update --source https://api.nuget.org/v3/index.json
        if ($LASTEXITCODE) { throw 'Android workload installation failed' }
    }
    New-Item -Type Directory -Force -Path Builds,Logs | Out-Null
    dotnet run --project Tools\Standalone\Rival.Tests.csproj -c Release
    if ($LASTEXITCODE) { throw 'Shared simulation checks failed.' }
    $appId='com.rivalgame.nexus.dev'
    $outFile='Builds\RIVAL-dev.apk'
    $identity=@()
    if ($Trial) {
        $appId='com.rivalgame.nexus.trial'
        $outFile='Builds\RIVAL-Trial.apk'
        $identity=@("-p:ApplicationId=$appId",'-p:ApplicationTitle=RIVAL-Trial')
    }
    # Keep generated manifests and signing inputs separate when switching identities.
    $identity+=@("-p:IntermediateOutputPath=obj/Release/$appId/","-p:OutputPath=bin/Release/$appId/")
    dotnet build Android\Rival.Android.csproj -c Release -t:SignAndroidPackage "-p:AndroidSdkDirectory=$Sdk" "-p:JavaSdkDirectory=$Java" @identity -v:minimal
    if ($LASTEXITCODE) { throw 'Android compilation or signing failed.' }
    $apk=Get-ChildItem "Android\bin\Release\$appId" -Recurse -Filter "$appId-Signed.apk" |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (!$apk) { throw 'The signed application package was not found.' }
    $verify=Get-ChildItem "$Sdk\build-tools" -Recurse -Filter 'apksigner.bat' | Sort-Object FullName -Descending | Select-Object -First 1
    & $verify.FullName verify $apk.FullName
    if ($LASTEXITCODE) { throw 'Signature verification failed.' }
    $badging=& "$Sdk\build-tools\35.0.0\aapt.exe" dump badging $apk.FullName
    if ($LASTEXITCODE -or !($badging -like "package: name='$appId' *")) { throw 'Unexpected application identity.' }
    Copy-Item -LiteralPath $apk.FullName -Destination $outFile -Force
    Get-FileHash $outFile | Format-List Path,Hash
} finally { Pop-Location }
