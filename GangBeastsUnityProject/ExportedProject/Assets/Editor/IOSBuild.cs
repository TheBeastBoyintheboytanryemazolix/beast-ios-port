using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Compilation;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using ReflectionAssembly = System.Reflection.Assembly;
using ReflectionBindingFlags = System.Reflection.BindingFlags;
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
        private static object ReadCecilMember(object instance, string name)
        {
            if (instance == null) return null;
            var type = instance.GetType();
            var property = type.GetProperty(name, ReflectionBindingFlags.Public | ReflectionBindingFlags.Instance);
            if (property != null) return property.GetValue(instance, null);
            var field = type.GetField(name, ReflectionBindingFlags.Public | ReflectionBindingFlags.Instance);
            return field == null ? null : field.GetValue(instance);
        }

        private static System.Collections.IEnumerable CecilItems(object instance, string name)
        {
            return ReadCecilMember(instance, name) as System.Collections.IEnumerable;
        }

        private static string CecilName(object instance)
        {
            try
            {
                var value = ReadCecilMember(instance, "FullName");
                return value == null ? instance.GetType().FullName : value.ToString();
            }
            catch
            {
                return instance == null ? "<null>" : instance.GetType().FullName;
            }
        }

        private static void ScanCecilAttributes(object provider, string assemblyPath, string owner, ref int badCount)
        {
            var attributes = CecilItems(provider, "CustomAttributes");
            if (attributes == null) return;
            foreach (var attribute in attributes)
            {
                var attributeName = CecilName(ReadCecilMember(attribute, "AttributeType"));
                try
                {
                    // These lazy Cecil properties force decoding of constructor and
                    // named arguments, which is where UnityLinker currently crashes.
                    ReadCecilMember(attribute, "HasConstructorArguments");
                    var constructorArguments = CecilItems(attribute, "ConstructorArguments");
                    if (constructorArguments != null)
                        foreach (var argument in constructorArguments)
                        {
                            ReadCecilMember(argument, "Type");
                            ReadCecilMember(argument, "Value");
                        }
                    var fields = CecilItems(attribute, "Fields");
                    if (fields != null)
                        foreach (var argument in fields)
                        {
                            ReadCecilMember(argument, "Type");
                            ReadCecilMember(argument, "Argument");
                        }
                    var properties = CecilItems(attribute, "Properties");
                    if (properties != null)
                        foreach (var argument in properties)
                        {
                            ReadCecilMember(argument, "Type");
                            ReadCecilMember(argument, "Argument");
                        }
                }
                catch (Exception exception)
                {
                    badCount++;
                    Debug.LogError("[GangBeasts CI][BAD CUSTOM ATTRIBUTE] assembly=" + assemblyPath +
                                   "; owner=" + owner + "; attribute=" + attributeName +
                                   "; exception=" + exception);
                }
            }
        }

        private static void ScanCecilType(object typeDefinition, string assemblyPath, ref int badCount)
        {
            ScanCecilAttributes(typeDefinition, assemblyPath, CecilName(typeDefinition), ref badCount);
            string[] members = { "Fields", "Properties", "Events", "Methods", "GenericParameters", "NestedTypes" };
            foreach (var memberName in members)
            {
                var items = CecilItems(typeDefinition, memberName);
                if (items == null) continue;
                foreach (var item in items)
                {
                    ScanCecilAttributes(item, assemblyPath, CecilName(item), ref badCount);
                    if (memberName == "Methods")
                    {
                        var parameters = CecilItems(item, "Parameters");
                        if (parameters != null)
                            foreach (var parameter in parameters)
                                ScanCecilAttributes(parameter, assemblyPath, CecilName(parameter), ref badCount);
                        var returnType = ReadCecilMember(item, "MethodReturnType");
                        ScanCecilAttributes(returnType, assemblyPath, CecilName(item) + " return", ref badCount);
                    }
                    if (memberName == "NestedTypes")
                        ScanCecilType(item, assemblyPath, ref badCount);
                }
            }
        }

        private static void DiagnoseUnityLinkerCustomAttributes()
        {
            try
            {
                var projectRoot = Directory.GetParent(Application.dataPath).FullName;
                var managedDirectory = Path.Combine(projectRoot, "Temp", "StagingArea", "Data", "Managed");
                Debug.Log("[GangBeasts CI] Linker metadata diagnostic directory: " + managedDirectory);
                if (!Directory.Exists(managedDirectory))
                {
                    Debug.LogWarning("[GangBeasts CI] Linker staging directory is absent; cannot scan managed attributes.");
                    return;
                }

                var deployDirectory = "/opt/unity/Editor/Data/il2cpp/build/deploy";
                var cecilPath = Directory.Exists(deployDirectory)
                    ? Directory.GetFiles(deployDirectory, "Mono.Cecil.dll", SearchOption.AllDirectories).FirstOrDefault()
                    : null;
                if (string.IsNullOrEmpty(cecilPath))
                {
                    Debug.LogWarning("[GangBeasts CI] Mono.Cecil.dll was not found under " + deployDirectory);
                    return;
                }

                Debug.Log("[GangBeasts CI] Loading linker Cecil: " + cecilPath);
                var cecilAssembly = ReflectionAssembly.LoadFrom(cecilPath);
                var assemblyDefinitionType = cecilAssembly.GetType("Mono.Cecil.AssemblyDefinition", true);
                var readAssembly = assemblyDefinitionType.GetMethod(
                    "ReadAssembly", ReflectionBindingFlags.Public | ReflectionBindingFlags.Static, null, new[] { typeof(string) }, null);
                if (readAssembly == null)
                {
                    Debug.LogWarning("[GangBeasts CI] Mono.Cecil AssemblyDefinition.ReadAssembly(string) was not found.");
                    return;
                }

                var dlls = Directory.GetFiles(managedDirectory, "*.dll", SearchOption.TopDirectoryOnly);
                var scanned = 0;
                var badCount = 0;
                foreach (var dll in dlls.OrderBy(value => value, StringComparer.OrdinalIgnoreCase))
                {
                    object definition = null;
                    try
                    {
                        definition = readAssembly.Invoke(null, new object[] { dll });
                        var module = ReadCecilMember(definition, "MainModule");
                        ScanCecilAttributes(module, dll, "<module>", ref badCount);
                        var types = CecilItems(module, "Types");
                        if (types != null)
                            foreach (var type in types)
                                ScanCecilType(type, dll, ref badCount);
                        scanned++;
                    }
                    catch (Exception exception)
                    {
                        Debug.LogWarning("[GangBeasts CI][ASSEMBLY SCAN ERROR] " + dll + ": " + exception);
                    }
                    finally
                    {
                        var disposable = definition as IDisposable;
                        if (disposable != null) disposable.Dispose();
                    }
                }
                Debug.Log("[GangBeasts CI] UnityLinker custom-attribute scan complete: assemblies=" +
                          scanned + "; malformed attributes=" + badCount);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[GangBeasts CI] Custom-attribute diagnostic itself failed: " + exception);
            }
        }

        private static readonly Regex ScriptReferenceGuid =
            new Regex(@"m_Script:\s*\{[^}]*guid:\s*([0-9a-fA-F]{32})", RegexOptions.Compiled);

        private static readonly Regex AssetReferenceGuid =
            new Regex(@"m_AssetGUID:\s*([0-9a-fA-F]{32})", RegexOptions.Compiled);

        private static void ValidateCriticalScriptReferences()
        {
            // Follow the boot/global/core-cache reference graph. This validates
            // the actual scripts used before the menu, including UI prefabs,
            // rather than treating a successful C# compile as proof that every
            // serialized MonoBehaviour can be resolved at runtime.
            var pending = new Queue<string>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var missing = new List<string>();
            string[] roots =
            {
                "Assets/Stages/_Setup/_bootScene.unity",
                "Assets/Stages/_Menu/Menu Alley/Menu.unity",
                "Assets/GameObject/Global.prefab",
                "Assets/GameObject/GlobalManager.prefab",
                "Assets/MonoBehaviour/UILists.asset",
                "Assets/MonoBehaviour/DataList.asset",
                "Assets/MonoBehaviour/BeastList.asset",
                "Assets/MonoBehaviour/GraphicsList.asset",
                "Assets/MonoBehaviour/PlatformList.asset"
            };

            foreach (string root in roots)
            {
                if (!File.Exists(Path.Combine(Application.dataPath, root.Substring("Assets/".Length))))
                {
                    throw new InvalidOperationException(
                        "[GangBeasts CI] Required startup script-audit root is missing: " + root);
                }
                pending.Enqueue(root);
            }

            int checkedAssets = 0;
            int checkedScripts = 0;
            while (pending.Count > 0)
            {
                string assetPath = pending.Dequeue();
                if (!visited.Add(assetPath)) continue;

                string absolutePath = Path.Combine(
                    Directory.GetParent(Application.dataPath).FullName,
                    assetPath.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(absolutePath)) continue;

                string extension = Path.GetExtension(assetPath);
                if (!string.Equals(extension, ".unity", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(extension, ".prefab", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(extension, ".asset", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string yaml;
                try
                {
                    yaml = File.ReadAllText(absolutePath);
                }
                catch (Exception exception)
                {
                    throw new InvalidOperationException(
                        "[GangBeasts CI] Could not audit startup asset " + assetPath, exception);
                }
                checkedAssets++;

                MatchCollection scriptMatches = ScriptReferenceGuid.Matches(yaml);
                foreach (Match match in scriptMatches)
                {
                    string guid = match.Groups[1].Value.ToLowerInvariant();
                    if (guid == "00000000000000000000000000000000") continue;
                    checkedScripts++;
                    string scriptPath = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(scriptPath))
                    {
                        missing.Add(assetPath + " -> missing script GUID " + guid);
                    }
                }

                MatchCollection assetMatches = AssetReferenceGuid.Matches(yaml);
                foreach (Match match in assetMatches)
                {
                    string guid = match.Groups[1].Value.ToLowerInvariant();
                    string referencedPath = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(referencedPath)) continue;
                    if (referencedPath.StartsWith("Assets/", StringComparison.Ordinal) &&
                        (referencedPath.EndsWith(".asset", StringComparison.OrdinalIgnoreCase) ||
                         referencedPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) ||
                         referencedPath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase)))
                    {
                        pending.Enqueue(referencedPath);
                    }
                }
            }

            Debug.Log(
                "[GangBeasts CI] Startup script-reference audit: assets=" + checkedAssets +
                "; MonoBehaviour script references=" + checkedScripts +
                "; unresolved=" + missing.Count);

            foreach (string item in missing.Distinct())
            {
                Debug.LogError("[GangBeasts CI][MISSING STARTUP SCRIPT] " + item);
            }

            if (missing.Count > 0)
            {
                throw new InvalidOperationException(
                    "Startup dependency graph contains " + missing.Count +
                    " unresolved MonoBehaviour script references. Refusing to export a broken iOS player.");
            }
        }

        private static void DisableBrokenSsaoForIosBuild()
        {
            // The recovered URP renderer feature emits invalid pass-index errors
            // on Metal at boot. Disable only that optional effect for this iOS
            // export; leave the recovered renderer and all other features intact.
            int rendererCount = 0;
            int ssaoCount = 0;
            string[] guids = AssetDatabase.FindAssets("t:UniversalRendererData");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                ScriptableObject rendererData = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                if (rendererData == null) continue;

                var type = rendererData.GetType();
                object featureCollection = null;
                var property = type.GetProperty("rendererFeatures",
                    ReflectionBindingFlags.Public | ReflectionBindingFlags.NonPublic | ReflectionBindingFlags.Instance);
                if (property != null) featureCollection = property.GetValue(rendererData, null);
                if (featureCollection == null)
                {
                    var field = type.GetField("m_RendererFeatures",
                        ReflectionBindingFlags.Public | ReflectionBindingFlags.NonPublic | ReflectionBindingFlags.Instance);
                    if (field != null) featureCollection = field.GetValue(rendererData);
                }

                var features = featureCollection as System.Collections.IEnumerable;
                if (features == null) continue;
                rendererCount++;
                foreach (object feature in features)
                {
                    if (feature == null || feature.GetType().Name != "ScreenSpaceAmbientOcclusion") continue;
                    var setActive = feature.GetType().GetMethod("SetActive",
                        ReflectionBindingFlags.Public | ReflectionBindingFlags.NonPublic | ReflectionBindingFlags.Instance,
                        null, new[] { typeof(bool) }, null);
                    if (setActive != null)
                    {
                        setActive.Invoke(feature, new object[] { false });
                        EditorUtility.SetDirty((UnityEngine.Object)feature);
                        EditorUtility.SetDirty(rendererData);
                        ssaoCount++;
                        Debug.Log("[GangBeasts CI] Disabled broken SSAO renderer feature in " + path);
                    }
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[GangBeasts CI] iOS SSAO compatibility pass: renderers=" +
                      rendererCount + "; disabled features=" + ssaoCount);
        }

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

                // Dedicated Server optimizations is not exposed by PlayerSettings
                // in Unity 2021.3. Use reflection so this build script remains
                // compatible with the selected editor version.
                var dedicatedServerProperty = typeof(PlayerSettings).GetProperty(
                    "dedicatedServerOptimizations", ReflectionBindingFlags.Public | ReflectionBindingFlags.Static);
                var dedicatedServerField = typeof(PlayerSettings).GetField(
                    "dedicatedServerOptimizations", ReflectionBindingFlags.Public | ReflectionBindingFlags.Static);
                if (dedicatedServerProperty != null && dedicatedServerProperty.CanWrite)
                    dedicatedServerProperty.SetValue(null, false);
                else if (dedicatedServerField != null && dedicatedServerField.FieldType == typeof(bool))
                    dedicatedServerField.SetValue(null, false);
                var dedicatedServerValue = dedicatedServerProperty != null
                    ? dedicatedServerProperty.GetValue(null)
                    : dedicatedServerField != null ? dedicatedServerField.GetValue(null) : null;

                // Do not inject internal IL2CPP command-line switches here. Unity's
                // SetAdditionalIl2CppArgs API is intended for C++ compiler arguments;
                // overriding --entry-assembly-name bypasses Unity's assembly selection.
                PlayerSettings.SetAdditionalIl2CppArgs(string.Empty);
                Debug.Log("[GangBeasts CI] Dedicated Server optimizations: " +
                          (dedicatedServerValue == null ? "not exposed by Unity 2021.3; skipped" : dedicatedServerValue.ToString()));
                Debug.Log("[GangBeasts CI] Additional IL2CPP arguments cleared: " +
                          string.IsNullOrEmpty(PlayerSettings.GetAdditionalIl2CppArgs()));
                Debug.Log("[GangBeasts CI] PlayerSettings additional IL2CPP args: " +
                          (PlayerSettings.GetAdditionalIl2CppArgs() ?? "<null>"));
                Debug.Log("[GangBeasts CI] IL2CPP_ADDITIONAL_ARGS environment: " +
                          (Environment.GetEnvironmentVariable("IL2CPP_ADDITIONAL_ARGS") ?? "<unset>"));
                try
                {
                    var getSwitch = typeof(Debug).GetMethod("GetDiagnosticSwitch",
                        ReflectionBindingFlags.Public | ReflectionBindingFlags.Static, null, new[] { typeof(string) }, null);
                    var diagnosticSwitch = getSwitch == null ? null : getSwitch.Invoke(null, new object[] { "VMIl2CppAdditionalArgs" });
                    object diagnosticValue = null;
                    if (diagnosticSwitch != null)
                    {
                        var switchType = diagnosticSwitch.GetType();
                        var valueProperty = switchType.GetProperty("value", ReflectionBindingFlags.Public | ReflectionBindingFlags.Instance);
                        var valueField = switchType.GetField("value", ReflectionBindingFlags.Public | ReflectionBindingFlags.Instance);
                        diagnosticValue = valueProperty != null ? valueProperty.GetValue(diagnosticSwitch) :
                            valueField != null ? valueField.GetValue(diagnosticSwitch) : diagnosticSwitch;
                    }
                    Debug.Log("[GangBeasts CI] VMIl2CppAdditionalArgs diagnostic switch: " +
                              (diagnosticValue == null ? "<unavailable>" : diagnosticValue.ToString()));
                }
                catch (Exception diagnosticException)
                {
                    Debug.LogWarning("[GangBeasts CI] Could not read VMIl2CppAdditionalArgs diagnostic switch: " +
                                     diagnosticException.GetType().Name + ": " + diagnosticException.Message);
                }

                var playerAssemblies = CompilationPipeline.GetAssemblies(AssembliesType.Player);
                Debug.Log("[GangBeasts CI] CompilationPipeline player assemblies: " + playerAssemblies.Length);
                foreach (var assembly in playerAssemblies.OrderBy(item => item.name))
                {
                    Debug.Log("[GangBeasts CI] Player assembly: " + assembly.name +
                              "; output=" + assembly.outputPath +
                              "; flags=" + assembly.flags +
                              "; source files=" + assembly.sourceFiles.Length);
                    if (File.Exists(assembly.outputPath))
                    {
                        try
                        {
                            var identity = System.Reflection.AssemblyName.GetAssemblyName(assembly.outputPath);
                            Debug.Log("[GangBeasts CI] Managed identity: " + identity.FullName +
                                      "; file=" + assembly.outputPath);
                        }
                        catch (Exception identityException)
                        {
                            Debug.LogWarning("[GangBeasts CI] Could not read managed identity for " +
                                             assembly.outputPath + ": " + identityException.Message);
                        }
                    }
                }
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

                Debug.Log("[GangBeasts CI] Repairing recovered URP VolumeProfile and VolumeComponent script references.");
                AddressablesRecoveryBuild.RepairUrpVolumeScriptReferences();
                Debug.Log("[GangBeasts CI] Repairing recovered UnityEngine.UI script references.");
                AddressablesRecoveryBuild.RepairUguiScriptReferences();
                Debug.Log("[GangBeasts CI] Repairing recovered TextMesh Pro script references.");
                AddressablesRecoveryBuild.RepairTmpScriptReferences();

                Debug.Log("[GangBeasts CI] Validating serialized startup MonoBehaviour references.");
                ValidateCriticalScriptReferences();

                Debug.Log("[GangBeasts CI] Rebuilding recovered Addressables catalog and content bundles.");
                AddressablesRecoveryBuild.Build();
                DisableBrokenSsaoForIosBuild();

                BuildReport report = BuildPipeline.BuildPlayer(options);
                if (report == null || report.summary.result != BuildResult.Succeeded)
                {
                    var result = report == null ? "no BuildReport returned" : report.summary.result.ToString();
                    throw new InvalidOperationException("Unity iOS Xcode export failed: " + result);
                }

                var addressablesCatalogs = Directory.GetFiles(outputPath, "catalog*.json", SearchOption.AllDirectories);
                var addressablesBundles = Directory.GetFiles(outputPath, "*.bundle", SearchOption.AllDirectories);
                if (addressablesCatalogs.Length == 0 || addressablesBundles.Length == 0)
                {
                    throw new InvalidOperationException(
                        "iOS export is missing embedded Addressables content. Catalogs=" +
                        addressablesCatalogs.Length + "; bundles=" + addressablesBundles.Length);
                }
                Debug.Log("[GangBeasts CI] Embedded Addressables content verified: " +
                          addressablesCatalogs.Length + " catalog(s), " +
                          addressablesBundles.Length + " bundle(s).");

                Debug.Log("[GangBeasts CI] iOS Xcode project exported successfully. Size: " +
                          report.summary.totalSize + " bytes; duration: " + report.summary.totalTime);

                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                DiagnoseUnityLinkerCustomAttributes();
                EditorApplication.Exit(1);
            }
        }
    }

    /// <summary>
    /// Exposes the app's Documents directory through iOS file sharing so the
    /// persistent startup log can be retrieved from Files/Finder after a test.
    /// </summary>
    public sealed class GangBeastsStartupLogFileSharing
    {
        [PostProcessBuild(1000)]
        public static void EnableStartupLogRetrieval(BuildTarget target, string buildPath)
        {
            if (target != BuildTarget.iOS) return;

            var plistPath = Path.Combine(buildPath, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetBoolean("UIFileSharingEnabled", true);
            plist.root.SetBoolean("LSSupportsOpeningDocumentsInPlace", true);
            plist.WriteToFile(plistPath);
            Debug.Log("[GangBeasts CI] Enabled iOS Documents file sharing for gangbeasts-startup.log.");
        }
    }

}
