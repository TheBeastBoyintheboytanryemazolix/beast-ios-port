using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Data.Loading
{
	[CreateAssetMenu(fileName = "AddressableDataCache", menuName = "Gang Beasts/Data/Addressable Data Cache", order = 1)]
	public class AddressableDataCache : ScriptableObject, IDataCache, ILoadedAsset, ICompleteTracker
	{
		[Serializable]
		private class AssetData
		{
			public AssetReference Asset;
			public string Key;

			[SerializeField]
			private ResourceLoadType _loadType;

			[NonSerialized]
			public object Cache;

			private bool _loadStarted;
			private AsyncOperationHandle _process;
			private Action<AssetData> _onComplete;

			public bool NeedsLoading => _loadType != ResourceLoadType.None;

			internal float PercentComplete
			{
				get
				{
					if (!_loadStarted || !_process.IsValid())
					{
						return 0f;
					}
					return _process.PercentComplete;
				}
			}

			public bool StartLoad(Action<AssetData> onComplete)
			{
				if (_loadStarted)
				{
					return false;
				}

				_onComplete = onComplete;
				_loadStarted = true;

				switch (_loadType)
				{
					case ResourceLoadType.ScriptableObject:
						if (Asset == null)
						{
							_loadStarted = false;
							_onComplete = null;
							return false;
						}
						_process = Asset.LoadAssetAsync<ScriptableObject>();
						break;

					case ResourceLoadType.GameObject:
						if (Asset == null)
						{
							_loadStarted = false;
							_onComplete = null;
							return false;
						}
						_process = Asset.LoadAssetAsync<GameObject>();
						break;

					default:
						_loadStarted = false;
						_onComplete = null;
						return false;
				}

				if (!_process.IsValid())
				{
					_loadStarted = false;
					_onComplete = null;
					return false;
				}

				_process.Completed += Completed;
				return true;
			}

			public void Unload()
			{
				if (_process.IsValid())
				{
					if (Asset != null)
					{
						Asset.ReleaseAsset();
					}
					else
					{
						Addressables.Release(_process);
					}
				}

				_process = default(AsyncOperationHandle);
				Cache = null;
				_loadStarted = false;
				_onComplete = null;
			}

			private void Completed(AsyncOperationHandle operation)
			{
				if (operation.Status == AsyncOperationStatus.Succeeded)
				{
					Cache = operation.Result;
				}
				else
				{
					Cache = null;
					Debug.LogError("AddressableDataCache failed to load asset '" + Key + "': " + operation.OperationException);
				}

				Action<AssetData> callback = _onComplete;
				_onComplete = null;
				if (callback != null)
				{
					callback(this);
				}
			}
		}

		[SerializeField]
		private List<AssetData> _assets;

		private float _loadTotal;
		private List<AssetData> _loading;
		private bool _unload;
		private bool _unloaded;
		private Action _onCompleteLoading;

		public int Count => _assets != null ? _assets.Count : 0;

		public AssetReference this[string key]
		{
			get
			{
				AssetData data = Find(key);
				return data != null ? data.Asset : null;
			}
		}

		public AssetReference this[int index]
		{
			get
			{
				return _assets != null && index >= 0 && index < _assets.Count
					? _assets[index].Asset
					: null;
			}
		}

		public bool IsDone => _loading == null;

		public AsyncOperationStatus Status
		{
			get
			{
				if (_loading != null) return AsyncOperationStatus.None;
				if (_unloaded) return AsyncOperationStatus.None;
				if (_assets != null)
				{
					for (int i = 0; i < _assets.Count; i++)
					{
						AssetData data = _assets[i];
						if (data != null && data.NeedsLoading && data.Cache == null)
						{
							return AsyncOperationStatus.Failed;
						}
					}
				}
				return AsyncOperationStatus.Succeeded;
			}
		}

		private AssetData Find(string key)
		{
			if (string.IsNullOrEmpty(key) || _assets == null)
			{
				return null;
			}

			for (int i = 0; i < _assets.Count; i++)
			{
				AssetData data = _assets[i];
				if (data != null && string.Equals(data.Key, key, StringComparison.Ordinal))
				{
					return data;
				}
			}

			return null;
		}

		public T GetData<T>(string key) where T : class
		{
			AssetData data = Find(key);
			return data != null ? data.Cache as T : null;
		}

		public T GetData<T>(int index) where T : class
		{
			if (_assets == null || index < 0 || index >= _assets.Count)
			{
				return null;
			}

			return _assets[index] != null ? _assets[index].Cache as T : null;
		}

		public float PercentComplete()
		{
			if (_loading == null)
			{
				return 1f;
			}

			if (_loadTotal <= 0f || _loading.Count == 0)
			{
				return 1f;
			}

			float complete = _loadTotal - _loading.Count;
			for (int i = 0; i < _loading.Count; i++)
			{
				complete += _loading[i] != null ? _loading[i].PercentComplete : 1f;
			}

			return Mathf.Clamp01(complete / _loadTotal);
		}

		public bool Loading()
		{
			return _loading != null;
		}

		public void Unload()
		{
			_unload = true;

			if (_loading != null)
			{
				// Pending operations own their completion callbacks. Mark unload
				// requested and let the final callback release all entries.
				if (_loading.Count > 0)
				{
					return;
				}
				_loading = null;
			}

			if (!_unloaded && _assets != null)
			{
				for (int i = 0; i < _assets.Count; i++)
				{
					if (_assets[i] != null)
					{
						_assets[i].Unload();
					}
				}
				_unloaded = true;
			}

			_onCompleteLoading = null;
			_loadTotal = 0f;
			_unload = false;
		}

		public void LoadData(Action OnComplete = null)
		{
			if (_loading != null)
			{
				if (OnComplete != null)
				{
					_onCompleteLoading += OnComplete;
				}
				return;
			}

			_unload = false;
			_unloaded = false;
			_onCompleteLoading = OnComplete;
			_loading = new List<AssetData>();
			_loadTotal = 0f;

			if (_assets != null)
			{
				for (int i = 0; i < _assets.Count; i++)
				{
					AssetData data = _assets[i];
					if (data == null || !data.NeedsLoading)
					{
						continue;
					}

					_loadTotal += 1f;
					_loading.Add(data);
				}
			}

			if (_loading.Count == 0)
			{
				_loading = null;
				Action complete = _onCompleteLoading;
				_onCompleteLoading = null;
				if (complete != null)
				{
					complete();
				}
				return;
			}

			// Start only after the complete pending set is assembled. A callback
			// may run synchronously for an already-cached Addressables operation.
			AssetData[] pending = _loading.ToArray();
			for (int i = 0; i < pending.Length; i++)
			{
				if (!pending[i].StartLoad(LoadCompleteMark))
				{
					LoadCompleteMark(pending[i]);
				}
			}
		}

		private void LoadCompleteMark(AssetData obj)
		{
			if (_loading == null)
			{
				return;
			}

			_loading.Remove(obj);
			if (_loading.Count != 0)
			{
				return;
			}

			_loading = null;

			if (_unload || _unloaded)
			{
				if (_assets != null)
				{
					for (int i = 0; i < _assets.Count; i++)
					{
						if (_assets[i] != null)
						{
							_assets[i].Unload();
						}
					}
				}
				_unloaded = true;
			}

			Action complete = _onCompleteLoading;
			_onCompleteLoading = null;
			if (complete != null)
			{
				complete();
			}
		}

		public override string ToString()
		{
			return "AddressableDataCache (" + Count + " assets, " + PercentComplete().ToString("P0") + ")";
		}
	}
}
