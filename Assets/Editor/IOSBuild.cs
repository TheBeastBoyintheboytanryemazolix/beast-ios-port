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
        private static readonly string[] RequiredUrpResources =
        {
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Lit.mat",
            "Packages/com.unity.render-pipelines.universal/Textures/BlueNoise64/L/LDR_LLL1_0.png",
            "Packages/com.unity.render-pipelines.universal/Textures/BayerMatrix.png",
            "Packages/com.unity.render-pipelines.universal/Shaders/Debug/ProbeVolumeSamplingDebugPositionNormal.compute",
            "Packages/com.unity.render-pipelines.core/Runtime/Vrs/Shaders/VrsTexture.compute"
        };

        public static void Build()
        {
            try
            {
                Debug.Log("[GangBeasts CI] Starting synchronous Asset Database repair before iOS build.");

                EditorUserSettings.desiredImportWorkerCount = 1;
                EditorUserSettings.standbyImportWorkerCount = 1;

                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

                foreach (var path in RequiredUrpResources)
                {
                    if (!File.Exists(path))
                        throw new FileNotFoundException("Required URP package resource is missing.", path);

                    AssetDatabase.ImportAsset(
                        path,
                        ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);

                    if (AssetDatabase.LoadMainAssetAtPath(path) == null)
                        throw new InvalidOperationException(
                            "Unity still cannot load a required URP package resource after synchronous import: " + path);

                    Debug.Log("[GangBeasts CI] Verified URP resource: " + path);
                }

                var scenes = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .ToArray();

                if (scenes.Length == 0)
                    throw new InvalidOperationException("No enabled scenes are configured in EditorBuildSettings.asset.");

                PlayerSettings.productName = "Gang Beasts";
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
                PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.iOS, ManagedStrippingLevel.Minimal);
                PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.iOS, Il2CppCodeGeneration.OptimizeSize);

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
