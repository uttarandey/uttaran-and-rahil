using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Rival.Editor
{
    public static class BuildRival
    {
        public static void Android()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android))
                throw new InvalidOperationException("Install Unity Android Build Support.");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.rivalgame.nexus.dev");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait=false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
            PlayerSettings.allowedAutorotateToLandscapeLeft=true;
            PlayerSettings.allowedAutorotateToLandscapeRight=true;
            EditorUserBuildSettings.buildAppBundle=false;
            Directory.CreateDirectory("Builds");
            var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{"Assets/_RIVAL/Scenes/Nexus.unity"},
                locationPathName="Builds/RIVAL-dev.apk",target=BuildTarget.Android,options=BuildOptions.Development
            }).summary;
            if (result.result!=BuildResult.Succeeded) throw new InvalidOperationException("RIVAL Android build failed: "+result.result);
            Debug.Log("Built "+result.outputPath);
        }
    }
}
