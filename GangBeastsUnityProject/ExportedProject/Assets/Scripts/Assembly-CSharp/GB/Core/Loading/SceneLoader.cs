using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.Runtime.CompilerServices;
using Audio;
using GB.Data.Loading;
using GB.Game.Data;
using GB.Networking.Utils.Spawn;
using GB.Setup;
using GB.UI.Utils;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace GB.Core.Loading
{
	public class SceneLoader : MonoBehaviour, IAsyncResourceLoader
	{
		private class NetworkLoading : ILoadingSystem
		{
			private SceneLoader _sceneLoader;

			private SceneLoadTask _loadingLevel;

			public bool IsDone => false;

			public bool IsLoading => false;

			public bool IsWaitingActivation => false;

			public bool IsActivated => false;

			public float Progression => 0f;

			internal NetworkLoading(SceneLoader loader)
			{
			}

			public void ActivateScene()
			{
			}

			public void CompleteLoad()
			{
			}

			public void LoadScene(string map, LoadSceneMode mode)
			{
			}

			public void OnGUI()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDownloadScenes_003Ed__49 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SceneLoader _003C_003E4__this;

			public AssetsDownloader downloader;

			public int endLoad;

			public int startLoad;

			private ICompleteTracker _003Cresult_003E5__2;

			private int _003Cstep_003E5__3;

			private int _003Cj_003E5__4;

			private AsyncOperationHandle<SceneData> _003CsceneDataResult_003E5__5;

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
			public _003CDownloadScenes_003Ed__49(int _003C_003E1__state)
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

		private static Action m_OnSceneDataLoaded;

		[SerializeField]
		private AssetReference _sceneDataRef;

		[SerializeField]
		private AssetReference _defaultSceneRef;

		private string _currentScene;

		private string _currentKey;

		private IDataCache _sceneList;

		private SceneData _defaultSceneData;

		private SceneData _sceneData;

		private NetworkLoading _networkLoader;

		private bool _isSceneListLoading;

		private bool _isDefaultSceneLoading;

		private bool _sceneListFailed;

		private bool _defaultSceneFailed;

		public string CurrentScene => _currentScene;

		public string CurrentKey => _currentKey;

		public AssetReference SceneRef => _sceneData != null ? _sceneData.SceneRef : (_defaultSceneData != null ? _defaultSceneData.SceneRef : null);

		public SpawnList SpawnList => Pick(_sceneData != null ? _sceneData.SpawnList : null, _defaultSceneData != null ? _defaultSceneData.SpawnList : null);

		public SpawnPatternCarrier SpawnPattern => Pick(_sceneData != null ? _sceneData.SpawnPattern : null, _defaultSceneData != null ? _defaultSceneData.SpawnPattern : null);

		public WavesData WavesData => Pick(_sceneData != null ? _sceneData.WavesData : null, _defaultSceneData != null ? _defaultSceneData.WavesData : null);

		public RumbleData RumbleData => Pick(_sceneData != null ? _sceneData.RumbleData : null, _defaultSceneData != null ? _defaultSceneData.RumbleData : null);

		public FootballData FootballData => Pick(_sceneData != null ? _sceneData.FootballData : null, _defaultSceneData != null ? _defaultSceneData.FootballData : null);

		public CaptureTheFlagData CaptureTheFlagData => Pick(_sceneData != null ? _sceneData.CaptureTheFlagData : null, _defaultSceneData != null ? _defaultSceneData.CaptureTheFlagData : null);

		public KingOfTheHillData KingOfTheHillData => Pick(_sceneData != null ? _sceneData.KingOfTheHillData : null, _defaultSceneData != null ? _defaultSceneData.KingOfTheHillData : null);

		public IDataCache ModeOverrides => Pick(_sceneData != null ? _sceneData.Overrides : null, _defaultSceneData != null ? _defaultSceneData.Overrides : null);

		public SceneAudioConfig SceneAudioConfig => Pick(_sceneData != null ? _sceneData.AudioConfig : null, _defaultSceneData != null ? _defaultSceneData.AudioConfig : null);

		public SceneAudioConfig DefaultSceneAudioConfig => _defaultSceneData != null ? _defaultSceneData.AudioConfig : null;

		public static event Action OnSceneDataLoaded
		{
			add
			{
				m_OnSceneDataLoaded += value;
			}
			remove
			{
				m_OnSceneDataLoaded -= value;
			}
		}

		private static T Pick<T>(T primary, T fallback) where T : class
		{
			return primary != null ? primary : fallback;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			m_OnSceneDataLoaded = null;
		}

		private void Awake()
		{
			GlobalSceneLoader.RegisterAsyncResourceLoader(this);
		}

		private void OnSceneUnloaded(Scene arg0)
		{
		}

		private void OnDestroy()
		{
			GlobalSceneLoader.UnregisterAsyncResourceLoader(this);
			if (_sceneDataRef != null) GB.Core.Resources.Release(_sceneDataRef);
			if (_defaultSceneRef != null) GB.Core.Resources.Release(_defaultSceneRef);
		}

		public void LoadMainMenuWithLoadingScreen(bool setupMenu = true, bool disconnectNetwork = true)
		{
		}

		public SceneLoadTask LoadScene(string key, LoadSceneMode loadMode = LoadSceneMode.Single, bool activateOnLoad = true, int priority = 100)
		{
			if (_sceneList == null || string.IsNullOrEmpty(key))
			{
				Debug.LogError("SceneLoader cannot resolve scene key '" + key + "' because the scene list is not ready.");
				return null;
			}

			AssetReference sceneDataRef = _sceneList[key];
			if (sceneDataRef == null)
			{
				Debug.LogError("SceneLoader scene key was not found: " + key);
				return null;
			}

			_currentKey = key;
			_currentScene = sceneDataRef.RuntimeKey.ToString();

			SceneLoadTask task = new SceneLoadTask(OnSceneLoaded, loadMode, activateOnLoad, priority);
			SceneData cachedSceneData = _sceneList.GetData<SceneData>(key);
			if (cachedSceneData != null)
			{
				_sceneData = cachedSceneData;
				task.LoadScene(cachedSceneData, key);
			}
			else
			{
				task.LoadSceneWithData(sceneDataRef, key);
			}

			return task;
		}

		private void OnSceneLoaded(SceneLoadTask task)
		{
			if (task == null)
			{
				return;
			}

			if (task.Status == AsyncOperationStatus.Succeeded)
			{
				_sceneData = task.SceneData;
				if (_sceneData != null && _sceneData.SceneRef != null)
				{
					_currentScene = _sceneData.SceneRef.RuntimeKey.ToString();
				}
				m_OnSceneDataLoaded?.Invoke();
			}
			else
			{
				Debug.LogError("SceneLoader failed to load scene '" + _currentKey + "'.");
			}
		}

		public IEnumerator DownloadScenes(AssetsDownloader downloader, LoadingBar loadBar, int startLoad, int endLoad)
		{
			if (downloader == null || _sceneList == null)
			{
				yield break;
			}

			downloader.LoadingBar = loadBar;
			downloader.Reset();

			for (int i = 0; i < _sceneList.Count; i++)
			{
				AssetReference reference = _sceneList[i];
				if (reference != null)
				{
					downloader.Assets.Add(reference);
				}
			}

			yield return downloader.Download(startLoad, endLoad);
		}

		public void BeginAsyncLoading()
		{
			// Native SceneLoader starts the scene-list and default-scene requests
			// during the same BeginAsyncLoading call. GlobalSceneLoader invokes
			// each async loader once, then polls both completion flags.
			if (_sceneList == null && !_isSceneListLoading && !_sceneListFailed && _sceneDataRef != null)
			{
				_isSceneListLoading = true;
				object sceneListData;
				ICompleteTracker sceneListTracker = GB.Core.Resources.LoadLoadedAsset(
					_sceneDataRef, _sceneDataRef.RuntimeKey.ToString(), out sceneListData, OnSceneListComplete);
				_sceneList = sceneListData as IDataCache;
				if (sceneListTracker == null)
				{
					_isSceneListLoading = false;
					_sceneListFailed = _sceneList == null;
				}
			}

			if (_defaultSceneData == null && !_isDefaultSceneLoading && !_defaultSceneFailed && _defaultSceneRef != null)
			{
				_isDefaultSceneLoading = true;
				object defaultSceneData;
				ICompleteTracker defaultSceneTracker = GB.Core.Resources.LoadLoadedAsset(
					_defaultSceneRef, _defaultSceneRef.RuntimeKey.ToString(), out defaultSceneData, OnDefaultSceneComplete);
				_defaultSceneData = defaultSceneData as SceneData;
				if (defaultSceneTracker == null)
				{
					_isDefaultSceneLoading = false;
					_defaultSceneFailed = _defaultSceneData == null;
				}
			}
		}

		public IList<object> GetAssetKeys()
		{
			List<object> keys = new List<object>(2);
			if (_sceneDataRef != null) keys.Add(_sceneDataRef);
			if (_defaultSceneRef != null) keys.Add(_defaultSceneRef);
			return keys;
		}

		private void OnSceneListComplete(AsyncOperationStatus result, AssetReference assetRef, object data)
		{
			_sceneList = result == AsyncOperationStatus.Succeeded ? data as IDataCache : null;
			_sceneListFailed = _sceneList == null;
			_isSceneListLoading = false;
			if (_sceneList == null)
			{
				Debug.LogError("SceneLoader failed to load its scene list.");
			}
		}

		private void OnDefaultSceneComplete(AsyncOperationStatus result, AssetReference assetRef, object data)
		{
			_defaultSceneData = result == AsyncOperationStatus.Succeeded ? data as SceneData : null;
			_defaultSceneFailed = _defaultSceneData == null;
			_isDefaultSceneLoading = false;
			if (_defaultSceneData == null)
			{
				Debug.LogError("SceneLoader failed to load its default SceneData.");
			}
		}

		public bool HasFinishedAsyncLoading()
		{
			if (_isSceneListLoading || _isDefaultSceneLoading)
			{
				return false;
			}
			if (_sceneListFailed || _defaultSceneFailed)
			{
				return true;
			}
			if (_sceneList == null)
			{
				return true;
			}
			if (_defaultSceneRef == null)
			{
				return true;
			}
			return _defaultSceneData != null && _defaultSceneData.IsDone;
		}

		public bool HasErrors()
		{
			if (_isSceneListLoading || _isDefaultSceneLoading)
			{
				return false;
			}
			return _sceneListFailed || _defaultSceneFailed ||
				(_defaultSceneData != null && _defaultSceneData.Status == AsyncOperationStatus.Failed);
		}
	}
}
