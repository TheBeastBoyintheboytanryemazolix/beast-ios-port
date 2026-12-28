// Export a focused set of IL2CPP startup methods as Ghidra decompiler C.
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.app.decompiler.DecompileOptions;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressSet;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionIterator;
import ghidra.program.model.listing.FunctionManager;
import ghidra.program.model.symbol.SourceType;
import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.io.PrintWriter;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

public class ExportStartupDecomp extends ghidra.app.script.GhidraScript {
    private boolean wanted(String name) {
        String[] keys = {
            "GlobalSceneLoader.", "MonoSingleton.", "MonoSingleton<", "Global.", "GlobalCamera.", "DontDestroyOnLoad.", "GB.Core.Global.", "GB.Core.GlobalCamera.", "GB.Misc.DontDestroyOnLoad.", "StartupLoader.", "GraphicsManager.", "PersistantButtonController.", "SceneLoader.", "LoadScreenSystem.", "AudioResourceLoader.", "LocalizationLoader.", "UnityInputSystemManager.", "ResourceLoader.", "GlobalManager.", "LoadResourceTask`1.", "LoadResourceTask.", "LoadResourceTask<", "LoadScreenDisplayHandler.", "LoadingScreenArchive.", "GlobalManager.",
            "Resources.", "ResourceCache.", "ResourceObject.", "ResourceLoader.",
            "StringResourceCache.", "AddressableDataCache.", "AssetsDownloader.",
            "AudioResourceLoader.", "AudioLoader.", "SceneLoader.",
            "PersistantButtonController.", "LoadScreenSystem.", "SceneLoadTask.", "SceneData.", "SpawnList.", "WavesData.", "RumbleData.", "FootballData.", "CaptureTheFlagData.", "KingOfTheHillData.", "NetObjectRegistery.", "WavesData.", "RumbleData.", "FootballData.", "CaptureTheFlagData.", "KingOfTheHillData.", "SpawnPatternCarrier.", "SceneAudioConfig.", "GlobalCameraMarker.", "CMOffsets.",
            "LocalizationLoader.", "StringLoader.",
            "CostumePool.", "CostumesAssetBundleLoader.", "CostumeDatabase.",
            "CostumePresetDatabase.", "CostumeObject.",
            "GBConfigResourceLoader.", "GBConfigLoader.",
            "PlatformBootstrapper.", "NetworkBootstrapper.",
            "DeviceBootstrapper.", "CameraBootstrapper.",
            "HostBootstrapper.", "CoreNetBootstrapper.", "SaveLoad.", "SaveDatabase.", "CostumeSaveLoad.", "SystemSaveLoad.", "BasePlatformManager.", "NonePlatformManager.", "PlatformManager.", "LobbyManager.", "GB.Platform.PlatformManager.", "GB.Platform.LobbyManager."
        };
        for (String key : keys) {
            if (name.contains(key)) return true;
        }
        return false;
    }

    private String safeName(String value) {
        return value.replaceAll("[^A-Za-z0-9_]", "_");
    }

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length < 2) {
            printerr("Usage: ExportStartupDecomp.java <startup-method-index.txt> <output.cs>");
            return;
        }

        File indexFile = new File(args[0]);
        File outputFile = new File(args[1]);
        if (!indexFile.isFile()) {
            printerr("Method index not found: " + indexFile);
            return;
        }

        DecompInterface decomp = new DecompInterface();
        decomp.setOptions(new DecompileOptions());
        decomp.toggleCCode(true);
        decomp.toggleSyntaxTree(true);
        if (!decomp.openProgram(currentProgram)) {
            printerr("Decompiler could not open imported IL2CPP program.");
            return;
        }

        Pattern row = Pattern.compile("^0x([0-9A-Fa-f]+)\\s+0x([0-9A-Fa-f]+)\\s+(.+)$");
        int attempted = 0;
        int succeeded = 0;
        int failed = 0;

        try (BufferedReader in = new BufferedReader(new FileReader(indexFile));
             PrintWriter out = new PrintWriter(outputFile, "UTF-8")) {
            out.println("Gang Beasts Android IL2CPP startup-path decompilation");
            out.println("Program: " + currentProgram.getName());
            out.println("Generated from exact Il2CppDumper method RVAs.");
            out.println("Ghidra image base: " + currentProgram.getImageBase());
            out.println();

            String line;
            while ((line = in.readLine()) != null) {
                Matcher match = row.matcher(line.trim());
                if (!match.matches()) continue;
                long offset;
                long stop;
                try {
                    offset = Long.parseUnsignedLong(match.group(1), 16);
                    stop = Long.parseUnsignedLong(match.group(2), 16);
                } catch (NumberFormatException ex) {
                    continue;
                }
                String name = match.group(3);
                if (!wanted(name)) continue;
                if (stop <= offset) {
                    printerr("Invalid method range for " + name);
                    failed++;
                    continue;
                }

                Address entry = currentProgram.getImageBase().add(offset);
                Address end = entry.add(stop - offset - 1);
                AddressSet body = new AddressSet(entry, end);
                FunctionManager manager = currentProgram.getFunctionManager();

                // Replace overlapping auto-analysis functions with the exact
                // method extent reported by Il2CppDumper.
                java.util.Set<Address> overlapping = new java.util.LinkedHashSet<>();
                Function containing = manager.getFunctionContaining(entry);
                if (containing != null) overlapping.add(containing.getEntryPoint());
                FunctionIterator functions = manager.getFunctions(entry, true);
                while (functions.hasNext()) {
                    Function existing = functions.next();
                    if (existing.getEntryPoint().compareTo(end) > 0) break;
                    overlapping.add(existing.getEntryPoint());
                }
                for (Address address : overlapping) manager.removeFunction(address);
                disassemble(entry);
                Function function = manager.createFunction(
                    safeName(name), currentProgram.getGlobalNamespace(), entry, body, SourceType.USER_DEFINED);

                attempted++;
                out.println();
                out.println("/* ============================================================ */");
                out.println("/* " + name + " @ 0x" + Long.toHexString(offset) + " */");
                out.println("/* ============================================================ */");

                if (function == null) {
                    failed++;
                    out.println("/* Ghidra could not establish a function at this RVA. */");
                    continue;
                }

                DecompileResults result = decomp.decompileFunction(function, 120, monitor);
                if (result != null && result.decompileCompleted()
                    && result.getDecompiledFunction() != null) {
                    succeeded++;
                    out.println(result.getDecompiledFunction().getC());
                } else {
                    failed++;
                    out.println("/* Decompilation failed: "
                        + (result == null ? "no result" : result.getErrorMessage()) + " */");
                }
                out.flush();
                monitor.checkCancelled();
            }

            out.println();
            out.println("/* SUMMARY attempted=" + attempted
                + " decompiled=" + succeeded + " failed=" + failed + " */");
        } finally {
            decomp.dispose();
        }

        println("Startup decompilation complete: attempted=" + attempted
            + " decompiled=" + succeeded + " failed=" + failed);
    }
}
