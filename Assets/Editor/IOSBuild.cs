using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GangBeasts.CI
{
    /// <summary>
    /// Builds the iOS Xcode project after URP package resources have been
    /// imported synchronously. AssetRipper-recovered projects can trigger
    /// URP's global-settings postprocessor before package assets are ready.
    /// </summary>
    public static class IOSBuild
    {
        public static void Build()
        {
            try
            {
                // Unity has already completed the initial project import before GameCI
                // invokes this method. Do not force a second refresh or reimport URP
                // package assets here: failed package resource loads can invalidate
                // AssetDatabase artifact versions and create repeated import attempts.
                EditorUserSettings.desiredImportWorkerCount = 1;
                EditorUserSettings.standbyImportWorkerCount = 1;

                Debug.Log("[GangBeasts CI] Using the completed GameCI project import; starting iOS build.");
                
                var scenes = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .ToArray();

                if (scenes.Length == 0)
                    throw new InvalidOperationException("No enabled scenes are configured in EditorBuildSettings.asset.");

                PlayerSettings.productName = "Gang Beasts";

                // The recovered Android project has empty per-platform PlayerSettings
                // maps (scriptingBackend/platformArchitecture). Explicitly configure
                // iOS before BuildPlayer so IL2CPP receives a valid target backend
                // and architecture instead of emitting an empty entry-assembly option.
#pragma warning disable 0618
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
                PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1);
                PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.iOS, ApiCompatibilityLevel.NET_Standard);
                PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.iOS, ManagedStrippingLevel.Minimal);

                // This recovered Android PlayerSettings file enabled Dedicated Server
                // optimizations. That mode is not appropriate for the iOS client.
                PlayerSettings.dedicatedServerOptimizations = false;

                // Do not inject internal IL2CPP command-line switches here. Unity's
                // SetAdditionalIl2CppArgs API is intended for C++ compiler arguments;
                // overriding --entry-assembly-name bypasses Unity's assembly selection.
                PlayerSettings.SetAdditionalIl2CppArgs(string.Empty);
                Debug.Log("[GangBeasts CI] Dedicated Server optimizations: " +
                          PlayerSettings.dedicatedServerOptimizations);
                Debug.Log("[GangBeasts CI] Additional IL2CPP arguments cleared: " +
                          string.IsNullOrEmpty(PlayerSettings.GetAdditionalIl2CppArgs()));
#pragma warning restore 0618
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.coatsink.gangbeasts");
                Debug.Log("[GangBeasts CI] iOS bundle identifier: " + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.iOS));
                Debug.Log("[GangBeasts CI] iOS scripting backend: " +
                          PlayerSettings.GetScriptingBackend(BuildTargetGroup.iOS) +
                          "; architecture: " + PlayerSettings.GetArchitecture(BuildTargetGroup.iOS) +
                          "; API: " + PlayerSettings.GetApiCompatibilityLevel(BuildTargetGroup.iOS));

                var outputPath = Path.GetFullPath(Path.Combine("build", "iOS"));
                Directory.CreateDirectory(outputPath);

                Debug.Log("[GangBeasts CI] Building " + scenes.Length + " enabled scenes to " + outputPath);

                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = outputPath,
                    target = BuildTarget.iOS,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                if (report == null || report.summary.result != BuildResult.Succeeded)
                {
                    var result = report == null ? "no BuildReport returned" : report.summary.result.ToString();
                    throw new InvalidOperationException("Unity iOS Xcode export failed: " + result);
                }

                Debug.Log("[GangBeasts CI] iOS Xcode project exported successfully. Size: " +
                          report.summary.totalSize + " bytes; duration: " + report.summary.totalTime);

                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }
    }
}
