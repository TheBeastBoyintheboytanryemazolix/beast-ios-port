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

			Action callback = OnLoadedFinished;
			OnLoadedFinished = null;
			if (callback != null) callback();
		}

		public void Release()
		{
			if (_assetsCache != null)
			{
				GB.Core.Resources.Release(_assetsCache);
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
			object data;
			ICompleteTracker progress;

			switch (_loadType)
			{
				case ResourceLoadType.ScriptableObject:
					progress = GB.Core.Resources.Load<ScriptableObject>(_assetsCache, Key, out data, OnLoaded);
					break;
				case ResourceLoadType.GameObject:
					progress = GB.Core.Resources.Load<GameObject>(_assetsCache, Key, out data, OnLoaded);
					break;
				default:
					_loading = false;
					Status = AsyncOperationStatus.Failed;
					OnLoadedFinished = null;
					Debug.LogError("ResourceObject '" + Key + "' has unsupported load type " + _loadType + ".");
					if (OnComplete != null) OnComplete();
					return;
			}

			_data = data;
			if (progress == null)
			{
				_loading = false;
				Status = AsyncOperationStatus.Failed;
				Debug.LogError("ResourceObject '" + Key + "' could not create a shared load operation.");
				Action callback = OnLoadedFinished;
				OnLoadedFinished = null;
				if (callback != null) callback();
			}
			else if (progress.IsDone && Status == AsyncOperationStatus.None)
			{
				Status = progress.Status;
				_loading = false;
				if (progress.Status != AsyncOperationStatus.Succeeded) _data = null;
				Action callback = OnLoadedFinished;
				OnLoadedFinished = null;
				if (callback != null) callback();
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
