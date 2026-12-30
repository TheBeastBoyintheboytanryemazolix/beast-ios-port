using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Costumes;
using GB.Setup;
using GB.Core.Bootstrappers;
using CS.CorePlatform;

public class StartupLoader : MonoBehaviour
{

	[Serializable]
	public class StringEvent : UnityEvent
	{
	}

	private enum LoadType
	{
		Platform = 0,
		Load = 1
	}

	[SerializeField]
	public StringEvent PassedEvent;

	[SerializeField]
	public StringEvent DemoEvent;

	[SerializeField]
	private Slider _loadBar;

	private Coroutine _checkerLooper;

	[SerializeField]
	private LoadType _loadType;

	[SerializeField]
	private bool _loadDataOnEnable;

	private bool _loadedSaveData;

	private bool _passed;

	[SerializeField]
	private bool _runOnLobbySetup;

	private void OnEnable()
		{
			StartupDiagnostics.Log("StartupLoader.OnEnable instance=" + GetInstanceID() +
				"; scene=" + gameObject.scene.path + "; object=" + gameObject.name +
				"; loadType=" + _loadType + "; loadDataOnEnable=" + _loadDataOnEnable +
				"; runOnLobbySetup=" + _runOnLobbySetup + "; PassedEventNull=" + (PassedEvent == null) +
				"; persistentListeners=" + (PassedEvent == null ? 0 : PassedEvent.GetPersistentEventCount()));
			_passed = false;
			if (_loadDataOnEnable && SaveLoad.I != null && !SaveLoad.I.HasLoaded)
				SaveLoad.I.Load();

			SaveLoad.OnLoadComplete += CheckReady;
			CostumePool.OnPoolLoaded += CheckReady;
			GlobalSceneLoader.OnStoppedBeforeMenu += CheckReady;

			StartupDiagnostics.Log("StartupLoader subscriptions installed; SaveLoad=" + (SaveLoad.I != null) +
				"; CostumePool=" + (CostumePool.I != null) + "; PlatformBootstrapper.IsReady=" + PlatformBootstrapper.IsReady);
			CheckReady();
			if (!_passed)
			{
				StartupDiagnostics.Log("StartupLoader starting ReadyChecker; readiness has not passed.");
				_checkerLooper = StartCoroutine(ReadyChecker());
			}
			else StartupDiagnostics.Log("StartupLoader passed readiness during OnEnable.");
		}

	private void GotEntitlement(bool effect)
		{

			CheckReady();
		}

	private void OnDisable()
		{
			StartupDiagnostics.Log("StartupLoader.OnDisable instance=" + GetInstanceID() +
				"; object=" + gameObject.name + "; passed=" + _passed);
			SaveLoad.OnLoadComplete -= CheckReady;
			CostumePool.OnPoolLoaded -= CheckReady;
			GlobalSceneLoader.OnStoppedBeforeMenu -= CheckReady;
			if (_checkerLooper != null)
			{
				StopCoroutine(_checkerLooper);
				_checkerLooper = null;
			}
		}

	private IEnumerator ReadyChecker()
		{

			StartupDiagnostics.Log("ReadyChecker entered for " + gameObject.name);
			while (!_passed)
			{
				CheckReady();
				if (!_passed) yield return new WaitForSeconds(1f);
			}
		}

	private bool Ready()
	{
		// The boot-scene GlobalSceneLoader is destroyed when LoadMenu switches
		// to the menu scene. Do not use its Instance as a menu readiness gate.
		BasePlatformManager manager = BasePlatformManager.Instance;
		bool platformReady = PlatformBootstrapper.IsReady;
		bool managerReady = manager != null;
		bool entitlementChecked = managerReady && BasePlatformManager.EntitlementChecked;
		bool entitlementReady = managerReady && BasePlatformManager.HasEntitlement;
		bool saveReady = false;
		bool costumesReady = false;
		bool storageReady = false;

		int readyCount = 0;
		int total;

		if (_loadType == LoadType.Load)
		{
			SaveLoad save = SaveLoad.I;
			CostumePool pool = CostumePool.I;
			saveReady = save != null && save.HasLoaded;
			costumesReady = pool != null && !pool.IsLoading;
			storageReady = managerReady && !manager.IsLocalLoading && !manager.IsLoadBlocked;

			if (platformReady) readyCount++;
			if (managerReady) readyCount++;
			if (saveReady) readyCount++;
			if (costumesReady) readyCount++;
			if (storageReady) readyCount++;
			if (entitlementChecked && entitlementReady) readyCount++;
			total = 6;
		}
		else
		{
			if (platformReady) readyCount++;
			if (managerReady) readyCount++;
			if (entitlementChecked) readyCount++;
			if (entitlementReady) readyCount++;
			total = 4;
		}

		if (_loadBar != null)
			_loadBar.value = Mathf.Clamp01((float)readyCount / total);

		_loadedSaveData = _loadType == LoadType.Load && SaveLoad.I != null && SaveLoad.I.HasLoaded;
		StartupDiagnostics.LogReadiness(gameObject.name + "#" + GetInstanceID(),
			"loadType=" + _loadType + "; platformReady=" + platformReady +
			"; managerReady=" + managerReady + "; entitlementChecked=" + entitlementChecked +
			"; entitlementReady=" + entitlementReady + "; saveReady=" + saveReady +
			"; costumesReady=" + costumesReady + "; storageReady=" + storageReady +
			"; saveLoaded=" + _loadedSaveData + "; ready=" + readyCount + "/" + total +
			"; managerLocalLoading=" + (managerReady && manager.IsLocalLoading) +
			"; managerLoadBlocked=" + (managerReady && manager.IsLoadBlocked));
		return readyCount == total;
	}

	public void CheckReady()
		{

			if (_passed) return;
			bool ready = Ready();
			if (!ready) return;
			StartupDiagnostics.Log("CheckReady PASSED for " + gameObject.name + "#" + GetInstanceID());
			_passed = true;
			if (_checkerLooper != null)
			{
				StopCoroutine(_checkerLooper);
				_checkerLooper = null;
			}
			StartupEvent();
		}

	private void StartGame()
	{
	}

	private void StartupEvent()
	{
		StartupDiagnostics.Log("StartupEvent invoked for " + gameObject.name +
			"; PassedEventNull=" + (PassedEvent == null) +
			"; persistentListeners=" + (PassedEvent == null ? 0 : PassedEvent.GetPersistentEventCount()));
		if (PassedEvent != null)
		{
			for (int i = 0; i < PassedEvent.GetPersistentEventCount(); i++)
			{
				UnityEngine.Object target = PassedEvent.GetPersistentTarget(i);
				Component targetComponent = target as Component;
				GameObject targetObject = target as GameObject;
				StartupDiagnostics.Log("PassedEvent listener[" + i + "] target=" +
					(target == null ? "<null>" : target.GetType().FullName + ":" + target.name) +
					"; method=" + PassedEvent.GetPersistentMethodName(i) +
					"; active=" + (targetComponent != null ? targetComponent.gameObject.activeInHierarchy :
					(targetObject != null ? targetObject.activeInHierarchy : true)));
			}
		}
		if (PassedEvent == null)
		{
			StartupDiagnostics.Log("WARNING: PassedEvent is null for " + gameObject.name);
			return;
		}
		try
		{
			PassedEvent.Invoke();
			StartupDiagnostics.Log("PassedEvent.Invoke completed for " + gameObject.name);
		}
		catch (Exception exception)
		{
			StartupDiagnostics.Log("PassedEvent.Invoke EXCEPTION: " + exception);
			throw;
		}
	}

	private void PS4OldSaveLayoutChange(string[] obj)
	{
	}
}


/// <summary>
/// Writes startup diagnostics to Unity's player log and to a persistent file.
/// On iOS, Application.persistentDataPath is the app's Documents directory.
/// </summary>
internal static class StartupDiagnostics
{
	private const string Prefix = "[GB-STARTUP]";
	private static readonly object FileLock = new object();
	private static bool _installed;
	private static string _logPath;
	private static float _lastHeartbeat;
	private static float _lastReadinessTime;
	private static string _lastReadiness;
	private static int _unityLogCount;
	private static int _errorCount;
	private static int _warningCount;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Install()
	{
		if (_installed) return;
		_installed = true;
		try
		{
			_logPath = Path.Combine(Application.persistentDataPath, "gangbeasts-startup.log");
			Application.logMessageReceivedThreaded += OnUnityLog;
			SceneManager.sceneLoaded += OnSceneLoaded;
			SceneManager.sceneUnloaded += OnSceneUnloaded;
			SceneManager.activeSceneChanged += OnActiveSceneChanged;
			Application.lowMemory += OnLowMemory;
			Application.quitting += OnQuitting;

			GameObject host = new GameObject("GangBeastsRuntimeDiagnostics");
			UnityEngine.Object.DontDestroyOnLoad(host);
			host.hideFlags = HideFlags.HideInHierarchy;
			host.AddComponent<GangBeastsRuntimeDiagnosticsHost>();

			Log("Diagnostics installed; path=" + _logPath);
			Log("Unity=" + Application.unityVersion + "; appVersion=" + Application.version +
				"; platform=" + Application.platform + "; device=" + SystemInfo.deviceModel +
				"; os=" + SystemInfo.operatingSystem + "; graphics=" + SystemInfo.graphicsDeviceType +
				"; graphicsDevice=" + SystemInfo.graphicsDeviceName);
			Log("persistentDataPath=" + Application.persistentDataPath +
				"; streamingAssetsPath=" + Application.streamingAssetsPath +
				"; dataPath=" + Application.dataPath);
			Log("SYSTEM memorySizeMB=" + SystemInfo.systemMemorySize +
				"; graphicsMemoryMB=" + SystemInfo.graphicsMemorySize +
				"; processor=" + SystemInfo.processorType +
				"; processorCount=" + SystemInfo.processorCount +
				"; operatingSystemFamily=" + SystemInfo.operatingSystemFamily);
			LogLoadedScenes("runtime initialization");
		}
		catch (Exception exception)
		{
			Debug.LogError(Prefix + " Could not install diagnostics: " + exception);
		}
	}

	internal static void Log(string message)
	{
		string line = DateTime.UtcNow.ToString("o") + " " + Prefix + " " + message;
		WriteLine(line);
		Debug.Log(Prefix + " " + message);
	}

	internal static void LogReadiness(string source, string state)
	{
		string value = source + " " + state;
		float now = Time.unscaledTime;
		if (value == _lastReadiness && now - _lastReadinessTime < 10f) return;
		_lastReadiness = value;
		_lastReadinessTime = now;
		Log("READINESS " + value);
	}

	internal static void Heartbeat(string reason)
	{
		Scene active = SceneManager.GetActiveScene();
		long allocated = 0;
		long reserved = 0;
		long unused = 0;
		try
		{
			allocated = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
			reserved = UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong();
			unused = UnityEngine.Profiling.Profiler.GetTotalUnusedReservedMemoryLong();
		}
		catch { }
		Log("HEARTBEAT reason=" + reason +
			"; realtime=" + Time.realtimeSinceStartup.ToString("F1") +
			"; frame=" + Time.frameCount +
			"; timeScale=" + Time.timeScale +
			"; activeScene=" + active.name + "; scenePath=" + active.path +
			"; loadedSceneCount=" + SceneManager.sceneCount +
			"; appPaused=" + (Application.isMobilePlatform ? "mobile" : "no") +
			"; memoryAllocated=" + allocated +
			"; memoryReserved=" + reserved +
			"; memoryUnusedReserved=" + unused +
			"; unityLogs=" + _unityLogCount +
			"; warnings=" + _warningCount + "; errors=" + _errorCount);
		LogLoadedScenes("heartbeat");
	}

	private static void LogLoadedScenes(string reason)
	{
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene scene = SceneManager.GetSceneAt(i);
			if (!scene.IsValid()) continue;
			GameObject[] roots = scene.GetRootGameObjects();
			Log("SCENE STATE reason=" + reason + "; index=" + i +
				"; name=" + scene.name + "; path=" + scene.path +
				"; loaded=" + scene.isLoaded + "; roots=" + roots.Length);
			foreach (GameObject root in roots)
			{
				if (root == null) continue;
				Component[] components = root.GetComponents<Component>();
				string componentNames = string.Join(",", Array.ConvertAll(components,
					component => component == null ? "<MissingScript>" : component.GetType().FullName));
				Log("SCENE ROOT name=" + root.name + "; active=" + root.activeInHierarchy +
					"; layer=" + root.layer + "; children=" + root.transform.childCount +
					"; components=" + componentNames);
			}
		}
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Log("SCENE LOADED name=" + scene.name + "; path=" + scene.path +
			"; mode=" + mode + "; buildIndex=" + scene.buildIndex +
			"; activeScene=" + SceneManager.GetActiveScene().name);
		LogLoadedScenes("scene loaded " + scene.name);
	}

	private static void OnSceneUnloaded(Scene scene)
	{
		Log("SCENE UNLOADED name=" + scene.name + "; path=" + scene.path +
			"; activeScene=" + SceneManager.GetActiveScene().name);
	}

	private static void OnActiveSceneChanged(Scene previous, Scene next)
	{
		Log("ACTIVE SCENE CHANGED from=" + previous.name + " (" + previous.path +
			") to=" + next.name + " (" + next.path + ")");
	}

	private static void OnLowMemory()
	{
		Log("LOW MEMORY notification received by Unity.");
		Heartbeat("low-memory");
	}

	private static void OnQuitting()
	{
		Log("APPLICATION QUITTING");
	}

	private static void OnUnityLog(string condition, string stackTrace, LogType type)
	{
		// StartupDiagnostics.Log already wrote its own line before calling Debug.Log.
		// Skip that echo, but persist every other Unity log from every subsystem.
		if (!string.IsNullOrEmpty(condition) && condition.StartsWith(Prefix, StringComparison.Ordinal))
			return;
		System.Threading.Interlocked.Increment(ref _unityLogCount);
		if (type == LogType.Warning) System.Threading.Interlocked.Increment(ref _warningCount);
		if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
			System.Threading.Interlocked.Increment(ref _errorCount);
		string line = DateTime.UtcNow.ToString("o") + " " + Prefix +
			" UNITY_" + type + " " + condition;
		if (!string.IsNullOrEmpty(stackTrace))
			line += Environment.NewLine + stackTrace;
		WriteLine(line);
	}

	private static void WriteLine(string line)
	{
		try
		{
			if (string.IsNullOrEmpty(_logPath))
				_logPath = Path.Combine(Application.persistentDataPath, "gangbeasts-startup.log");
			lock (FileLock)
			{
				File.AppendAllText(_logPath, line + Environment.NewLine);
			}
		}
		catch (Exception exception)
		{
			System.Diagnostics.Trace.WriteLine(Prefix + " log-file write failed: " + exception);
		}
	}
}

internal sealed class GangBeastsRuntimeDiagnosticsHost : MonoBehaviour
{
	private float _nextHeartbeat;
	private int _lastFrame;

	private void Awake()
	{
		StartupDiagnostics.Log("DIAGNOSTICS HOST Awake; instance=" + GetInstanceID());
		_nextHeartbeat = Time.realtimeSinceStartup + 5f;
	}

	private void Start()
	{
		StartupDiagnostics.Log("DIAGNOSTICS HOST Start");
		StartupDiagnostics.Heartbeat("first-start");
	}

	private void Update()
	{
		_lastFrame = Time.frameCount;
		if (Time.realtimeSinceStartup < _nextHeartbeat) return;
		_nextHeartbeat = Time.realtimeSinceStartup + 10f;
		StartupDiagnostics.Heartbeat("update");
	}

	private void OnApplicationPause(bool paused)
	{
		StartupDiagnostics.Log("APPLICATION PAUSE paused=" + paused +
			"; frame=" + _lastFrame + "; realtime=" + Time.realtimeSinceStartup);
		StartupDiagnostics.Heartbeat(paused ? "pause" : "resume");
	}

	private void OnApplicationFocus(bool focused)
	{
		StartupDiagnostics.Log("APPLICATION FOCUS focused=" + focused +
			"; frame=" + _lastFrame + "; realtime=" + Time.realtimeSinceStartup);
	}

	private void OnDestroy()
	{
		StartupDiagnostics.Log("DIAGNOSTICS HOST OnDestroy; frame=" + _lastFrame);
	}
}
