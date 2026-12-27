using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetRipperPatches.Editor
{
    /// <summary>
    /// Recovers audio effect parameter names in AssetRipper-exported mixer assets.
    /// Only marks an effect controller dirty when PreallocateGUIDs actually changes
    /// its serialized data. SessionState prevents repeat processing across domain reloads.
    /// </summary>
    public class AudioMixerPostprocessor : AssetPostprocessor
    {
        private static readonly Type AudioMixerEffectControllerType;
        private static readonly MethodInfo PreallocateGUIDsMethod;
        private const string SessionKeyPrefix = "AssetRipperPatches.AudioMixerPostprocessor.Processed:";

        static AudioMixerPostprocessor()
        {
            Assembly editorAssembly = typeof(AssetPostprocessor).Assembly;
            AudioMixerEffectControllerType = editorAssembly.GetType(
                "UnityEditor.Audio.AudioMixerEffectController", true);
            PreallocateGUIDsMethod = AudioMixerEffectControllerType.GetMethod(
                "PreallocateGUIDs", BindingFlags.Public | BindingFlags.Instance);

            if (PreallocateGUIDsMethod == null)
            {
                Debug.LogError(
                    "AudioMixerEffectController.PreallocateGUIDs() is missing in this Unity version. " +
                    "Audio effect parameter values may use defaults.");
            }
        }

        static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (PreallocateGUIDsMethod == null || importedAssets == null)
                return;

            foreach (string importedAsset in importedAssets)
            {
                if (string.IsNullOrEmpty(importedAsset) ||
                    !importedAsset.EndsWith(".mixer", StringComparison.OrdinalIgnoreCase))
                    continue;

                string sessionKey = SessionKeyPrefix + importedAsset;
                if (SessionState.GetBool(sessionKey, false))
                    continue;

                Object[] assets = AssetDatabase.LoadAllAssetsAtPath(importedAsset);
                if (assets != null)
                {
                    foreach (Object asset in assets)
                    {
                        if (asset == null || asset.GetType() != AudioMixerEffectControllerType)
                            continue;

                        string before = EditorJsonUtility.ToJson(asset);
                        PreallocateGUIDsMethod.Invoke(asset, null);
                        string after = EditorJsonUtility.ToJson(asset);

                        if (!string.Equals(before, after, StringComparison.Ordinal))
                            EditorUtility.SetDirty(asset);
                    }
                }

                // Persist through assembly/domain reloads for this Editor session.
                // If the editor restarts, the serialized before/after comparison makes
                // the operation idempotent and avoids marking unchanged mixers dirty.
                SessionState.SetBool(sessionKey, true);
            }
        }
    }
}
