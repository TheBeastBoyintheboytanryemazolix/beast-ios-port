using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AssetRipperPatches.Editor
{
    /// <summary>
    /// Reports recovered materials and URP resources that Unity cannot resolve.
    /// This is deliberately read-only: it does not reimport or mutate assets.
    /// </summary>
    public sealed class MaterialAssetAudit : IPreprocessBuildWithReport
    {
        private static readonly Regex ShaderGuidPattern = new Regex(
            @"m_Shader:\s*\{fileID:\s*[^,]+,\s*guid:\s*([0-9a-f]{32})",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex GuidPattern = new Regex(
            @"guid:\s*([0-9a-f]{32})",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly string[] UrpResourcePaths =
        {
            "Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Common/GeometryPool/GeometryPoolKernels.compute",
            "Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainDetailLit.shader",
            "Packages/com.unity.render-pipelines.universal/Shaders/Utils/FallbackError.shader",
            "Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/StopNaN.shader",
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Lit.mat",
            "Packages/com.unity.render-pipelines.universal/Textures/BlueNoise64/L/LDR_LLL1_0.png",
            "Packages/com.unity.render-pipelines.universal/Textures/BayerMatrix.png"
        };

        public int callbackOrder => -10000;

        public void OnPreprocessBuild(BuildReport report)
        {
            int materialCount = 0;
            int nullMaterialCount = 0;
            int nullShaderCount = 0;

            foreach (string file in Directory.GetFiles(
                Application.dataPath, "*.mat", SearchOption.AllDirectories))
            {
                string assetPath = "Assets" + file.Substring(Application.dataPath.Length)
                    .Replace('\\', '/');
                string shaderGuid = ReadShaderGuid(file);
                Material material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
                materialCount++;

                if (material == null)
                {
                    nullMaterialCount++;
                    Debug.LogWarning(
                        "GB_MATERIAL_LOAD_NULL|" + assetPath +
                        "|shaderGuid=" + shaderGuid +
                        "|assetGuid=" + AssetDatabase.AssetPathToGUID(assetPath));
                    continue;
                }

                if (material.shader == null)
                {
                    nullShaderCount++;
                    string shaderPath = string.IsNullOrEmpty(shaderGuid)
                        ? string.Empty
                        : AssetDatabase.GUIDToAssetPath(shaderGuid);
                    Debug.LogWarning(
                        "GB_MATERIAL_SHADER_NULL|" + assetPath +
                        "|shaderGuid=" + shaderGuid +
                        "|shaderPath=" + shaderPath);
                }
            }

            Debug.Log(
                "GB_MATERIAL_AUDIT|total=" + materialCount +
                "|loadNull=" + nullMaterialCount +
                "|shaderNull=" + nullShaderCount);

            foreach (string resourcePath in UrpResourcePaths)
            {
                UnityEngine.Object resource = AssetDatabase.LoadMainAssetAtPath(resourcePath);
                if (resource == null)
                    Debug.LogWarning("GB_URP_RESOURCE_LOAD_NULL|" + resourcePath);
                else
                    Debug.Log("GB_URP_RESOURCE_OK|" + resourcePath +
                        "|" + resource.GetType().FullName);
            }

            AuditGlobalSettingsGuids();
        }

        private static string ReadShaderGuid(string materialPath)
        {
            try
            {
                Match match = ShaderGuidPattern.Match(File.ReadAllText(materialPath));
                return match.Success ? match.Groups[1].Value : string.Empty;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("GB_MATERIAL_READ_FAILED|" + materialPath +
                    "|" + exception.GetType().Name);
                return string.Empty;
            }
        }

        private static void AuditGlobalSettingsGuids()
        {
            const string settingsPath =
                "Assets/MonoBehaviour/UniversalRenderPipelineGlobalSettings.asset";
            string fullPath = Path.Combine(
                Directory.GetCurrentDirectory(), settingsPath.Replace('/', Path.DirectorySeparatorChar));

            if (!File.Exists(fullPath))
            {
                Debug.LogWarning("GB_URP_GLOBAL_SETTINGS_MISSING|" + settingsPath);
                return;
            }

            var unresolved = new System.Collections.Generic.HashSet<string>(
                StringComparer.OrdinalIgnoreCase);
            string content = File.ReadAllText(fullPath);
            foreach (Match match in GuidPattern.Matches(content))
            {
                string guid = match.Groups[1].Value;
                if (guid == "0000000000000000f000000000000000")
                    continue;
                if (string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(guid)))
                    unresolved.Add(guid);
            }

            foreach (string guid in unresolved)
                Debug.LogWarning("GB_URP_GLOBAL_GUID_UNRESOLVED|" + guid);

            Debug.Log("GB_URP_GLOBAL_GUID_AUDIT|unresolved=" + unresolved.Count);
        }
    }
}
