using System;
using System.Collections.Generic;
using Audio;
using GB.Game.Data;
using GB.Networking.Utils.Spawn;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Data.Loading
{
	[CreateAssetMenu(fileName = "SceneData", menuName = "Gang Beasts/Data/Scene Data", order = 1)]
	public class SceneData : ScriptableObject, ILoadedAsset, ICompleteTracker
	{
		[SerializeField] private AssetReference _sceneRef;
		[SerializeField] private SpawnList _spawnList;
		[SerializeField] private SpawnPatternCarrier _spawnPattern;
		[SerializeField] private SceneAudioConfig _audioConfig;
		[SerializeField] private WavesData _wavesData;
		[SerializeField] private RumbleData _rumbleData;
		[SerializeField] private FootballData _footballData;
		[SerializeField] private CaptureTheFlagData _captureTheFlagData;
		[SerializeField] private KingOfTheHillData _kingOfTheHillData;
		[SerializeField] private AssetReference _overridesRef;

		private IDataCache _overrideData;
		private bool _loading;
		private bool _loaded;
		private Action _onCompleted;
		private Action _onGameModeCompleted;
		private ICompleteTracker _overrideLoad;

		public SceneAudioConfig AudioConfig => _audioConfig;
		public WavesData WavesData => _wavesData;
		public RumbleData RumbleData => _rumbleData;
		public FootballData FootballData => _footballData;
		public CaptureTheFlagData CaptureTheFlagData => _captureTheFlagData;
		public KingOfTheHillData KingOfTheHillData => _kingOfTheHillData;
		public AssetReference OverridesRef => _overridesRef;
		public IDataCache Overrides => _overrideData;
		public AssetReference SceneRef => _sceneRef;
		public SpawnList SpawnList => _spawnList;
		public SpawnPatternCarrier SpawnPattern => _spawnPattern;
		public bool IsDone => _loaded;
		public AsyncOperationStatus Status => !_loaded
			? AsyncOperationStatus.None
			: (HasLoadErrors() ? AsyncOperationStatus.Failed : AsyncOperationStatus.Succeeded);

		public void LoadData(Action OnComplete = null)
		{
			if (_loaded)
			{
				if (OnComplete != null) OnComplete();
				return;
			}

			if (OnComplete != null) _onCompleted += OnComplete;
			if (_loading) return;

			_loading = true;
			if (_overridesRef == null)
			{
				OnInternalLoad();
				return;
			}

			object data;
			_overrideLoad = GB.Core.Resources.LoadLoadedAsset(
				_overridesRef,
				_overridesRef.RuntimeKey.ToString(),
				out data,
				OnOverrideDataLoaded);
			_overrideData = data as IDataCache;

			if (_overrideLoad == null)
			{
				_overrideData = null;
				OnInternalLoad();
			}
		}

		private void OnOverrideDataLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
			_overrideData = status == AsyncOperationStatus.Succeeded ? data as IDataCache : null;
			if (status != AsyncOperationStatus.Succeeded)
			{
				Debug.LogError("SceneData failed to load override data: " +
					(item != null ? item.RuntimeKey.ToString() : "<null>"));
			}
			OnInternalLoad();
		}

		private void OnInternalLoad()
		{
			List<ILoadedAsset> children = new List<ILoadedAsset>(8);
			AddLoadedAsset(children, _spawnList);
			AddLoadedAsset(children, _spawnPattern);
			AddLoadedAsset(children, _audioConfig);
			AddLoadedAsset(children, _wavesData);
			AddLoadedAsset(children, _rumbleData);
			AddLoadedAsset(children, _footballData);
			AddLoadedAsset(children, _captureTheFlagData);
			AddLoadedAsset(children, _kingOfTheHillData);

			if (children.Count == 0)
			{
				FinishGameModeLoad();
				return;
			}

			int pending = children.Count;
			_onGameModeCompleted = () =>
			{
				pending--;
				if (pending <= 0)
				{
					FinishGameModeLoad();
				}
			};

			for (int i = 0; i < children.Count; i++)
			{
				children[i].LoadData(_onGameModeCompleted);
			}
		}

		private static void AddLoadedAsset(List<ILoadedAsset> list, object asset)
		{
			ILoadedAsset loadedAsset = asset as ILoadedAsset;
			if (loadedAsset != null && !list.Contains(loadedAsset))
			{
				list.Add(loadedAsset);
			}
		}

		private bool HasLoadErrors()
		{
			if (_overrideLoad != null && _overrideLoad.Status == AsyncOperationStatus.Failed) return true;
			return HasFailed(_spawnList) || HasFailed(_spawnPattern) || HasFailed(_audioConfig) ||
				HasFailed(_wavesData) || HasFailed(_rumbleData) || HasFailed(_footballData) ||
				HasFailed(_captureTheFlagData) || HasFailed(_kingOfTheHillData);
		}

		private static bool HasFailed(object asset)
		{
			ICompleteTracker tracker = asset as ICompleteTracker;
			return tracker != null && tracker.Status == AsyncOperationStatus.Failed;
		}

		private void FinishGameModeLoad()
		{
			_loading = false;
			_loaded = true;
			_onGameModeCompleted = null;

			Action callback = _onCompleted;
			_onCompleted = null;
			if (callback != null) callback();
		}

		public float PercentComplete()
		{
			if (_loaded) return 1f;

			float total = 0f;
			int count = 0;

			if (_overrideLoad != null)
			{
				total += _overrideLoad.PercentComplete();
				count++;
			}

			AddProgress(ref total, ref count, _spawnList);
			AddProgress(ref total, ref count, _spawnPattern);
			AddProgress(ref total, ref count, _audioConfig);
			AddProgress(ref total, ref count, _wavesData);
			AddProgress(ref total, ref count, _rumbleData);
			AddProgress(ref total, ref count, _footballData);
			AddProgress(ref total, ref count, _captureTheFlagData);
			AddProgress(ref total, ref count, _kingOfTheHillData);

			return count == 0 ? (_loading ? 0f : 1f) : Mathf.Clamp01(total / count);
		}

		private static void AddProgress(ref float total, ref int count, object asset)
		{
			ICompleteTracker tracker = asset as ICompleteTracker;
			if (tracker != null)
			{
				total += tracker.PercentComplete();
				count++;
			}
		}

		public void Unload()
		{
			if (_overridesRef != null)
			{
				GB.Core.Resources.Release(_overridesRef);
			}

			UnloadChild(_spawnList);
			UnloadChild(_spawnPattern);
			UnloadChild(_audioConfig);
			UnloadChild(_wavesData);
			UnloadChild(_rumbleData);
			UnloadChild(_footballData);
			UnloadChild(_captureTheFlagData);
			UnloadChild(_kingOfTheHillData);

			_overrideData = null;
			_overrideLoad = null;
			_loading = false;
			_loaded = false;
			_onCompleted = null;
			_onGameModeCompleted = null;
		}

		private static void UnloadChild(object asset)
		{
			ILoadedAsset loadedAsset = asset as ILoadedAsset;
			if (loadedAsset != null) loadedAsset.Unload();
		}

		public bool Loading()
		{
			return _loading;
		}
	}
}
