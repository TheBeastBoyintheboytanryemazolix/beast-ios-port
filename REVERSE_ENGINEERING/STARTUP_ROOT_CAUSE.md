# iOS startup reverse-engineering findings

## Scope

This investigation applies only to `GangBeastsUnityProject/ExportedProject` and the separate iOS build series ending at workflow run `52272386566` (#139). It does not alter the Unity project or the successful build artifacts.

## Confirmed root cause

The managed `Assembly-CSharp.dll` included with the selected export is a placeholder/dummy assembly, not a usable reconstruction of the game's managed logic.

Audit results from the selected DLL:
- 17,278 method definitions.
- 16,634 methods have nonzero body RVAs.
- 13,431 of those bodies (80.7%) are at most two bytes long.

Critical methods are empty/stubbed:
- `GB.Setup.GlobalSceneLoader.Start()` returns null.
- `GB.Setup.GlobalSceneLoader.Awake()` does nothing.
- `GB.Setup.GlobalSceneLoader.<Start>d__55.MoveNext()` returns false in the dummy managed assembly.
- `GB.Setup.GlobalSceneLoader.LoadGlobal()`, `LoadAsyncResources()`, and `LoadMenu()` return null.
- `GB.Data.Loading.AddressableDataCache.LoadData()` does nothing.
- `GB.Data.Loading.AssetsDownloader.Download()` returns null.
- `GB.Setup.StartupLoader.Ready()` returns false.
- `CostumePool.BeginAsyncLoading()` does nothing.

The native IL2CPP decompilation contains implementations for these methods, but the managed DLL in the export does not. Therefore, simply repairing Addressables GUIDs or changing the iOS build workflow cannot restore startup.

## Recovered native behavior

### GlobalSceneLoader startup sequence

The native `Start` coroutine initializes startup state, performs platform/entitlement checks, then advances through global loading, asynchronous resource loading, deferred activators, and menu loading. Menu loading is gated on async resource loaders finishing and other blockers clearing.

`IsWaitingOnAsyncResourceLoading` checks registered `IAsyncResourceLoader` instances and waits while any reports that it has not finished. A replacement that always returns false would bypass required startup work and is not a valid fix.

### AddressableDataCache

Confirmed from native methods:
- `NeedsLoading` is true when `_loadType != ResourceLoadType.None`.
- `StartLoad` records the completion callback, marks the entry started, then starts an Addressables load selected by `ResourceLoadType`: `ScriptableObject` or `GameObject`.
- It stores the resulting `AsyncOperationHandle`, subscribes to completion, and reports progress from the operation handle.
- Completion caches the successful result and calls the registered callback.
- `Unload` releases a valid tracked Addressables operation.
- The cache's load routine tracks pending entries and uses a completion callback to update its loading list/state.

### ResourceCache and ResourceLoader

Native `ResourceCache.LoadData` guards duplicate loads, loads its configured `_assetsCache` reference, and resolves the resulting `IDataCache`. Its indexed/keyed accessors trigger loading when the cache has not yet resolved. `ResourceLoader.Awake` resolves and loads the configured resource cache and participates in the global startup loading chain.

### StartupLoader

Native `StartupLoader.Ready()` is a readiness aggregator, not a constant. The Load path checks six readiness conditions; the Platform path checks four. It updates the loading bar as conditions become ready and accounts for error cases. The dummy implementation's unconditional false prevents startup completion.

## Remaining blockers after managed logic is restored

- The selected export has no `Assets/AddressableAssetsData` directory or `Assets/StreamingAssets/aa` catalog.
- The serialized resource cache assets exist under `Assets/MonoBehaviour` (`UILists`, `DataList`, `BeastList`, `GraphicsList`, `PlatformList`, `SceneList`).
- Two DataList GUID references remain unresolved: CostumeDatabase (`77902706780ff4343b6cc65059ff138a`) and CostumeBundleDatabase (`71e760a77f112e74ba58bcfb623664c0`).
- Costume database loading depends on Addressables labels and asset bundles; fabricating placeholder database assets or marking costume loading complete would conceal, not fix, the missing dependency.

## Reconstruction order

1. AddressableDataCache and its AssetData operation lifecycle.
2. ResourceCache / ResourceLoader.
3. GBConfigResourceLoader.
4. AssetsDownloader.
5. GlobalSceneLoader startup coroutines and registration lifecycle.
6. Costume database / CostumePool and AudioResourceLoader.
7. StartupLoader readiness aggregation.

## Safety of changes

Do not replace async loaders with immediate success, do not fabricate GUID mappings, and do not delete or replace the selected export's Assets, Packages, or ProjectSettings. Keep reconstruction changes on this investigation branch until they compile and can be validated against the Unity 2021.3.45f2 project.
