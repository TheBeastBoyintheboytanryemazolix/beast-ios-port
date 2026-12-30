using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.Runtime.CompilerServices;
using GB.Config;
using GB.Core.Bootstrappers;
using GB.Core.Loading;
using GB.Data.Loading;
using GB.UI.Utils;
using GB.View.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace GB.Setup
{
	public class GlobalSceneLoader : MonoBehaviour
	{
		[Serializable]
		private struct LogoSplash
		{
			public float fadeInTime;

			public Texture2D logoImage;

			public float showTime;

			public float fadeOutTime;

			public float fadeScale;

			public LogoSplash(Texture2D _logo, float _fadeIn, float _fadeOut, float _show, float _fadeScale)
			{
				fadeInTime = _fadeIn;
				logoImage = _logo;
				showTime = _show;
				fadeOutTime = _fadeOut;
				fadeScale = _fadeScale;
			}
		}

		public delegate bool ScreenWaitingCheckDelegate();

		[CompilerGenerated]
		private sealed class _003CLoadGlobal_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			private AsyncOperationHandle<GameObject> _003CglobalCreator_003E5__2;

			private int _003Ci_003E5__3;

			private IDeferredActivator _003Cactivator_003E5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CLoadGlobal_003Ed__48(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CLoadAsyncResources_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			private int _003Ci_003E5__2;

			private IPostAsyncLoadingActivator _003Cactivator_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CLoadAsyncResources_003Ed__49(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CLoadMenu_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CLoadMenu_003Ed__50(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CFadeLoading_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			private float _003Ctime_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CFadeLoading_003Ed__51(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDisplaySplashScreen_003Ed__52 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			public int splash;

			public ScreenWaitingCheckDelegate isWaitingCheck;

			private float _003Ctime_003E5__2;

			private float _003CchangeSize_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDisplaySplashScreen_003Ed__52(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			private int _003Ci_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CStart_003Ed__55(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static GlobalSceneLoader Instance;

		public static readonly string BOOT_LOAD_SCENE;

		public static readonly string GLOBAL_LOAD_SCENE;

		public static readonly bool LocalAssets;

		[SerializeField]
		private AssetReference _globalAssetRef;

		[SerializeField]
		private GBConfigData _config;

		[SerializeField]
		private List<ResourceCache> _resourceList;

		[SerializeField]
		private ResourceCache _debugResources;

		[SerializeField]
		private List<ResourceObject> _resourceItemsList;

		[SerializeField]
		private List<LogoSplash> _logos;

		[SerializeField]
		private RawImage _logoImage;

		[SerializeField]
		private float _loadFadeTime;

		[SerializeField]
		private GameObject _loadingScreen;

		[SerializeField]
		private CanvasGroup _loadCanvas;

		[SerializeField]
		private UIController _loadingUI;

		[SerializeField]
		private GameObject _bootCameraHelper;

		[SerializeField]
		private LoadingBar _loadBar;

		private AsyncOperation globalLoader;

		// Keep the Addressables asset handle alive for the manually instantiated persistent Global object.
		private static AsyncOperationHandle<GameObject> s_GlobalPrefabLoadHandle;

		private SceneLoadTask menuLoader;

		private bool _skipping;

		private bool _startResourcesLoaded;

		private NetworkBootstrapper _networkSetup;

		private List<IDeferredActivator> m_DefferedActivators;

		private List<IAsyncResourceLoader> m_AsyncResourceLoaders;

		private List<IPostAsyncLoadingActivator> m_PostAsyncLoadingActivators;

		private AssetsDownloader _downloader;

		private bool _needsToReload;

		private bool _postActivatorsStarted;
		private bool _deferredActivatorsStarted;

		public static bool StopBeforeMenu;

		public static Action OnStoppedBeforeMenu;

		private static List<IDeferredActivator> s_PendingDeferredActivators;
		private static List<IAsyncResourceLoader> s_PendingAsyncResourceLoaders;
		private static List<IPostAsyncLoadingActivator> s_PendingPostAsyncLoadingActivators;

		public static bool FastLoadMode => false;

		public bool StartResourcesLoaded => _startResourcesLoaded;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			Instance = null;
			s_PendingDeferredActivators = null;
			s_PendingAsyncResourceLoaders = null;
			s_PendingPostAsyncLoadingActivators = null;
		}

		private void RegisterDeferredActivatorInternal(IDeferredActivator activator)
		{
			if (activator == null) return;
			if (m_DefferedActivators == null) m_DefferedActivators = new List<IDeferredActivator>();
			m_DefferedActivators.Add(activator);
		}

		private void RegisterAsyncResourceLoaderInternal(IAsyncResourceLoader loader)
		{
			if (loader == null) return;
			if (m_AsyncResourceLoaders == null) m_AsyncResourceLoaders = new List<IAsyncResourceLoader>();
			m_AsyncResourceLoaders.Add(loader);
		}

		private void RegisterPostAsyncLoadingActivatorInternal(IPostAsyncLoadingActivator activator)
		{
			if (activator == null) return;
			if (m_PostAsyncLoadingActivators == null) m_PostAsyncLoadingActivators = new List<IPostAsyncLoadingActivator>();
			m_PostAsyncLoadingActivators.Add(activator);
		}

		private void UnregisterDeferredActivatorInternal(IDeferredActivator activator)
		{
			if (m_DefferedActivators != null && activator != null) m_DefferedActivators.Remove(activator);
		}

		private void UnregisterAsyncResourceLoaderInternal(IAsyncResourceLoader loader)
		{
			if (m_AsyncResourceLoaders != null && loader != null) m_AsyncResourceLoaders.Remove(loader);
		}

		private void UnregisterPostAsyncLoadingActivatorInternal(IPostAsyncLoadingActivator activator)
		{
			if (m_PostAsyncLoadingActivators != null && activator != null) m_PostAsyncLoadingActivators.Remove(activator);
		}

		public static void RegisterDeferredActivator(IDeferredActivator activator)
		{
			if (activator == null) return;
			if (Instance != null) Instance.RegisterDeferredActivatorInternal(activator);
			else
			{
				if (s_PendingDeferredActivators == null) s_PendingDeferredActivators = new List<IDeferredActivator>();
				s_PendingDeferredActivators.Add(activator);
			}
		}

		public static void RegisterAsyncResourceLoader(IAsyncResourceLoader loader)
		{
			if (loader == null) return;
			if (Instance != null) Instance.RegisterAsyncResourceLoaderInternal(loader);
			else
			{
				if (s_PendingAsyncResourceLoaders == null) s_PendingAsyncResourceLoaders = new List<IAsyncResourceLoader>();
				s_PendingAsyncResourceLoaders.Add(loader);
			}
		}

		public static void RegisterPostAsyncLoadingActivator(IPostAsyncLoadingActivator activator)
		{
			if (activator == null) return;
			if (Instance != null) Instance.RegisterPostAsyncLoadingActivatorInternal(activator);
			else
			{
				if (s_PendingPostAsyncLoadingActivators == null) s_PendingPostAsyncLoadingActivators = new List<IPostAsyncLoadingActivator>();
				s_PendingPostAsyncLoadingActivators.Add(activator);
			}
		}

		public static void UnregisterDeferredActivator(IDeferredActivator activator)
		{
			if (Instance != null) Instance.UnregisterDeferredActivatorInternal(activator);
			if (s_PendingDeferredActivators != null && activator != null) s_PendingDeferredActivators.Remove(activator);
		}

		public static void UnregisterAsyncResourceLoader(IAsyncResourceLoader loader)
		{
			if (Instance != null) Instance.UnregisterAsyncResourceLoaderInternal(loader);
			if (s_PendingAsyncResourceLoaders != null && loader != null) s_PendingAsyncResourceLoaders.Remove(loader);
		}

		public static void UnregisterPostAsyncLoadingActivator(IPostAsyncLoadingActivator activator)
		{
			if (Instance != null) Instance.UnregisterPostAsyncLoadingActivatorInternal(activator);
			if (s_PendingPostAsyncLoadingActivators != null && activator != null) s_PendingPostAsyncLoadingActivators.Remove(activator);
		}

		private IEnumerator LoadGlobal()
		{
			StartupDiagnostics.Log("GLOBAL LOAD begin; resourceCaches=" + (_resourceList == null ? -1 : _resourceList.Count) + "; resourceItems=" + (_resourceItemsList == null ? -1 : _resourceItemsList.Count) + "; globalRefNull=" + (_globalAssetRef == null));
			_needsToReload = false;

			if (_downloader == null)
			{
				_downloader = ScriptableObject.CreateInstance<AssetsDownloader>();
			}
			_downloader.LoadingBar = _loadBar;
			_downloader.Reset();

			// Collect the top-level Addressables keys before starting downloads.
			if (_resourceList != null)
			{
				for (int i = 0; i < _resourceList.Count; i++)
				{
					ResourceCache cache = _resourceList[i];
					if (cache != null && cache.AssetsCache != null)
					{
						_downloader.Assets.Add(cache.AssetsCache);
					}
				}
			}

			if (_resourceItemsList != null)
			{
				for (int i = 0; i < _resourceItemsList.Count; i++)
				{
					ResourceObject item = _resourceItemsList[i];
					if (item != null && item.AssetsCache != null)
					{
						_downloader.Assets.Add(item.AssetsCache);
					}
				}
			}

			StartupDiagnostics.Log("GLOBAL LOAD dependency download starting; keyCount=" + _downloader.Assets.Count);
			if (_loadBar != null) _loadBar.UpdateLoad(0);
			yield return _downloader.Download(0, 50);
			StartupDiagnostics.Log("GLOBAL LOAD dependency download coroutine returned; status=" + _downloaderStatusForDiagnostics());

			int total = (_resourceList != null ? _resourceList.Count : 0) +
				(_resourceItemsList != null ? _resourceItemsList.Count : 0);
			int completed = 0;

			Action markComplete = () =>
			{
				completed++;
				if (_loadBar != null && total > 0)
				{
					_loadBar.UpdateLoad(50 + Mathf.Min(50, completed * 50 / total));
				}
			};

			if (_resourceList != null)
			{
				for (int i = 0; i < _resourceList.Count; i++)
				{
					ResourceCache cache = _resourceList[i];
					if (cache == null)
					{
						markComplete();
						continue;
					}
					StartupDiagnostics.Log("GLOBAL LOAD ResourceCache[" + i + "] LoadData begin; runtimeKey=" + (cache.AssetsCache == null ? "<null>" : cache.AssetsCache.RuntimeKey));
					cache.LoadData(markComplete);
					StartupDiagnostics.Log("GLOBAL LOAD ResourceCache[" + i + "] LoadData returned; status=" + cache.Status + "; loading=" + cache.Loading());
				}
			}

			if (_resourceItemsList != null)
			{
				for (int i = 0; i < _resourceItemsList.Count; i++)
				{
					ResourceObject item = _resourceItemsList[i];
					if (item == null)
					{
						markComplete();
						continue;
					}
					StartupDiagnostics.Log("GLOBAL LOAD ResourceObject[" + i + "] LoadData begin; type=" + item.GetType().FullName);
					item.LoadData(markComplete);
					StartupDiagnostics.Log("GLOBAL LOAD ResourceObject[" + i + "] LoadData returned; status=" + item.Status);
				}
			}

			StartupDiagnostics.Log("GLOBAL LOAD waiting for caches; total=" + total + "; completed=" + completed + "; resourcesLoading=" + GB.Core.Resources.Loading());
			float nextCacheHeartbeat = Time.unscaledTime + 5f;
			while (completed < total || GB.Core.Resources.Loading())
			{
				if (Time.unscaledTime >= nextCacheHeartbeat)
				{
					StartupDiagnostics.Log("GLOBAL LOAD cache heartbeat; total=" + total + "; completed=" + completed + "; resourcesLoading=" + GB.Core.Resources.Loading());
					nextCacheHeartbeat = Time.unscaledTime + 5f;
				}
				yield return null;
			}
			StartupDiagnostics.Log("GLOBAL LOAD all caches complete; total=" + total);

			if (_resourceList != null)
			{
				for (int i = 0; i < _resourceList.Count; i++)
				{
					ResourceCache cache = _resourceList[i];
					if (cache != null && cache.Status != AsyncOperationStatus.Succeeded)
					{
						_needsToReload = true;
					}
				}
			}

			if (_resourceItemsList != null)
			{
				for (int i = 0; i < _resourceItemsList.Count; i++)
				{
					ResourceObject item = _resourceItemsList[i];
					if (item != null && item.Status != AsyncOperationStatus.Succeeded)
					{
						_needsToReload = true;
					}
				}
			}

			// The native LoadGlobal coroutine instantiates the persistent Global prefab
			// only after the shared resource caches have completed.
			if (_globalAssetRef == null)
			{
				_needsToReload = true;
				Debug.LogError("GlobalSceneLoader has no Global prefab AssetReference.");
				yield break;
			}

			// Split Addressables loading from Unity object creation to isolate the on-device stall.
			StartupDiagnostics.Log("GLOBAL LOAD asset load call entering; runtimeKey=" + _globalAssetRef.RuntimeKey);
			try
			{
				s_GlobalPrefabLoadHandle = _globalAssetRef.LoadAssetAsync<GameObject>();
				StartupDiagnostics.Log("GLOBAL LOAD asset load call returned; valid=" + s_GlobalPrefabLoadHandle.IsValid() +
					"; done=" + (s_GlobalPrefabLoadHandle.IsValid() && s_GlobalPrefabLoadHandle.IsDone) +
					"; status=" + (s_GlobalPrefabLoadHandle.IsValid() ? s_GlobalPrefabLoadHandle.Status.ToString() : "<invalid>"));
			}
			catch (Exception ex)
			{
				StartupDiagnostics.Log("GLOBAL LOAD asset load call threw " + ex.GetType().FullName + ": " + ex);
				_needsToReload = true;
				yield break;
			}

			if (!s_GlobalPrefabLoadHandle.IsValid())
			{
				StartupDiagnostics.Log("GLOBAL LOAD asset load returned an invalid Addressables handle.");
				_needsToReload = true;
				yield break;
			}

			float nextAssetHeartbeat = Time.unscaledTime + 5f;
			while (!s_GlobalPrefabLoadHandle.IsDone)
			{
				if (Time.unscaledTime >= nextAssetHeartbeat)
				{
					StartupDiagnostics.Log("GLOBAL LOAD asset load heartbeat; status=" + s_GlobalPrefabLoadHandle.Status +
						"; percent=" + s_GlobalPrefabLoadHandle.PercentComplete +
						"; frame=" + Time.frameCount +
						"; memory=" + UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
					nextAssetHeartbeat = Time.unscaledTime + 5f;
				}
				if (_loadBar != null)
				{
					_loadBar.UpdateLoad(90 + Mathf.RoundToInt(s_GlobalPrefabLoadHandle.PercentComplete * 5f));
				}
				yield return null;
			}

			StartupDiagnostics.Log("GLOBAL LOAD asset load completed; status=" + s_GlobalPrefabLoadHandle.Status +
				"; resultNull=" + (s_GlobalPrefabLoadHandle.Result == null) +
				"; resultName=" + (s_GlobalPrefabLoadHandle.Result == null ? "<null>" : s_GlobalPrefabLoadHandle.Result.name));
			if (s_GlobalPrefabLoadHandle.Status != AsyncOperationStatus.Succeeded || s_GlobalPrefabLoadHandle.Result == null)
			{
				_needsToReload = true;
				Debug.LogError("GlobalSceneLoader failed to load the Global prefab asset: " + s_GlobalPrefabLoadHandle.OperationException);
				yield break;
			}

			StartupDiagnostics.Log("GLOBAL LOAD Object.Instantiate entering; prefab=" + s_GlobalPrefabLoadHandle.Result.name +
				"; frame=" + Time.frameCount);
			GameObject globalInstance;
			try
			{
				globalInstance = UnityEngine.Object.Instantiate(s_GlobalPrefabLoadHandle.Result);
				StartupDiagnostics.Log("GLOBAL LOAD Object.Instantiate returned; instanceNull=" + (globalInstance == null) +
					"; frame=" + Time.frameCount);
			}
			catch (Exception ex)
			{
				StartupDiagnostics.Log("GLOBAL LOAD Object.Instantiate threw " + ex.GetType().FullName + ": " + ex);
				_needsToReload = true;
				yield break;
			}

			if (globalInstance == null)
			{
				_needsToReload = true;
				Debug.LogError("GlobalSceneLoader instantiated a null Global prefab.");
				yield break;
			}

			// Match the native path: persist the instantiated Global prefab,
			// finish the global loading bar, then activate deferred systems in order.
			StartupDiagnostics.Log("GLOBAL LOAD Global prefab instantiated; name=" + globalCreator.Result.name + "; activating deferred systems=" + (m_DefferedActivators == null ? 0 : m_DefferedActivators.Count));
			DontDestroyOnLoad(globalCreator.Result);
			if (_loadBar != null) _loadBar.UpdateLoad(100);

			_deferredActivatorsStarted = true;
			if (m_DefferedActivators != null)
			{
				for (int i = 0; i < m_DefferedActivators.Count; i++)
				{
					IDeferredActivator activator = m_DefferedActivators[i];
					if (activator == null) continue;

					activator.BeginDeferredActivation();
					while (!activator.HasFinishedDeferredActivation())
					{
						yield return null;
					}
				}
			}
		}

		private IEnumerator LoadAsyncResources()
		{
			_postActivatorsStarted = false;

			if (_downloader == null)
			{
				_downloader = ScriptableObject.CreateInstance<AssetsDownloader>();
			}
			_downloader.LoadingBar = _loadBar;
			_downloader.Reset();

			// Async loaders expose their Addressables keys before they start.
			if (m_AsyncResourceLoaders != null)
			{
				for (int i = 0; i < m_AsyncResourceLoaders.Count; i++)
				{
					IAsyncResourceLoader loader = m_AsyncResourceLoaders[i];
					if (loader == null) continue;

					IList<object> keys = loader.GetAssetKeys();
					if (keys == null) continue;
					for (int k = 0; k < keys.Count; k++)
					{
						if (keys[k] != null) _downloader.Assets.Add(keys[k]);
					}
				}
			}

			yield return _downloader.Download(10, 20);

			if (m_AsyncResourceLoaders != null)
			{
				for (int i = 0; i < m_AsyncResourceLoaders.Count; i++)
				{
					IAsyncResourceLoader loader = m_AsyncResourceLoaders[i];
					if (loader != null) loader.BeginAsyncLoading();
				}
			}

			bool waitingOnLoaders;
			do
			{
				waitingOnLoaders = false;
				if (m_AsyncResourceLoaders != null)
				{
					for (int i = 0; i < m_AsyncResourceLoaders.Count; i++)
					{
						IAsyncResourceLoader loader = m_AsyncResourceLoaders[i];
						if (loader == null) continue;

						if (loader.HasErrors())
						{
							_needsToReload = true;
							continue;
						}

						if (!loader.HasFinishedAsyncLoading())
						{
							// BeginAsyncLoading is a one-shot start operation. Native
							// LoadAsyncResources starts every loader once, then polls.
							waitingOnLoaders = true;
						}
					}
				}

				if (waitingOnLoaders || IsBlocked())
				{
					yield return null;
				}
			}
			while (waitingOnLoaders || IsBlocked());

			// The native async-loading phase fades the progress screen and
			// presents the first configured logo before post-load activation.
			yield return FadeLoading();
			yield return DisplaySplashScreen(0, () => IsWaitingOnAsyncResourceLoading() || IsBlocked());

			_postActivatorsStarted = true;
			if (m_PostAsyncLoadingActivators != null)
			{
				for (int i = 0; i < m_PostAsyncLoadingActivators.Count; i++)
				{
					IPostAsyncLoadingActivator activator = m_PostAsyncLoadingActivators[i];
					if (activator != null) activator.BeginPostAsyncLoadingActivation();
				}

				bool waiting;
				do
				{
					waiting = false;
					for (int i = 0; i < m_PostAsyncLoadingActivators.Count; i++)
					{
						IPostAsyncLoadingActivator activator = m_PostAsyncLoadingActivators[i];
						if (activator != null && !activator.HasFinishedPostAsyncLoadingActivation())
						{
							waiting = true;
							break;
						}
					}
					if (waiting) yield return null;
				}
				while (waiting);
			}

		}

		private IEnumerator LoadMenu()
		{
			SceneLoader sceneLoader = FindObjectOfType<SceneLoader>();
			if (sceneLoader == null)
			{
				Debug.LogError("GlobalSceneLoader could not find SceneLoader.");
				_needsToReload = true;
				yield break;
			}

			// The native LoadMenu path requests the menu scene through SceneLoader
			// with activation deferred until the scene is ready.
			menuLoader = sceneLoader.LoadScene("Menu", UnityEngine.SceneManagement.LoadSceneMode.Single, false, 100);
			if (menuLoader == null)
			{
				_needsToReload = true;
				yield break;
			}

			// The native menu path holds the second splash until the menu scene
			// has reached Addressables' activation-ready threshold.
			yield return DisplaySplashScreen(1, () =>
				menuLoader != null && menuLoader.Loading && menuLoader.PercentComplete() < 0.9f);

			while (menuLoader.Status == AsyncOperationStatus.None || menuLoader.Loading)
			{
				yield return null;
			}

			if (menuLoader.Status != AsyncOperationStatus.Succeeded)
			{
				_needsToReload = true;
				Debug.LogError("GlobalSceneLoader failed to load the menu scene.");
				yield break;
			}

			if (menuLoader.NeedsActivated)
			{
				menuLoader.ActivateScene();
			}

			while (!menuLoader.IsDone)
			{
				yield return null;
			}
		}

		private IEnumerator FadeLoading()
		{
			if (_loadCanvas == null)
			{
				yield break;
			}

			float startAlpha = _loadCanvas.alpha;
			float elapsed = 0f;
			while (elapsed < _loadFadeTime)
			{
				float t = _loadFadeTime > 0f ? Mathf.Clamp01(elapsed / _loadFadeTime) : 1f;
				_loadCanvas.alpha = Mathf.Lerp(startAlpha, 0f, t);
				elapsed += Time.unscaledDeltaTime;
				yield return null;
			}

			_loadCanvas.alpha = 0f;
			if (_loadingScreen != null)
			{
				_loadingScreen.SetActive(false);
			}
		}

		[IteratorStateMachine(typeof(_003CDisplaySplashScreen_003Ed__52))]
		private IEnumerator DisplaySplashScreen(int splash, ScreenWaitingCheckDelegate isWaitingCheck)
		{
			_skipping = false;
			if (_logos == null || splash < 0 || splash >= _logos.Count || _logoImage == null)
			{
				yield break;
			}

			LogoSplash logo = _logos[splash];
			if (logo.logoImage == null)
			{
				yield break;
			}

			_logoImage.texture = logo.logoImage;
			Color imageColor = _logoImage.color;
			imageColor.r = 1f;
			imageColor.g = 1f;
			imageColor.b = 1f;
			imageColor.a = 0f;
			_logoImage.color = imageColor;

			float time = 0f;
			while (logo.fadeInTime > 0f && time < logo.fadeInTime)
			{
				float alpha = Mathf.Clamp01(time / logo.fadeInTime);
				imageColor.a = alpha;
				_logoImage.color = imageColor;
				if (!IsBlocked()) time += Time.deltaTime;
				yield return null;
			}

			imageColor.a = 1f;
			_logoImage.color = imageColor;
			time = 0f;
			if (logo.showTime > 0f)
			{
				while (true)
				{
					if (!IsBlocked()) time += Time.deltaTime;

					if (time >= logo.showTime)
					{
						// Native behavior auto-advances as soon as its associated
						// loading task is finished. Input only skips a splash while
						// that task is still waiting; it must not be required to
						// continue after loading has completed.
						bool stillWaiting = isWaitingCheck != null && isWaitingCheck();
						if (!stillWaiting) break;

						if (_skipping || AnyButtonCheck())
						{
							if (isWaitingCheck == null || !isWaitingCheck())
							{
								_skipping = true;
								break;
							}
						}
					}

					yield return null;
				}
			}

			time = 0f;
			while (logo.fadeOutTime > 0f && time < logo.fadeOutTime)
			{
				imageColor.a = 1f - Mathf.Clamp01(time / logo.fadeOutTime);
				_logoImage.color = imageColor;
				if (!IsBlocked()) time += Time.deltaTime;
				yield return null;
			}

			imageColor.a = 0f;
			_logoImage.color = imageColor;
		}

		private void Awake()
		{
			// The native Awake installs this component as the global loader before
			// other startup components register their asynchronous activators.
			Instance = this;

			if (m_DefferedActivators == null)
			{
				m_DefferedActivators = new List<IDeferredActivator>();
			}
			if (m_AsyncResourceLoaders == null)
			{
				m_AsyncResourceLoaders = new List<IAsyncResourceLoader>();
			}
			if (m_PostAsyncLoadingActivators == null)
			{
				m_PostAsyncLoadingActivators = new List<IPostAsyncLoadingActivator>();
			}
			if (s_PendingDeferredActivators != null)
			{
				m_DefferedActivators.AddRange(s_PendingDeferredActivators);
				s_PendingDeferredActivators.Clear();
			}
			if (s_PendingAsyncResourceLoaders != null)
			{
				m_AsyncResourceLoaders.AddRange(s_PendingAsyncResourceLoaders);
				s_PendingAsyncResourceLoaders.Clear();
			}
			if (s_PendingPostAsyncLoadingActivators != null)
			{
				m_PostAsyncLoadingActivators.AddRange(s_PendingPostAsyncLoadingActivators);
				s_PendingPostAsyncLoadingActivators.Clear();
			}
		}

		private void OnDestroy()
		{
			if (_resourceList != null)
			{
				for (int i = 0; i < _resourceList.Count; i++)
				{
					if (_resourceList[i] != null) _resourceList[i].Release();
				}
			}

			if (_resourceItemsList != null)
			{
				for (int i = 0; i < _resourceItemsList.Count; i++)
				{
					if (_resourceItemsList[i] != null) _resourceItemsList[i].Release();
				}
			}

			if (_downloader != null) _downloader.Reset();
			_startResourcesLoaded = false;
			if (Instance == this) Instance = null;
		}

		private IEnumerator Start()
		{
			StartupDiagnostics.Log("GLOBAL START entered; object=" + name + "; scene=" + gameObject.scene.path);
			_startResourcesLoaded = false;
			Instance = this;
			_networkSetup = FindObjectOfType<NetworkBootstrapper>();

			StartupDiagnostics.Log("GLOBAL START yielding LoadGlobal");
			yield return LoadGlobal();
			StartupDiagnostics.Log("GLOBAL START LoadGlobal returned; needsReload=" + _needsToReload);
			if (_needsToReload)
			{
				Debug.LogError("Global resource loading failed; menu startup is blocked.");
				yield break;
			}

			StartupDiagnostics.Log("GLOBAL START invoking PlatformBootstrapper.ForceStart");
			PlatformBootstrapper.ForceStart(false);
			StartupDiagnostics.Log("GLOBAL START beginning LoadAsyncResources");
			yield return LoadAsyncResources();
			StartupDiagnostics.Log("GLOBAL START LoadAsyncResources returned; needsReload=" + _needsToReload);
			if (_needsToReload)
			{
				Debug.LogError("Asynchronous resource initialization failed; menu startup is blocked.");
				yield break;
			}

			_startResourcesLoaded = true;
			if (StopBeforeMenu)
			{
				OnStoppedBeforeMenu?.Invoke();
				yield break;
			}

			yield return LoadMenu();
			if (_needsToReload) yield break;

			// Native Start presents any remaining configured logo cards after the
			// menu scene is ready, beginning at index 2 (indices 0 and 1 are
			// presented by the global-resource and menu loading phases).
			if (_logos != null)
			{
				for (int i = 2; i < _logos.Count; i++)
				{
					yield return DisplaySplashScreen(i, () => IsBlocked());
				}
			}

			yield return FadeLoading();
		}

		private string _downloaderStatusForDiagnostics()
		{
			return _downloader == null ? "<null>" : "assets=" + _downloader.Assets.Count;
		}

		private bool IsBlocked()
		{
			if (_deferredActivatorsStarted && m_DefferedActivators != null)
			{
				for (int i = 0; i < m_DefferedActivators.Count; i++)
				{
					IDeferredActivator activator = m_DefferedActivators[i];
					if (activator != null && !activator.HasFinishedDeferredActivation())
					{
						return true;
					}
				}
			}

			if (_postActivatorsStarted && m_PostAsyncLoadingActivators != null)
			{
				for (int i = 0; i < m_PostAsyncLoadingActivators.Count; i++)
				{
					IPostAsyncLoadingActivator activator = m_PostAsyncLoadingActivators[i];
					if (activator != null && !activator.HasFinishedPostAsyncLoadingActivation())
					{
						return true;
					}
				}
			}

			return false;
		}

		private bool IsWaitingOnAsyncResourceLoading()
		{
			if (m_AsyncResourceLoaders == null)
			{
				return false;
			}

			for (int i = 0; i < m_AsyncResourceLoaders.Count; i++)
			{
				IAsyncResourceLoader loader = m_AsyncResourceLoaders[i];
				if (loader != null && !loader.HasFinishedAsyncLoading())
				{
					return true;
				}
			}

			return false;
		}

		private bool AnyButtonCheck()
		{
			return UnityEngine.Input.anyKeyDown || UnityEngine.Input.touchCount > 0;
		}
	}
}
