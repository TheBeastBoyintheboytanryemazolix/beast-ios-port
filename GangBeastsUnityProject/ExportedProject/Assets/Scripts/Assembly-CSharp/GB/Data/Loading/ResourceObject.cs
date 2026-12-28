using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Data.Loading
{
	[Serializable]
	public class ResourceObject
	{
		[SerializeField]
		private string Key;

		[SerializeField]
		private AssetReference _assetsCache;

		[SerializeField]
		private ResourceLoadType _loadType;

		[NonSerialized]
		private object _data;

		[NonSerialized]
		private Action OnLoadedFinished;

		[NonSerialized]
		private bool _loading;

		public AssetReference AssetsCache => _assetsCache;

		public AsyncOperationStatus Status { get; private set; }

		public object Data => _data;

		public bool Loaded => _data != null;

		private void OnLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
			Status = status;
			_data = status == AsyncOperationStatus.Succeeded ? data : null;
			_loading = false;

			if (status != AsyncOperationStatus.Succeeded)
			{
				Debug.LogError("ResourceObject failed to load '" + Key + "': " +
					(item != null ? item.RuntimeKey.ToString() : "<null>"));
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
				_assetsCache.ReleaseAsset();
			}

			_data = null;
			Status = AsyncOperationStatus.None;
			_loading = false;
			OnLoadedFinished = null;
		}

		public void LoadData(Action OnComplete = null)
		{
			if (Loaded)
			{
				if (OnComplete != null) OnComplete();
				return;
			}

			if (_loading)
			{
				if (OnComplete != null) OnLoadedFinished += OnComplete;
				return;
			}

			if (_loadType == ResourceLoadType.None)
			{
				Status = AsyncOperationStatus.Succeeded;
				if (OnComplete != null) OnComplete();
				return;
			}

			if (_assetsCache == null)
			{
				Status = AsyncOperationStatus.Failed;
				Debug.LogError("ResourceObject '" + Key + "' has no Addressables reference.");
				if (OnComplete != null) OnComplete();
				return;
			}

			OnLoadedFinished = OnComplete;
			_loading = true;

			try
			{
				AsyncOperationHandle handle;
				switch (_loadType)
				{
					case ResourceLoadType.ScriptableObject:
						handle = _assetsCache.LoadAssetAsync<ScriptableObject>();
						break;
					case ResourceLoadType.GameObject:
						handle = _assetsCache.LoadAssetAsync<GameObject>();
						break;
					default:
						_loading = false;
						Status = AsyncOperationStatus.Failed;
						OnLoadedFinished = null;
						Debug.LogError("ResourceObject '" + Key + "' has unsupported load type " + _loadType + ".");
						if (OnComplete != null) OnComplete();
						return;
				}

				handle.Completed += operation => OnLoaded(operation.Status, _assetsCache, operation.Result);
			}
			catch (Exception exception)
			{
				_loading = false;
				Status = AsyncOperationStatus.Failed;
				OnLoadedFinished = null;
				Debug.LogException(exception);
				if (OnComplete != null) OnComplete();
			}
		}

		public void Unload()
		{
			Release();
		}

		public ResourceObject()
		{
			_loadType = ResourceLoadType.GameObject;
			Status = AsyncOperationStatus.None;
		}
	}
}
