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
		public AsyncOperationStatus Status => _status;
		public bool IsDone => _status != AsyncOperationStatus.None;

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

		public bool Loading() => _loading;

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
			_cache = status == AsyncOperationStatus.Succeeded ? data as IDataCache : null;
			_loading = false;

			if (status != AsyncOperationStatus.Succeeded)
			{
				Debug.LogError("ResourceCache failed to load '" + Key + "' from Addressables reference '" +
					(item != null ? item.RuntimeKey.ToString() : "<null>") + "'.");
			}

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
				GB.Core.Resources.Release(_assetsCache);
			}

			_cache = null;
			_loadProgress = null;
			_status = AsyncOperationStatus.None;
			_loading = false;
			OnLoadedFinished = null;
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
			if (_loading)
			{
				if (OnComplete != null) OnLoadedFinished += OnComplete;
				return;
			}

			if (_status != AsyncOperationStatus.None)
			{
				if (OnComplete != null) OnComplete();
				return;
			}

			if (OnComplete != null) OnLoadedFinished += OnComplete;

			if (_assetsCache == null)
			{
				_status = AsyncOperationStatus.Failed;
				Debug.LogError("ResourceCache '" + Key + "' has no Addressables cache reference.");
				FinishLoading();
				return;
			}

			_loading = true;
			object data;
			_loadProgress = GB.Core.Resources.LoadLoadedAsset(_assetsCache, Key, out data, OnLoaded);
			_cache = data as IDataCache;

			if (_loadProgress == null)
			{
				_status = AsyncOperationStatus.Failed;
				_loading = false;
				Debug.LogError("ResourceCache '" + Key + "' could not create a shared Addressables load operation.");
				FinishLoading();
			}
			else if (_loadProgress.IsDone && _status == AsyncOperationStatus.None)
			{
				_status = _loadProgress.Status;
				_loading = false;
				if (_status == AsyncOperationStatus.Succeeded && _cache == null)
				{
					_cache = _loadProgress is GB.Core.Resources.LoadItem item ? item.Result as IDataCache : null;
				}
				FinishLoading();
			}
		}

		private void FinishLoading()
		{
			_loading = false;
			Action callback = OnLoadedFinished;
			OnLoadedFinished = null;
			if (callback != null) callback();
		}

		public void Unload()
		{
			Release();
		}

		public float PercentComplete()
		{
			if (_loadProgress != null)
			{
				return Mathf.Clamp01(_loadProgress.PercentComplete());
			}
			return _status == AsyncOperationStatus.Succeeded ? 1f : 0f;
		}
	}
}
