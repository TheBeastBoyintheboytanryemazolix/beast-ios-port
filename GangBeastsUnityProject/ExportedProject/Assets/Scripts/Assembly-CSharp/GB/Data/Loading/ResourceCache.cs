using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Data.Loading
{
	[Serializable]
	public class ResourceCache : IDataCache, ILoadedAsset, ICompleteTracker
	{
		[SerializeField]
		private string Key;

		[SerializeField]
		private AssetReference _assetsCache;

		private bool _loading;

		[NonSerialized]
		private IDataCache _cache;

		private ICompleteTracker _loadProgress;
		private AsyncOperationStatus _status;
		private Action OnLoadedFinished;

		public AssetReference AssetsCache => _assetsCache;

		public IDataCache Cache => _cache;

		public int Count => _cache != null ? _cache.Count : 0;

		public AsyncOperationStatus Status => _loadProgress != null
			? _loadProgress.Status
			: _status;

		public bool IsDone => _loadProgress != null
			? _loadProgress.IsDone
			: (!_loading && _status != AsyncOperationStatus.None);

		public AssetReference this[int index]
		{
			get
			{
				EnsureLoaded();
				return _cache != null ? _cache[index] : null;
			}
		}

		public AssetReference this[string key]
		{
			get
			{
				EnsureLoaded();
				return _cache != null ? _cache[key] : null;
			}
		}

		public bool Loading()
		{
			return _loading || (_loadProgress != null && !_loadProgress.IsDone);
		}

		private void EnsureLoaded()
		{
			if (_status == AsyncOperationStatus.None && !_loading)
			{
				LoadData();
			}
		}

		private void OnLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
			_status = status;
			_loading = false;

			if (status == AsyncOperationStatus.Succeeded && data != null)
			{
				_cache = data as IDataCache;
				_loadProgress = data as ICompleteTracker;

				if (data is ILoadedAsset loadedAsset)
				{
					_loading = true;
					loadedAsset.LoadData(OnLoadedFinished);
					return;
				}
			}
			else
			{
				_cache = null;
				_loadProgress = null;
				Debug.LogError("ResourceCache failed to load '" + Key + "' from Addressables reference '" +
					(item != null ? item.RuntimeKey.ToString() : "<null>") + "'.");
			}

			FinishLoading();
		}

		private void FinishLoading()
		{
			_loading = false;
			Action callback = OnLoadedFinished;
			OnLoadedFinished = null;
			if (callback != null)
			{
				callback();
			}
		}

		public void Release()
		{
			if (_assetsCache != null)
			{
				_assetsCache.ReleaseAsset();
			}

			_cache = null;
			_loadProgress = null;
			_status = AsyncOperationStatus.None;
			_loading = false;
		}

		public T GetData<T>(string key) where T : class
		{
			EnsureLoaded();
			return _cache != null ? _cache.GetData<T>(key) : null;
		}

		public T GetData<T>(int index) where T : class
		{
			EnsureLoaded();
			return _cache != null ? _cache.GetData<T>(index) : null;
		}

		public void LoadData(Action OnComplete = null)
		{
			if (OnComplete != null)
			{
				OnLoadedFinished += OnComplete;
			}

			if (_loading || _status != AsyncOperationStatus.None)
			{
				return;
			}

			if (_assetsCache == null)
			{
				_status = AsyncOperationStatus.Failed;
				Debug.LogError("ResourceCache '" + Key + "' has no Addressables cache reference.");
				FinishLoading();
				return;
			}

			_loading = true;
			AsyncOperationHandle<ScriptableObject> handle;
			try
			{
				handle = _assetsCache.LoadAssetAsync<ScriptableObject>();
			}
			catch (Exception exception)
			{
				_status = AsyncOperationStatus.Failed;
				_loading = false;
				Debug.LogException(exception);
				FinishLoading();
				return;
			}

			handle.Completed += operation =>
			{
				OnLoaded(operation.Status, _assetsCache, operation.Result);
			};
		}

		public void Unload()
		{
			if (_cache is ILoadedAsset loadedAsset)
			{
				loadedAsset.Unload();
			}

			Release();
		}

		public float PercentComplete()
		{
			if (_loadProgress != null)
			{
				return Mathf.Clamp01(_loadProgress.PercentComplete());
			}

			if (_status == AsyncOperationStatus.Succeeded && !_loading)
			{
				return 1f;
			}

			return 0f;
		}
	}
}
