using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using GB.Data.Loading;

namespace GangBeasts.CI
{
    /// <summary>
    /// Reconstructs the missing Addressables catalog from the recovered Unity
    /// project. The Android export retained the original AssetBundle assignments
    /// and serialized AssetReference GUIDs, but not Addressables settings.
    /// </summary>
    public static class AddressablesRecoveryBuild
    {
        private static readonly Regex AssetReferenceGuid =
            new Regex(@"m_AssetGUID:\s*([0-9a-fA-F]{32})", RegexOptions.Compiled);

        // AssetRipper preserved script references to the compiled URP runtime
        // assembly. This project rebuilds against URP package source scripts,
        // whose MonoScript GUIDs and file IDs differ from the original DLL.
        private const string LegacyVolumeComponentAssemblyGuid = "c88ab7b37c4f350242674d2efd621c19";
        private const string LegacyVolumeProfileAssemblyGuid = "57c9a3e5193e26c4b968cc86e528416d";

        private static readonly Regex MonoScriptReference =
            new Regex(@"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-fA-F]{32}),\s*type:\s*3\}",
                RegexOptions.Compiled);

        private static readonly Regex SerializedAssetName =
            new Regex(@"(?m)^\s*m_Name:\s*(.+?)\s*$", RegexOptions.Compiled);

        private static string GetUrpRuntimeScriptGuid(string className, string fileId)
        {
            // Most VolumeComponent subclasses live in Runtime/Overrides. Other
            // serialized URP ScriptableObjects such as PostProcessData live in
            // Runtime/Data, so fall back to an exact MonoScript name match within
            // the imported URP package.
            string scriptPath;
            if (fileId == "-549186028")
            {
                // Recovered pipeline assets keep their original assembly fileID,
                // but m_Name is the asset name (for example GB_Android_URP), not
                // the MonoScript class name. Resolve the actual URP asset type.
                scriptPath =
                    "Packages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs";
            }
            else if (fileId == "-1575395517")
            {
                // AssetRipper retained the assembly fileID but named renderer
                // assets after their source asset rather than the script type.
                scriptPath =
                    "Packages/com.unity.render-pipelines.universal/Runtime/UniversalRendererData.cs";
            }
            else if (fileId == "938447500")
            {
                scriptPath =
                    "Packages/com.unity.render-pipelines.universal/Runtime/UniversalAdditionalCameraData.cs";
            }
            else if (fileId == "-1431003440")
            {
                scriptPath =
                    "Packages/com.unity.render-pipelines.universal/Runtime/UniversalAdditionalLightData.cs";
            }
            else if (className == "SSAO")
            {
                // AssetRipper preserves the renderer-feature asset name "SSAO",
                // but the URP 12.1 source MonoScript class is
                // ScreenSpaceAmbientOcclusion in RendererFeatures.
                scriptPath =
                    "Packages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/ScreenSpaceAmbientOcclusion.cs";
            }
            else if (className == "PostProcessData")
            {
                scriptPath =
                    "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.cs";
            }
            else if (className == "UniversalRenderPipelineGlobalSettings")
            {
                scriptPath =
                    "Packages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipelineGlobalSettings.cs";
            }
            else
            {
                scriptPath =
                    "Packages/com.unity.render-pipelines.universal/Runtime/Overrides/" +
                    className + ".cs";
            }
            MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
            if (script == null)
            {
                string[] candidates = AssetDatabase.FindAssets(className + " t:MonoScript");
                var matches = new List<string>();
                for (int i = 0; i < candidates.Length; i++)
                {
                    string candidate = AssetDatabase.GUIDToAssetPath(candidates[i]);
                    if ((candidate.StartsWith(
                             "Packages/com.unity.render-pipelines.universal/",
                             StringComparison.Ordinal) ||
                         candidate.StartsWith(
                             "Packages/com.unity.render-pipelines.core/",
                             StringComparison.Ordinal)) &&
                        string.Equals(
                            Path.GetFileNameWithoutExtension(candidate),
                            className,
                            StringComparison.Ordinal) &&
                        AssetDatabase.LoadAssetAtPath<MonoScript>(candidate) != null)
                    {
                        matches.Add(candidate);
                    }
                }

                if (matches.Count == 1)
                {
                    scriptPath = matches[0];
                    script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
                }
                else if (matches.Count > 1)
                {
                    List<string> preferred = matches.FindAll(
                        candidate => candidate.Contains("/Runtime/Overrides/") ||
                                     candidate.Contains("/Runtime/Data/"));
                    if (preferred.Count == 1)
                    {
                        scriptPath = preferred[0];
                        script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
                    }
                }
            }

            if (script == null)
            {
                throw new InvalidOperationException(
                    "[GangBeasts Addressables] Could not find imported URP source script for '" +
                    className + "'. Expected " + scriptPath);
            }

            string guid = AssetDatabase.AssetPathToGUID(scriptPath);
            if (string.IsNullOrEmpty(guid))
            {
                throw new InvalidOperationException(
                    "[GangBeasts Addressables] URP source script has no AssetDatabase GUID: " + scriptPath);
            }
            return guid;
        }

        private const string LegacyUguiAssemblyGuid = "d3e719b59ab71ba3f6b398058c866280";
        private const string LegacyTmpAssemblyGuid = "67dfb1fdfb2b407222eda8e23ac8b724";

        private static readonly Dictionary<string, string> UguiScriptPaths =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "AspectRatioFitter", "Packages/com.unity.ugui/Runtime/UI/Core/Layout/AspectRatioFitter.cs" },
                { "BaseInput", "Packages/com.unity.ugui/Runtime/EventSystem/InputModules/BaseInput.cs" },
                { "BaseInputModule", "Packages/com.unity.ugui/Runtime/EventSystem/InputModules/BaseInputModule.cs" },
                { "BaseMeshEffect", "Packages/com.unity.ugui/Runtime/UI/Core/VertexModifiers/BaseMeshEffect.cs" },
                { "BaseRaycaster", "Packages/com.unity.ugui/Runtime/EventSystem/Raycasters/BaseRaycaster.cs" },
                { "Button", "Packages/com.unity.ugui/Runtime/UI/Core/Button.cs" },
                { "CanvasScaler", "Packages/com.unity.ugui/Runtime/UI/Core/Layout/CanvasScaler.cs" },
                { "ContentSizeFitter", "Packages/com.unity.ugui/Runtime/UI/Core/Layout/ContentSizeFitter.cs" },
                { "Dropdown", "Packages/com.unity.ugui/Runtime/UI/Core/Dropdown.cs" },
                { "EventSystem", "Packages/com.unity.ugui/Runtime/EventSystem/EventSystem.cs" },
                { "EventTrigger", "Packages/com.unity.ugui/Runtime/EventSystem/EventTrigger.cs" },
                { "Graphic", "Packages/com.unity.ugui/Runtime/UI/Core/Graphic.cs" },
                { "GraphicRaycaster", "Packages/com.unity.ugui/Runtime/UI/Core/GraphicRaycaster.cs" },
                { "GridLayoutGroup", "Packages/com.unity.ugui/Runtime/UI/Core/Layout/GridLayoutGroup.cs" },
                { "HorizontalLayoutGroup", "Packages/com.unity.ugui/Runtime/UI/Core/Layout/HorizontalLayoutGroup.cs" },
                { "RecoveredLayoutGroup", "Assets/Scripts/Assembly-CSharp/RecoveredLayoutGroup.cs" },
                { "Image", "Packages/com.unity.ugui/Runtime/UI/Core/Image.cs" },
                { "InputField", "Packages/com.unity.ugui/Runtime/UI/Core/InputField.cs" },
                { "LayoutElement", "Packages/com.unity.ugui/Runtime/UI/Core/Layout/LayoutElement.cs" },
                { "LayoutGroup", "Packages/com.unity.ugui/Runtime/UI/Core/Layout/LayoutGroup.cs" },
                { "Mask", "Packages/com.unity.ugui/Runtime/UI/Core/Mask.cs" },
                { "MaskableGraphic", "Packages/com.unity.ugui/Runtime/UI/Core/MaskableGraphic.cs" },
                { "Outline", "Packages/com.unity.ugui/Runtime/UI/Core/VertexModifiers/Outline.cs" },
                { "Physics2DRaycaster", "Packages/com.unity.ugui/Runtime/EventSystem/Raycasters/Physics2DRaycaster.cs" },
                { "PhysicsRaycaster", "Packages/com.unity.ugui/Runtime/EventSystem/Raycasters/PhysicsRaycaster.cs" },
                { "PointerInputModule", "Packages/com.unity.ugui/Runtime/EventSystem/InputModules/PointerInputModule.cs" },
                { "PositionAsUV1", "Packages/com.unity.ugui/Runtime/UI/Core/VertexModifiers/PositionAsUV1.cs" },
                { "RawImage", "Packages/com.unity.ugui/Runtime/UI/Core/RawImage.cs" },
                { "RectMask2D", "Packages/com.unity.ugui/Runtime/UI/Core/RectMask2D.cs" },
                { "Scrollbar", "Packages/com.unity.ugui/Runtime/UI/Core/Scrollbar.cs" },
                { "ScrollRect", "Packages/com.unity.ugui/Runtime/UI/Core/ScrollRect.cs" },
                { "Selectable", "Packages/com.unity.ugui/Runtime/UI/Core/Selectable.cs" },
                { "Shadow", "Packages/com.unity.ugui/Runtime/UI/Core/VertexModifiers/Shadow.cs" },
                { "Slider", "Packages/com.unity.ugui/Runtime/UI/Core/Slider.cs" },
                { "StandaloneInputModule", "Packages/com.unity.ugui/Runtime/EventSystem/InputModules/StandaloneInputModule.cs" },
                { "Text", "Packages/com.unity.ugui/Runtime/UI/Core/Text.cs" },
                { "Toggle", "Packages/com.unity.ugui/Runtime/UI/Core/Toggle.cs" },
                { "ToggleGroup", "Packages/com.unity.ugui/Runtime/UI/Core/ToggleGroup.cs" },
                { "TouchInputModule", "Packages/com.unity.ugui/Runtime/EventSystem/InputModules/TouchInputModule.cs" },
                { "UIBehaviour", "Packages/com.unity.ugui/Runtime/EventSystem/UIBehaviour.cs" },
                { "VerticalLayoutGroup", "Packages/com.unity.ugui/Runtime/UI/Core/Layout/VerticalLayoutGroup.cs" }
            };

        private static readonly Dictionary<string, string> UguiFileIdClasses =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "-619905303", "EventSystem" },
                { "-1862395651", "EventTrigger" },
                { "1327945023", "BaseInput" },
                { "-1837839079", "BaseInputModule" },
                { "-1235632416", "PointerInputModule" },
                { "1077351063", "StandaloneInputModule" },
                { "1997211142", "TouchInputModule" },
                { "-1394661563", "BaseRaycaster" },
                { "-1690312454", "Physics2DRaycaster" },
                { "-768656878", "PhysicsRaycaster" },
                { "479328781", "UIBehaviour" },
                { "1392445389", "Button" },
                { "853051423", "Dropdown" },
                { "383007879", "Graphic" },
                { "1301386320", "GraphicRaycaster" },
                { "-765806418", "Image" },
                { "575553740", "InputField" },
                { "-1254083943", "AspectRatioFitter" },
                { "1980459831", "CanvasScaler" },
                { "1741964061", "ContentSizeFitter" },
                { "-2095666955", "GridLayoutGroup" },
                { "-405508275", "HorizontalLayoutGroup" },
                { "812294440", "RecoveredLayoutGroup" },
                { "1297475563", "RecoveredLayoutGroup" },
                { "1679637790", "LayoutElement" },
                { "-555945567", "LayoutGroup" },
                { "-1200242548", "Mask" },
                { "-1493381411", "MaskableGraphic" },
                { "-98529514", "RawImage" },
                { "-146154839", "RectMask2D" },
                { "-2061169968", "Scrollbar" },
                { "1367256648", "ScrollRect" },
                { "-234403039", "Selectable" },
                { "1573420865", "Shadow" },
                { "-900027084", "Outline" },
                { "-113659843", "Slider" },
                { "708705254", "Text" },
                { "2109663825", "Toggle" },
                { "-1184210157", "ToggleGroup" },
                { "1649306735", "BaseMeshEffect" },
                { "1849938685", "PositionAsUV1" }
            };

        // TextMesh Pro 3.0.6 package-conversion GUIDs. These replace the
        // recovered runtime DLL's class fileIDs with package MonoScript assets.
        private static readonly Dictionary<string, string> TmpFileIdGuids =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "-806885394", "9541d86e2fd84c1d9990edf0852d74ab" }, // TextMeshPro
                { "-1620774994", "2da0c512f12947e489f739169773d7ca" }, // TMP_InputField
                { "-1936749209", "ab2114bdc8544297b417dfefe9f1e410" }, // TMP_StyleSheet
                { "-395462249", "2705215ac5b84b70bacc50632be6e391" }, // TMP_Settings
                { "-667331979", "71c1514a6bd24e1e882cebbe1904ce04" }, // TMP_FontAsset
                { "1148083418", "7b743370ac3e4ec2a1668f5455a8ef8a" }, // TMP_Dropdown
                { "1330537494", "07994bfe8b0e4adb97d706de5dea48d5" }, // TMP_SubMesh
                { "1453722849", "f4688fdb7df04437aeb418b961361dc5" }, // TextMeshProUGUI
                { "1908110080", "058cba836c1846c3aa1c5fd2e28aea77" }, // TMP_SubMeshUI
                { "2019389346", "84a92b25f83d49b9bc132d206b370281" }, // TMP_SpriteAsset
                { "2108210716", "54d21f6ece3b46479f0c328f8c6007e0" }, // TMP_ColorGradient
                { "311004786", "32d40088a6124c578ad6b428df586e2e" } // TextContainer
            };

        private static bool HasUguiField(string yamlBlock, string field)
        {
            return Regex.IsMatch(
                yamlBlock,
                @"(?m)^\s{2}" + Regex.Escape(field) + @":");
        }

        private static string InferUguiScriptClass(string yamlBlock, string fileId)
        {
            if (HasUguiField(yamlBlock, "m_AllowSwitchOff")) return "ToggleGroup";
            if (HasUguiField(yamlBlock, "m_Template")) return "Dropdown";
            if (HasUguiField(yamlBlock, "m_NumberOfSteps")) return "Scrollbar";
            if (HasUguiField(yamlBlock, "m_Content") &&
                HasUguiField(yamlBlock, "m_MovementType")) return "ScrollRect";
            if (HasUguiField(yamlBlock, "m_Softness") &&
                HasUguiField(yamlBlock, "m_Padding")) return "RectMask2D";
            if (HasUguiField(yamlBlock, "m_IgnoreReversedGraphics")) return "GraphicRaycaster";
            if (HasUguiField(yamlBlock, "m_IgnoreLayout")) return "LayoutElement";
            if (HasUguiField(yamlBlock, "m_FontData")) return "Text";
            if (HasUguiField(yamlBlock, "m_TextComponent") &&
                HasUguiField(yamlBlock, "m_Placeholder")) return "InputField";
            if (HasUguiField(yamlBlock, "m_UiScaleMode")) return "CanvasScaler";
            if (HasUguiField(yamlBlock, "m_Delegates")) return "EventTrigger";
            if (HasUguiField(yamlBlock, "m_ShowMaskGraphic")) return "Mask";
            if (HasUguiField(yamlBlock, "m_AspectMode")) return "AspectRatioFitter";
            if (HasUguiField(yamlBlock, "m_HorizontalFit")) return "ContentSizeFitter";
            if (HasUguiField(yamlBlock, "m_FillRect")) return "Slider";
            if (HasUguiField(yamlBlock, "m_IsOn") &&
                HasUguiField(yamlBlock, "m_OnValueChanged")) return "Toggle";
            if (HasUguiField(yamlBlock, "m_OnClick")) return "Button";
            if (HasUguiField(yamlBlock, "m_StartCorner")) return "GridLayoutGroup";
            if (HasUguiField(yamlBlock, "m_Sprite") &&
                HasUguiField(yamlBlock, "m_FillCenter")) return "Image";
            if (HasUguiField(yamlBlock, "m_Texture") &&
                HasUguiField(yamlBlock, "m_UVRect")) return "RawImage";
            if (HasUguiField(yamlBlock, "m_FirstSelected")) return "EventSystem";
            if (HasUguiField(yamlBlock, "m_HorizontalAxis") &&
                HasUguiField(yamlBlock, "m_SubmitButton")) return "StandaloneInputModule";
            if (HasUguiField(yamlBlock, "m_ChildForceExpandWidth") &&
                HasUguiField(yamlBlock, "m_ChildControlWidth") &&
                HasUguiField(yamlBlock, "m_ReverseArrangement")) return "RecoveredLayoutGroup";

            var fieldNames = new List<string>();
            foreach (Match fieldMatch in Regex.Matches(
                         yamlBlock, @"(?m)^\s{2}([A-Za-z_]\w*):"))
            {
                string fieldName = fieldMatch.Groups[1].Value;
                if (!fieldNames.Contains(fieldName)) fieldNames.Add(fieldName);
            }

            throw new InvalidOperationException(
                "[GangBeasts Addressables] Cannot infer Unity UI script class for legacy fileID " +
                fileId + ". YAML component fields: " +
                string.Join(", ", fieldNames.ToArray()));
        }

        private static string GetUguiScriptGuid(string className)
        {
            if (!UguiScriptPaths.TryGetValue(className, out string scriptPath))
            {
                throw new InvalidOperationException(
                    "[GangBeasts Addressables] No uGUI source-script path is registered for " +
                    className);
            }

            MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
            if (script == null)
            {
                throw new InvalidOperationException(
                    "[GangBeasts Addressables] uGUI source script is not imported: " + scriptPath);
            }

            string guid = AssetDatabase.AssetPathToGUID(scriptPath);
            if (string.IsNullOrEmpty(guid))
            {
                throw new InvalidOperationException(
                    "[GangBeasts Addressables] uGUI source script has no AssetDatabase GUID: " +
                    scriptPath);
            }
            return guid;
        }

        public static void RepairUguiScriptReferences()
        {
            int repaired = 0;
            var changedPaths = new List<string>();
            foreach (string file in Directory.GetFiles(
                         Application.dataPath, "*", SearchOption.AllDirectories))
            {
                string extension = Path.GetExtension(file);
                if (!string.Equals(extension, ".asset", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(extension, ".prefab", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(extension, ".unity", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string original = File.ReadAllText(file);
                if (original.IndexOf(LegacyUguiAssemblyGuid, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                string updated = MonoScriptReference.Replace(original, match =>
                {
                    if (!string.Equals(
                            match.Groups[2].Value,
                            LegacyUguiAssemblyGuid,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        return match.Value;
                    }

                    string fileId = match.Groups[1].Value;
                    string className;
                    if (!UguiFileIdClasses.TryGetValue(fileId, out className))
                    {
                        int blockStart = original.LastIndexOf(
                            "--- !u!", match.Index, StringComparison.Ordinal);
                        int blockEnd = original.IndexOf(
                            "--- !u!", match.Index + match.Length, StringComparison.Ordinal);
                        if (blockStart < 0) blockStart = 0;
                        if (blockEnd < 0) blockEnd = original.Length;
                        string block = original.Substring(blockStart, blockEnd - blockStart);
                        className = InferUguiScriptClass(block, fileId);
                    }

                    string guid = GetUguiScriptGuid(className);
                    repaired++;
                    return "m_Script: {fileID: 11500000, guid: " + guid + ", type: 3}";
                });

                if (updated != original)
                {
                    File.WriteAllText(file, updated);
                    string relative = file.Substring(Application.dataPath.Length + 1)
                        .Replace('\\', '/');
                    changedPaths.Add("Assets/" + relative);
                }
            }

            foreach (string assetPath in changedPaths)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            }
            if (changedPaths.Count > 0)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }

            Debug.Log(
                "[GangBeasts Addressables] Repaired legacy UnityEngine.UI assembly references: " +
                repaired + " components across " + changedPaths.Count + " serialized assets.");
        }

        public static void RepairTmpScriptReferences()
        {
            int repaired = 0;
            var changedPaths = new List<string>();
            foreach (string file in Directory.GetFiles(
                         Application.dataPath, "*", SearchOption.AllDirectories))
            {
                string extension = Path.GetExtension(file);
                if (!string.Equals(extension, ".asset", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(extension, ".prefab", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(extension, ".unity", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string original = File.ReadAllText(file);
                if (original.IndexOf(LegacyTmpAssemblyGuid, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                string updated = MonoScriptReference.Replace(original, match =>
                {
                    if (!string.Equals(
                            match.Groups[2].Value,
                            LegacyTmpAssemblyGuid,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        return match.Value;
                    }

                    string fileId = match.Groups[1].Value;
                    if (!TmpFileIdGuids.TryGetValue(fileId, out string guid))
                    {
                        throw new InvalidOperationException(
                            "[GangBeasts TextMeshPro] No package script mapping for legacy fileID " +
                            fileId + " in " + file);
                    }

                    string scriptPath = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(scriptPath) ||
                        AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath) == null)
                    {
                        throw new InvalidOperationException(
                            "[GangBeasts TextMeshPro] Package 3.0.6 MonoScript GUID is unavailable: " +
                            guid + " for legacy fileID " + fileId);
                    }

                    repaired++;
                    return "m_Script: {fileID: 11500000, guid: " + guid + ", type: 3}";
                });

                if (updated != original)
                {
                    File.WriteAllText(file, updated);
                    string relative = file.Substring(Application.dataPath.Length + 1)
                        .Replace('\\', '/');
                    changedPaths.Add("Assets/" + relative);
                }
            }

            foreach (string assetPath in changedPaths)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            }
            if (changedPaths.Count > 0)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }

            Debug.Log(
                "[GangBeasts TextMeshPro] Repaired legacy Unity.TextMeshPro.dll references: " +
                repaired + " components across " + changedPaths.Count + " serialized assets.");
        }

        public static void RepairUrpVolumeScriptReferences()
        {
            const string profileScriptPath =
                "Packages/com.unity.render-pipelines.core/Runtime/Volume/VolumeProfile.cs";
            MonoScript profileScript =
                AssetDatabase.LoadAssetAtPath<MonoScript>(profileScriptPath);
            if (profileScript == null)
            {
                throw new InvalidOperationException(
                    "[GangBeasts Addressables] URP VolumeProfile source script is not imported: " +
                    profileScriptPath);
            }

            string profileScriptGuid = AssetDatabase.AssetPathToGUID(profileScriptPath);
            if (string.IsNullOrEmpty(profileScriptGuid))
            {
                throw new InvalidOperationException(
                    "[GangBeasts Addressables] URP VolumeProfile source script has no GUID.");
            }

            // Build a fileID-to-source-GUID map from every recovered ScriptableObject
            // asset. The original URP runtime DLL GUID is shared by VolumeComponents,
            // renderer data, PostProcessData and other URP types; fileID identifies
            // the concrete type.
            var componentScriptGuids = new Dictionary<string, string>(StringComparer.Ordinal);

            // These URP components occur in scenes and prefabs rather than as
            // standalone ScriptableObject assets, so seed their known assembly
            // fileIDs explicitly before scanning asset-backed types.
            componentScriptGuids["-1575395517"] =
                GetUrpRuntimeScriptGuid("UniversalRendererData", "-1575395517");
            componentScriptGuids["938447500"] =
                GetUrpRuntimeScriptGuid("UniversalAdditionalCameraData", "938447500");
            componentScriptGuids["-1431003440"] =
                GetUrpRuntimeScriptGuid("UniversalAdditionalLightData", "-1431003440");
            componentScriptGuids["304953222"] =
                GetUrpRuntimeScriptGuid("PostProcessData", "304953222");
            componentScriptGuids["474283971"] =
                GetUrpRuntimeScriptGuid("UniversalRenderPipelineGlobalSettings", "474283971");

            foreach (string file in Directory.GetFiles(
                         Application.dataPath, "*.asset", SearchOption.AllDirectories))
            {
                string yaml = File.ReadAllText(file);
                Match scriptMatch = MonoScriptReference.Match(yaml);
                if (!scriptMatch.Success ||
                    !string.Equals(
                        scriptMatch.Groups[2].Value,
                        LegacyVolumeComponentAssemblyGuid,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Match nameMatch = SerializedAssetName.Match(yaml);
                if (!nameMatch.Success)
                {
                    throw new InvalidOperationException(
                        "[GangBeasts Addressables] Cannot identify URP component type in " + file);
                }

                string className = nameMatch.Groups[1].Value.Trim().Trim('"');
                string fileId = scriptMatch.Groups[1].Value;
                string sourceGuid = GetUrpRuntimeScriptGuid(className, fileId);
                if (componentScriptGuids.TryGetValue(fileId, out string existingGuid) &&
                    !string.Equals(existingGuid, sourceGuid, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "[GangBeasts Addressables] Conflicting URP component fileID mapping: " +
                        fileId + " -> " + existingGuid + " / " + sourceGuid);
                }
                componentScriptGuids[fileId] = sourceGuid;
            }

            int repairedProfiles = 0;
            int repairedComponents = 0;
            var changedPaths = new List<string>();
            string[] serializedFiles = Directory.GetFiles(
                Application.dataPath, "*", SearchOption.AllDirectories);

            foreach (string file in serializedFiles)
            {
                string extension = Path.GetExtension(file);
                if (!string.Equals(extension, ".asset", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(extension, ".prefab", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(extension, ".unity", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string original = File.ReadAllText(file);
                if (original.IndexOf(LegacyVolumeComponentAssemblyGuid, StringComparison.OrdinalIgnoreCase) < 0 &&
                    original.IndexOf(LegacyVolumeProfileAssemblyGuid, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                string updated = MonoScriptReference.Replace(original, match =>
                {
                    string fileId = match.Groups[1].Value;
                    string oldGuid = match.Groups[2].Value;
                    string newGuid;
                    if (string.Equals(
                            oldGuid, LegacyVolumeProfileAssemblyGuid,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        newGuid = profileScriptGuid;
                        repairedProfiles++;
                    }
                    else if (string.Equals(
                                 oldGuid, LegacyVolumeComponentAssemblyGuid,
                                 StringComparison.OrdinalIgnoreCase))
                    {
                        if (!componentScriptGuids.TryGetValue(fileId, out newGuid))
                        {
                            throw new InvalidOperationException(
                                "[GangBeasts Addressables] No URP source-script mapping for " +
                                "legacy VolumeComponent fileID " + fileId + " in " + file);
                        }
                        repairedComponents++;
                    }
                    else
                    {
                        return match.Value;
                    }

                    return "m_Script: {fileID: 11500000, guid: " + newGuid + ", type: 3}";
                });

                if (updated != original)
                {
                    File.WriteAllText(file, updated);
                    string relative = file.Substring(Application.dataPath.Length + 1)
                        .Replace('\\', '/');
                    changedPaths.Add("Assets/" + relative);
                }
            }

            foreach (string assetPath in changedPaths)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            }
            if (changedPaths.Count > 0)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }

            Debug.Log(
                "[GangBeasts Addressables] Repaired compiled-assembly URP script references: " +
                repairedProfiles + " VolumeProfile references, " +
                repairedComponents + " VolumeComponent references across " +
                changedPaths.Count + " serialized assets.");
        }

        private static readonly HashSet<string> SerializedExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".asset", ".prefab", ".unity", ".mat", ".controller", ".anim",
                ".overrideController", ".spriteatlas", ".renderTexture",
                ".lighting", ".terrainlayer", ".physicMaterial", ".preset"
            };

        private static AddressableAssetGroup CreateGroup(
            AddressableAssetSettings settings,
            string groupName,
            AddressableAssetGroup template)
        {
            AddressableAssetGroup group = settings.FindGroup(groupName);
            if (group == null)
            {
                group = settings.CreateGroup(
                    groupName,
                    false,
                    false,
                    false,
                    template != null ? template.Schemas : null,
                    typeof(BundledAssetGroupSchema),
                    typeof(ContentUpdateGroupSchema));
            }

            BundledAssetGroupSchema bundled = group.GetSchema<BundledAssetGroupSchema>();
            if (bundled == null)
            {
                bundled = group.AddSchema<BundledAssetGroupSchema>();
            }
            // Every recovered group is part of the local player catalog. The
            // original AssetBundle names are only grouping hints; they must not
            // leave a startup dependency in a non-buildable group.
            bundled.IncludeInBuild = true;
            bundled.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;

            if (group.GetSchema<ContentUpdateGroupSchema>() == null)
            {
                group.AddSchema<ContentUpdateGroupSchema>();
            }

            return group;
        }

        private static string SafeGroupName(string value)
        {
            return "Recovered_" + Regex.Replace(value, @"[^A-Za-z0-9_-]", "_");
        }

        private static bool IsSerializedAsset(string path)
        {
            return SerializedExtensions.Contains(Path.GetExtension(path));
        }

        private static void RecoverSceneDataReferences()
        {
            const string sceneListPath = "Assets/MonoBehaviour/SceneList.asset";
            const string recoveryFolder = "Assets/MonoBehaviour/RecoveredSceneData";

            AddressableDataCache sceneList =
                AssetDatabase.LoadAssetAtPath<AddressableDataCache>(sceneListPath);
            if (sceneList == null)
            {
                throw new InvalidOperationException(
                    "Could not find the recovered SceneList AddressableDataCache at " + sceneListPath);
            }

            if (!AssetDatabase.IsValidFolder(recoveryFolder))
            {
                AssetDatabase.CreateFolder("Assets/MonoBehaviour", "RecoveredSceneData");
            }

            SerializedObject sceneListObject = new SerializedObject(sceneList);
            SerializedProperty assets = sceneListObject.FindProperty("_assets");
            if (assets == null || !assets.isArray)
            {
                throw new InvalidOperationException("SceneList has no serialized _assets array.");
            }

            int recovered = 0;
            for (int i = 0; i < assets.arraySize; i++)
            {
                SerializedProperty entry = assets.GetArrayElementAtIndex(i);
                SerializedProperty keyProperty = entry.FindPropertyRelative("Key");
                SerializedProperty assetProperty = entry.FindPropertyRelative("Asset");
                SerializedProperty guidProperty =
                    assetProperty != null ? assetProperty.FindPropertyRelative("m_AssetGUID") : null;

                string key = keyProperty != null ? keyProperty.stringValue : null;
                string currentGuid = guidProperty != null ? guidProperty.stringValue : null;
                if (string.IsNullOrEmpty(key) || guidProperty == null)
                {
                    throw new InvalidOperationException(
                        "SceneList entry " + i + " is missing its key or AssetReference GUID.");
                }

                string currentPath = AssetDatabase.GUIDToAssetPath(currentGuid);
                if (!string.IsNullOrEmpty(currentPath) &&
                    !currentPath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                {
                    if (AssetDatabase.LoadAssetAtPath<SceneData>(currentPath) != null)
                    {
                        continue;
                    }

                    throw new InvalidOperationException(
                        "SceneList key '" + key + "' resolves to '" + currentPath +
                        "', which is neither a scene nor a SceneData asset.");
                }

                string scenePath = currentPath;
                if (string.IsNullOrEmpty(scenePath))
                {
                    string[] candidates = AssetDatabase.FindAssets(key);
                    for (int candidateIndex = 0; candidateIndex < candidates.Length; candidateIndex++)
                    {
                        string candidatePath = AssetDatabase.GUIDToAssetPath(candidates[candidateIndex]);
                        if (candidatePath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(
                                Path.GetFileNameWithoutExtension(candidatePath),
                                key,
                                StringComparison.OrdinalIgnoreCase))
                        {
                            scenePath = candidatePath;
                            break;
                        }
                    }
                }

                if (string.IsNullOrEmpty(scenePath) ||
                    !scenePath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Could not resolve the actual Unity scene for SceneList key '" + key + "'.");
                }

                string sceneGuid = AssetDatabase.AssetPathToGUID(scenePath);
                if (string.IsNullOrEmpty(sceneGuid))
                {
                    throw new InvalidOperationException("Scene has no GUID: " + scenePath);
                }

                string safeKey = Regex.Replace(key, @"[^A-Za-z0-9_-]", "_");
                string sceneDataPath = recoveryFolder + "/SceneData_" + safeKey + ".asset";
                SceneData sceneData = AssetDatabase.LoadAssetAtPath<SceneData>(sceneDataPath);
                if (sceneData == null)
                {
                    if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(sceneDataPath) != null)
                    {
                        throw new InvalidOperationException(
                            "Recovered SceneData path is occupied by a different asset: " + sceneDataPath);
                    }

                    sceneData = ScriptableObject.CreateInstance<SceneData>();
                    sceneData.name = "SceneData_" + safeKey;
                    AssetDatabase.CreateAsset(sceneData, sceneDataPath);
                }

                SerializedObject sceneDataObject = new SerializedObject(sceneData);
                SerializedProperty sceneReference = sceneDataObject.FindProperty("_sceneRef");
                SerializedProperty sceneReferenceGuid =
                    sceneReference != null ? sceneReference.FindPropertyRelative("m_AssetGUID") : null;
                if (sceneReferenceGuid == null)
                {
                    throw new InvalidOperationException(
                        "SceneData has no serialized _sceneRef AssetReference: " + sceneDataPath);
                }

                sceneReferenceGuid.stringValue = sceneGuid;
                SerializedProperty subObjectName =
                    sceneReference.FindPropertyRelative("m_SubObjectName");
                if (subObjectName != null) subObjectName.stringValue = string.Empty;
                SerializedProperty subObjectType =
                    sceneReference.FindPropertyRelative("m_SubObjectType");
                if (subObjectType != null) subObjectType.stringValue = string.Empty;
                sceneDataObject.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(sceneData);

                string sceneDataGuid = AssetDatabase.AssetPathToGUID(sceneDataPath);
                if (string.IsNullOrEmpty(sceneDataGuid))
                {
                    throw new InvalidOperationException("Recovered SceneData has no GUID: " + sceneDataPath);
                }

                guidProperty.stringValue = sceneDataGuid;
                recovered++;
                Debug.Log(
                    "[GangBeasts Addressables] Wrapped SceneList key '" + key +
                    "' -> " + scenePath + " as " + sceneDataPath);
            }

            sceneListObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(sceneList);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            Debug.Log(
                "[GangBeasts Addressables] Recovered " + recovered +
                " SceneData wrappers in SceneList; existing valid SceneData entries were preserved.");
        }

        private static void AddReferenceEntries(
            AddressableAssetSettings settings,
            AddressableAssetGroup defaultGroup,
            HashSet<string> guids,
            ref int added,
            ref int missing)
        {
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(path))
                {
                    missing++;
                    Debug.LogWarning("[GangBeasts Addressables] Unresolved serialized AssetReference GUID: " + guid);
                    continue;
                }

                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null)
                {
                    entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                    added++;
                }

                // AssetReference.RuntimeKey is the original GUID. Preserve that
                // exact key as an explicit catalog address as well, so recovery
                // does not depend on Addressables' implicit GUID-key behavior.
                entry.address = guid;
                BundledAssetGroupSchema bundled = entry.parentGroup != null
                    ? entry.parentGroup.GetSchema<BundledAssetGroupSchema>()
                    : null;
                if (bundled == null && entry.parentGroup != null)
                {
                    bundled = entry.parentGroup.AddSchema<BundledAssetGroupSchema>();
                }
                if (bundled != null) bundled.IncludeInBuild = true;
            }
        }

        private static readonly string[] RequiredStartupAssetGuids =
        {
            "39b2495a0a31a9044aa80aeb166ab09d", // UILists
            "a7fc2445ab774424e942462e88cc1d19", // DataList
            "22abf04e6e5bb2848b5f351cf53a799b", // BeastList
            "7e1ed79dc892378498f1a16d066efdef", // GraphicsList
            "63158c764921610488e10f4a18fa5d68", // PlatformList
            "801490adc7a00f54c8f8776727c991d6", // Global
            "950a5d189af763742adeb8ad1d48b3ce", // GlobalManager
            "1799baabdb652b144a512dae31223740", // GraphicsTracker
            "31c9e9a82f788184ebd56f61cd18c42b", // Post Processing Defaults
            "7f8242b542637e84a9bd6f602ea431dd", // Xbox
            "814c4adb4a7de604cb2ca09e957ec959", // Switch
            "35414b4a7b6ab9d41939ce66e38d977b", // PS4_Default
            "e0c8b12ca3a0961429764d17c61dd634", // PS4
            "cebd018d906a573469256ed208ed3490"  // Oculus
        };

        private static void EnsureRequiredStartupEntries(
            AddressableAssetSettings settings,
            AddressableAssetGroup defaultGroup)
        {
            int verified = 0;
            foreach (string guid in RequiredStartupAssetGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(path))
                {
                    throw new InvalidOperationException(
                        "[GangBeasts Addressables] Required startup GUID has no asset path: " + guid);
                }

                UnityEngine.Object asset = AssetDatabase.LoadMainAssetAtPath(path);
                if (asset == null)
                {
                    throw new InvalidOperationException(
                        "[GangBeasts Addressables] Required startup asset failed to import: " +
                        guid + " -> " + path +
                        ". Check its MonoBehaviour script/package dependencies.");
                }

                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null)
                {
                    entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                }
                if (entry == null || entry.parentGroup == null)
                {
                    throw new InvalidOperationException(
                        "[GangBeasts Addressables] Could not create a catalog entry for " +
                        guid + " -> " + path);
                }

                entry.address = guid;
                BundledAssetGroupSchema bundled =
                    entry.parentGroup.GetSchema<BundledAssetGroupSchema>();
                if (bundled == null)
                {
                    bundled = entry.parentGroup.AddSchema<BundledAssetGroupSchema>();
                }
                bundled.IncludeInBuild = true;
                EditorUtility.SetDirty(entry.parentGroup);
                verified++;
                Debug.Log(
                    "[GangBeasts Addressables] Required startup catalog entry verified: " +
                    guid + " -> " + path + "; group=" + entry.parentGroup.Name +
                    "; address=" + entry.address + "; IncludeInBuild=" + bundled.IncludeInBuild);
            }

            Debug.Log(
                "[GangBeasts Addressables] Verified and forced " + verified +
                " required startup assets into the local player catalog.");
        }

        public static void Build()
        {
            RecoverSceneDataReferences();

            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            if (settings == null)
            {
                throw new InvalidOperationException("Unity Addressables settings could not be created.");
            }

            settings.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer;
            settings.BuildRemoteCatalog = false;

            AddressableAssetGroup defaultGroup = settings.DefaultGroup;
            if (defaultGroup == null)
            {
                defaultGroup = CreateGroup(settings, "Recovered_Default", null);
                settings.DefaultGroup = defaultGroup;
            }
            else
            {
                CreateGroup(settings, defaultGroup.Name, defaultGroup);
            }

            string[] allPaths = AssetDatabase.GetAllAssetPaths();
            var bundleGroups = new Dictionary<string, AddressableAssetGroup>(StringComparer.Ordinal);
            var importersToClear = new List<AssetImporter>();
            int bundleEntries = 0;

            // Preserve the original bundle boundaries by translating each
            // recovered AssetBundle name into a local Addressables group.
            foreach (string path in allPaths)
            {
                if (!path.StartsWith("Assets/", StringComparison.Ordinal) ||
                    AssetDatabase.IsValidFolder(path))
                {
                    continue;
                }

                AssetImporter importer = AssetImporter.GetAtPath(path);
                if (importer == null || string.IsNullOrEmpty(importer.assetBundleName))
                {
                    continue;
                }

                string bundleKey = importer.assetBundleName + "|" + importer.assetBundleVariant;
                if (!bundleGroups.TryGetValue(bundleKey, out AddressableAssetGroup group))
                {
                    group = CreateGroup(settings, SafeGroupName(bundleKey), defaultGroup);
                    bundleGroups.Add(bundleKey, group);
                }

                string guid = AssetDatabase.AssetPathToGUID(path);
                if (!string.IsNullOrEmpty(guid))
                {
                    settings.CreateOrMoveEntry(guid, group);
                    bundleEntries++;
                    importersToClear.Add(importer);
                }
            }

            // AssetReferences are serialized as m_AssetGUID in scenes,
            // prefabs and ScriptableObjects. Add every resolved target so
            // GUID-based loads work without the original Android catalog.
            var referencedGuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string[] serializedFiles = Directory.GetFiles(
                Application.dataPath, "*", SearchOption.AllDirectories);
            foreach (string file in serializedFiles)
            {
                if (!IsSerializedAsset(file))
                {
                    continue;
                }

                string text;
                try
                {
                    text = File.ReadAllText(file);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[GangBeasts Addressables] Could not scan " + file + ": " + exception.Message);
                    continue;
                }

                MatchCollection matches = AssetReferenceGuid.Matches(text);
                foreach (Match match in matches)
                {
                    referencedGuids.Add(match.Groups[1].Value.ToLowerInvariant());
                }
            }

            int referenceEntries = 0;
            int missingReferences = 0;
            AddReferenceEntries(
                settings, defaultGroup, referencedGuids,
                ref referenceEntries, ref missingReferences);

            // These assets are loaded before the menu can appear. Fail the CI
            // build if any required cache/profile cannot be imported or entered
            // into the local catalog, rather than shipping a black-screen IPA.
            EnsureRequiredStartupEntries(settings, defaultGroup);

            // CostumeDatabase.Load() resolves the "Costume" label, while the
            // native startup downloader requests the two database labels.
            string[] costumeGuids = AssetDatabase.FindAssets("t:CostumeObject");
            if (costumeGuids.Length == 0)
            {
                throw new InvalidOperationException(
                    "No CostumeObject ScriptableObjects were found; refusing to build an empty costume catalog.");
            }

            foreach (string guid in costumeGuids)
            {
                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null)
                {
                    entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                }

                entry.SetLabel("Costume", true, true);
            }

            // Each CostumeObject serializes AssetReferenceGameObject entries in
            // its CostumeItems array. The native ActorCostume loader resolves
            // those referenced prefabs through the separate "CostumeItem" label.
            var costumeItemGuids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string costumeGuid in costumeGuids)
            {
                string costumePath = AssetDatabase.GUIDToAssetPath(costumeGuid);
                if (string.IsNullOrEmpty(costumePath))
                {
                    continue;
                }

                try
                {
                    string yaml = File.ReadAllText(Path.GetFullPath(costumePath));
                    MatchCollection itemReferences = AssetReferenceGuid.Matches(yaml);
                    foreach (Match match in itemReferences)
                    {
                        string itemGuid = match.Groups[1].Value.ToLowerInvariant();
                        if (!string.Equals(itemGuid, costumeGuid, StringComparison.OrdinalIgnoreCase))
                        {
                            costumeItemGuids.Add(itemGuid);
                        }
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[GangBeasts Addressables] Could not inspect CostumeObject " +
                        costumePath + ": " + exception.Message);
                }
            }

            int costumeItemEntries = 0;
            foreach (string itemGuid in costumeItemGuids)
            {
                string itemPath = AssetDatabase.GUIDToAssetPath(itemGuid);
                if (string.IsNullOrEmpty(itemPath))
                {
                    missingReferences++;
                    Debug.LogWarning("[GangBeasts Addressables] Unresolved CostumeItem AssetReference: " + itemGuid);
                    continue;
                }

                AddressableAssetEntry itemEntry = settings.FindAssetEntry(itemGuid);
                if (itemEntry == null)
                {
                    itemEntry = settings.CreateOrMoveEntry(itemGuid, defaultGroup);
                }

                itemEntry.SetLabel("CostumeItem", true, true);
                costumeItemEntries++;
            }

            // Localization uses a label for all StringTable assets and a
            // stable address for StringTable Shared Data. The AssetRipper export
            // moved that shared asset under MonoBehaviour, so restore its original
            // runtime key explicitly.
            foreach (string path in allPaths)
            {
                if (!path.StartsWith("Assets/", StringComparison.Ordinal) ||
                    AssetDatabase.IsValidFolder(path))
                {
                    continue;
                }

                string fileName = Path.GetFileName(path);
                if (fileName.StartsWith("StringTable_", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(Path.GetExtension(path), ".asset", StringComparison.OrdinalIgnoreCase))
                {
                    string guid = AssetDatabase.AssetPathToGUID(path);
                    if (!string.IsNullOrEmpty(guid))
                    {
                        AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                        if (entry == null) entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                        entry.SetLabel("Locale", true, true);
                    }
                }

                if (string.Equals(fileName, "StringTable Shared Data.asset", StringComparison.OrdinalIgnoreCase))
                {
                    string guid = AssetDatabase.AssetPathToGUID(path);
                    if (!string.IsNullOrEmpty(guid))
                    {
                        AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                        if (entry == null) entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                        entry.address = "Assets/StringTable Shared Data.asset";
                    }
                }
            }

            const string localizationSettingsPath = "Assets/MonoBehaviour/LocalizationSettings.asset";
            string localizationSettingsGuid = AssetDatabase.AssetPathToGUID(localizationSettingsPath);
            if (!string.IsNullOrEmpty(localizationSettingsGuid))
            {
                AddressableAssetEntry entry = settings.FindAssetEntry(localizationSettingsGuid);
                if (entry == null) entry = settings.CreateOrMoveEntry(localizationSettingsGuid, defaultGroup);
                entry.address = "LocalizationSettings";
            }

            // Restore the stable addresses and labels used by native async loaders.
            // The exported asset files were flattened into MonoBehaviour, but their
            // runtime keys remain the original Core/... addresses.
            int audioEntries = 0;
            int loadingEntries = 0;
            foreach (string path in allPaths)
            {
                if (!path.StartsWith("Assets/", StringComparison.Ordinal) ||
                    AssetDatabase.IsValidFolder(path) ||
                    !string.Equals(Path.GetExtension(path), ".asset", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string fileName = Path.GetFileName(path);
                bool audioAsset = Regex.IsMatch(fileName, @"(Audio|Jukebox|Music)", RegexOptions.IgnoreCase);
                bool loadingAsset = Regex.IsMatch(fileName, @"(LoadingScreenArchive|LoadingConfig|LoadScreen)", RegexOptions.IgnoreCase);
                if (!audioAsset && !loadingAsset)
                {
                    continue;
                }

                string guid = AssetDatabase.AssetPathToGUID(path);
                if (string.IsNullOrEmpty(guid)) continue;

                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null) entry = settings.CreateOrMoveEntry(guid, defaultGroup);

                if (audioAsset)
                {
                    entry.SetLabel("Audio", true, true);
                    audioEntries++;
                }
                if (loadingAsset)
                {
                    entry.SetLabel("Loading", true, true);
                    loadingEntries++;
                }
            }

            string[] audioConfigGuids = AssetDatabase.FindAssets("t:AudioConfig");
            foreach (string guid in audioConfigGuids)
            {
                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null) entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                entry.address = "Core/Audio/AudioConfig.asset";
                entry.SetLabel("Audio", true, true);
            }

            string[] jukeboxConfigGuids = AssetDatabase.FindAssets("t:JukeboxConfig");
            foreach (string guid in jukeboxConfigGuids)
            {
                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null) entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                entry.address = "Core/Audio/JukeboxConfig.asset";
                entry.SetLabel("Audio", true, true);
            }

            string[] audioDatabaseGuids = AssetDatabase.FindAssets("t:AudioDatabase");
            foreach (string guid in audioDatabaseGuids)
            {
                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null) entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                entry.address = "Core/Audio/AudioEvents.asset";
                entry.SetLabel("Audio", true, true);
            }

            string[] loadingArchiveGuids = AssetDatabase.FindAssets("t:LoadingScreenArchive");
            foreach (string guid in loadingArchiveGuids)
            {
                AddressableAssetEntry entry = settings.FindAssetEntry(guid);
                if (entry == null) entry = settings.CreateOrMoveEntry(guid, defaultGroup);
                entry.SetLabel("Loading", true, true);
                loadingEntries++;
            }

            // The original project stored these assets as legacy AssetBundles.
            // Their contents are now represented by Addressables groups above.
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (AssetImporter importer in importersToClear)
                {
                    if (importer != null)
                    {
                        importer.SetAssetBundleNameAndVariant(string.Empty, string.Empty);
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            Debug.Log(
                "[GangBeasts Addressables] Rebuilt catalog inputs: " +
                bundleEntries + " legacy-bundle assets, " +
                bundleGroups.Count + " bundle groups, " +
                referenceEntries + " direct AssetReference entries, " +
                costumeGuids.Length + " CostumeObject entries, " +
                costumeItemEntries + " CostumeItem entries, " +
                audioEntries + " Audio assets, " + loadingEntries + " Loading assets, " +
                missingReferences + " unresolved optional references.");

            // Unity's Addressables player-build processor now builds the local
            // catalog and copies its bundles into StreamingAssets as part of
            // BuildPipeline.BuildPlayer. Keep this enabled for the iOS export.
            Debug.Log("[GangBeasts Addressables] Catalog configured; Unity will build local iOS content with the player.");
        }
    }
}
