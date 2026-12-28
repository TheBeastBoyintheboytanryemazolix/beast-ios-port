using System;
using System.Collections;
using System.Collections.Generic;
using GB.Data.Loading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Core
{
	public static class Resources
	{
		public delegate void OnLoaded(AsyncOperationStatus status, AssetReference item, object data);

		public abstract class LoadItem : ICompleteTracker
		{
			public string Key;
			private int _references;
			public AssetReference Reference;
			public OnLoaded itemLoaded;
			public object Result;
			internal AsyncOperationStatus _finishedLoading;
			protected AsyncOperationHandle _loadHandle;
			internal Action<LoadItem> completed;

			public int References
			{
				get => _references;
				set => _references = Mathf.Max(0, value);
			}

			public AsyncOperationStatus Status => _finishedLoading;
			public bool IsDone => _finishedLoading != AsyncOperationStatus.None;

			internal LoadItem(AssetReference reference)
			{
				Reference = reference;
				_finishedLoading = AsyncOperationStatus.None;
			}

			internal LoadItem()
			{
				_finishedLoading = AsyncOperationStatus.None;
			}

			protected abstract AsyncOperationHandle Load();

			internal virtual void Unload()
			{
				if (Reference != null)
				{
					Reference.ReleaseAsset();
				}
				else if (_loadHandle.IsValid())
				{
					Addressables.Release(_loadHandle);
				}
				_loadHandle = default(AsyncOperationHandle);
				Result = null;
				_finishedLoading = AsyncOperationStatus.None;
			}

			protected virtual void OnLoadedFinished(AsyncOperationHandle operation)
			{
				_finishedLoading = operation.Status;
				Result = operation.Status == AsyncOperationStatus.Succeeded ? operation.Result : null;

				OnLoaded callback = itemLoaded;
				itemLoaded = null;
				if (callback != null)
				{
					callback(_finishedLoading, Reference, Result);
				}

				Action<LoadItem> done = completed;
				if (done != null)
				{
					done(this);
				}
			}

			internal void BeginLoad()
			{
				try
				{
					_loadHandle = Load();
					if (!_loadHandle.IsValid())
					{
						_finishedLoading = AsyncOperationStatus.Failed;
						OnLoaded callback = itemLoaded;
						itemLoaded = null;
						if (callback != null) callback(_finishedLoading, Reference, null);
						Action<LoadItem> done = completed;
						if (done != null) done(this);
						return;
					}

					if (_loadHandle.IsDone)
					{
						OnLoadedFinished(_loadHandle);
					}
					else
					{
						_loadHandle.Completed += OnLoadedFinished;
					}
				}
				catch (Exception exception)
				{
					_finishedLoading = AsyncOperationStatus.Failed;
					Debug.LogException(exception);
					OnLoaded callback = itemLoaded;
					itemLoaded = null;
					if (callback != null) callback(_finishedLoading, Reference, null);
					Action<LoadItem> done = completed;
					if (done != null) done(this);
				}
			}

			public abstract float PercentComplete();
		}

		private class LoadObject<T> : LoadItem where T : UnityEngine.Object
		{
			internal LoadObject(AssetReference reference) : base(reference)
			{
			}

			protected override AsyncOperationHandle Load()
			{
				return Reference.LoadAssetAsync<T>();
			}

			public override float PercentComplete()
			{
				return _finishedLoading != AsyncOperationStatus.None
					? 1f
					: (_loadHandle.IsValid() ? _loadHandle.PercentComplete : 0f);
			}
		}

		private class LoadAddress<T> : LoadItem where T : UnityEngine.Object
		{
			internal LoadAddress(string key) : base()
			{
				Key = key;
			}

			protected override AsyncOperationHandle Load()
			{
				return Addressables.LoadAssetAsync<T>(Key);
			}

			public override float PercentComplete()
			{
				return _finishedLoading != AsyncOperationStatus.None
					? 1f
					: (_loadHandle.IsValid() ? _loadHandle.PercentComplete : 0f);
			}
		}

		private class LoadLoadedItem : LoadItem
		{
			internal LoadLoadedItem(AssetReference reference) : base(reference)
			{
			}

			protected override AsyncOperationHandle Load()
			{
				return Reference.LoadAssetAsync<ScriptableObject>();
			}

			protected override void OnLoadedFinished(AsyncOperationHandle operation)
			{
				if (operation.Status == AsyncOperationStatus.Succeeded &&
					operation.Result is ILoadedAsset loadedAsset)
				{
					Result = operation.Result;
					loadedAsset.LoadData(() => CompleteLoadedOperation(operation, loadedAsset));
					return;
				}

				base.OnLoadedFinished(operation);
			}

			private void CompleteLoadedOperation(AsyncOperationHandle operation, ILoadedAsset loadedAsset)
			{
				AsyncOperationStatus loadedStatus = loadedAsset.Status;
				_finishedLoading = loadedStatus == AsyncOperationStatus.None ? operation.Status : loadedStatus;
				Result = _finishedLoading == AsyncOperationStatus.Succeeded ? operation.Result : null;

				OnLoaded callback = itemLoaded;
				itemLoaded = null;
				if (callback != null)
				{
					callback(_finishedLoading, Reference, Result);
				}

				Action<LoadItem> done = completed;
				if (done != null) done(this);
			}

			internal override void Unload()
			{
				if (Result is ILoadedAsset loadedAsset)
				{
					loadedAsset.Unload();
				}
				base.Unload();
			}

			public override float PercentComplete()
			{
				if (_finishedLoading != AsyncOperationStatus.None)
				{
					return 1f;
				}
				if (Result is ICompleteTracker tracker)
				{
					return Mathf.Clamp01(tracker.PercentComplete());
				}
				return _loadHandle.IsValid() ? _loadHandle.PercentComplete : 0f;
			}
		}

		private static int _loading;
		private static List<LoadItem> _assetList = new List<LoadItem>();

		public static IReadOnlyList<LoadItem> DebugRawAssets => _assetList;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			Purge();
			_assetList = new List<LoadItem>();
			_loading = 0;
		}

		private static List<LoadItem> Items
		{
			get
			{
				if (_assetList == null) _assetList = new List<LoadItem>();
				return _assetList;
			}
		}

		private static LoadItem FindByKey(string key)
		{
			if (string.IsNullOrEmpty(key)) return null;
			List<LoadItem> items = Items;
			for (int i = 0; i < items.Count; i++)
			{
				if (items[i] != null && string.Equals(items[i].Key, key, StringComparison.Ordinal))
				{
					return items[i];
				}
			}
			return null;
		}

		private static LoadItem FindByReference(AssetReference reference)
		{
			if (reference == null) return null;
			List<LoadItem> items = Items;
			for (int i = 0; i < items.Count; i++)
			{
				LoadItem item = items[i];
				if (item != null && item.Reference == reference)
				{
					return item;
				}
			}
			return null;
		}

		public static object Get(string key)
		{
			LoadItem item = FindByKey(key);
			return item != null ? item.Result : null;
		}

		public static AssetReference GetRef(string key)
		{
			LoadItem item = FindByKey(key);
			return item != null ? item.Reference : null;
		}

		public static IDataCache GetCache(string key)
		{
			return Get(key) as IDataCache;
		}

		private static ICompleteTracker AddReference(LoadItem item, out object data, OnLoaded onLoaded)
		{
			data = null;
			if (item == null) return null;

			item.References++;
			data = item.Result;

			if (item.IsDone)
			{
				if (onLoaded != null)
				{
					onLoaded(item.Status, item.Reference, item.Result);
				}
				return item;
			}

			if (onLoaded != null)
			{
				item.itemLoaded += onLoaded;
			}

			if (item.References == 1)
			{
				StartItem(item, null);
			}
			return item;
		}

		private static void StartItem(LoadItem item, OnLoaded onLoaded)
		{
			if (item == null) return;
			if (onLoaded != null) item.itemLoaded += onLoaded;

			_loading++;
			item.completed += OnLoadItemCompleted;
			item.BeginLoad();
		}

		private static void OnLoadItemCompleted(LoadItem item)
		{
			if (item != null)
			{
				item.completed -= OnLoadItemCompleted;
			}
			_loading = Mathf.Max(0, _loading - 1);
		}

		public static ICompleteTracker Load<T>(AssetReference reference, string key, out object data, OnLoaded onLoaded = null)
			where T : UnityEngine.Object
		{
			data = null;
			if (reference == null) return null;

			LoadItem item = FindByKey(key) ?? FindByReference(reference);
			if (item == null)
			{
				item = new LoadObject<T>(reference);
				item.Key = key;
				Items.Add(item);
			}
			else if (item.Key == null)
			{
				item.Key = key;
			}

			return AddReference(item, out data, onLoaded);
		}

		public static ICompleteTracker LoadLoadedAsset(AssetReference reference, string key, out object data, OnLoaded onLoaded = null)
		{
			data = null;
			if (reference == null) return null;

			LoadItem item = FindByKey(key) ?? FindByReference(reference);
			if (item == null)
			{
				item = new LoadLoadedItem(reference);
				item.Key = key;
				Items.Add(item);
			}
			else if (item.Key == null)
			{
				item.Key = key;
			}

			return AddReference(item, out data, onLoaded);
		}

		public static ICompleteTracker LoadLoadedAsset(string key, out object data, OnLoaded onLoaded = null)
		{
			data = null;
			AssetReference reference = GetRef(key);
			if (reference == null)
			{
				Global global = Global.Instance;
				if (global != null && global.Resources != null)
				{
					reference = global.Resources[key];
				}
			}
			return LoadLoadedAsset(reference, key, out data, onLoaded);
		}

		public static ICompleteTracker Load<T>(string key, out object data, OnLoaded onLoaded = null)
			where T : UnityEngine.Object
		{
			data = null;
			if (string.IsNullOrEmpty(key)) return null;

			LoadItem item = FindByKey(key);
			if (item == null)
			{
				AssetReference reference = GetRef(key);
				if (reference == null)
				{
					Global global = Global.Instance;
					if (global != null && global.Resources != null)
					{
						reference = global.Resources[key];
					}
				}
				item = reference != null ? (LoadItem)new LoadObject<T>(reference) : new LoadAddress<T>(key);
				item.Key = key;
				Items.Add(item);
			}
			else if (item.Key == null)
			{
				item.Key = key;
			}

			return AddReference(item, out data, onLoaded);
		}

		private static void OnItemLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
			LoadItem loadItem = FindByReference(item);
			if (loadItem == null) return;

			loadItem.Result = status == AsyncOperationStatus.Succeeded ? data : null;
			loadItem._finishedLoading = status;
		}

		public static float LoadPercent()
		{
			List<LoadItem> items = Items;
			if (items.Count == 0) return 1f;

			float total = 0f;
			for (int i = 0; i < items.Count; i++)
			{
				total += items[i] != null ? items[i].PercentComplete() : 1f;
			}
			return Mathf.Clamp01(total / items.Count);
		}

		private static void RemoveReference(LoadItem item)
		{
			if (item == null) return;
			item.References = Mathf.Max(0, item.References - 1);
			if (item.References != 0) return;

			Items.Remove(item);
			item.Unload();
		}

		public static void Release(AssetReference reference)
		{
			RemoveReference(FindByReference(reference));
		}

		public static void Release(string key)
		{
			RemoveReference(FindByKey(key));
		}

		public static bool Loading()
		{
			return _loading > 0;
		}

		private static IEnumerator WaitForLoad()
		{
			while (Loading()) yield return null;
		}

		public static void Purge()
		{
			if (_assetList == null) return;

			for (int i = _assetList.Count - 1; i >= 0; i--)
			{
				LoadItem item = _assetList[i];
				if (item != null) item.Unload();
			}
			_assetList.Clear();
			_loading = 0;
		}
	}
}
