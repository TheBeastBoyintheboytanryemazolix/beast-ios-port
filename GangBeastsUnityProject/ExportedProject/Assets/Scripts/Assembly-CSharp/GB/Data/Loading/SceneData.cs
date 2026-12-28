using System;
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
		public bool IsDone => !_loading;
		public AsyncOperationStatus Status => _loading || _spawnList == null
			? AsyncOperationStatus.None
			: (_overrideLoad != null ? _overrideLoad.Status : AsyncOperationStatus.Succeeded);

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
			if (_overrideLoad != null && !_overrideLoad.IsDone) return;
			if (_loaded) return;

			// Native SceneData registers the scene's network prefab dependencies
			// before completing the load. These are registrations, not child
			// Addressables loads: SpawnList.LoadData is intentionally a no-op.
			if (_spawnList != null) _spawnList.Register();
			if (_wavesData != null) _wavesData.Register();
			if (_rumbleData != null) _rumbleData.Register();
			if (_footballData != null) _footballData.Register();
			if (_kingOfTheHillData != null) _kingOfTheHillData.Register();
			if (_captureTheFlagData != null) _captureTheFlagData.Register();

			_loaded = true;

			Action callback = _onCompleted;
			_onCompleted = null;
			if (callback != null) callback();
		}

		public float PercentComplete()
		{
			float completed = _spawnList != null ? 1f : 0f;
			float total = _spawnList != null ? 1f : 0f;
			if (_overrideLoad != null)
			{
				completed += _overrideLoad.PercentComplete();
				total += 1f;
			}
			if (total <= 0f) return _loaded ? 1f : 0f;
			return completed / total;
		}

		public void Unload()
		{
			if (_spawnList != null) _spawnList.Unregister();
			if (_wavesData != null) _wavesData.Unregister();
			if (_rumbleData != null) _rumbleData.Unregister();
			if (_footballData != null) _footballData.Unregister();
			if (_kingOfTheHillData != null) _kingOfTheHillData.Unregister();
			if (_captureTheFlagData != null) _captureTheFlagData.Unregister();

			if (_overridesRef != null) GB.Core.Resources.Release(_overridesRef);

			_overrideData = null;
			_overrideLoad = null;
			_loading = false;
			_loaded = false;
			_onCompleted = null;
		}

		public bool Loading()
		{
			return !_loaded;
		}
	}
}
