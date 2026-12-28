using System.Collections;
using GB.Data.Loading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Core
{
	public class LoadResourceTask<T> : IEnumerator, ICompleteTracker where T : UnityEngine.Object
	{
		private bool _started;
		private T _data;
		private ICompleteTracker _loadProgress;
		private AsyncOperationStatus _status;
		private AssetReference _reference;
		private string _key;

		public T Result => _data;
		public AsyncOperationStatus Status => _status;
		public AssetReference AssetRef => _reference;
		public string Key => _key;
		public object Current => null;
		public bool IsDone => _status != AsyncOperationStatus.None;

		public LoadResourceTask(AssetReference reference, string key = null, bool startNow = true)
		{
			_reference = reference;
			_key = key ?? (reference != null && reference.RuntimeKey != null ? reference.RuntimeKey.ToString() : null);
			_status = AsyncOperationStatus.None;
			if (startNow) Start();
		}

		public LoadResourceTask(string key, bool startNow = true)
		{
			_key = key;
			_status = AsyncOperationStatus.None;
			if (startNow) Start();
		}

		public bool MoveNext()
		{
			if (!_started)
			{
				Start();
			}
			if (_loadProgress != null && _loadProgress.IsDone && _status == AsyncOperationStatus.None)
			{
				_status = _loadProgress.Status;
				if (_status == AsyncOperationStatus.Succeeded && _data == null &&
					_loadProgress is Resources.LoadItem item)
				{
					_data = item.Result as T;
				}
			}
			return !IsDone;
		}

		public void Reset()
		{
		}

		private void Start()
		{
			if (_started) return;
			_started = true;

			if (_reference == null && !string.IsNullOrEmpty(_key))
			{
				Global global = Global.Instance;
				if (global != null && global.Resources != null)
				{
					_reference = global.Resources[_key];
				}
			}

			if (_reference == null)
			{
				Global global = Global.Instance;
				if (global != null && global.Resources != null &&
					(global.Resources.Loading || global.Resources.Status == AsyncOperationStatus.None))
				{
					// Give the shared Core-Data cache time to resolve keys stored in
					// DataList. Keys absent from that list are loaded by address below.
					_started = false;
					return;
				}
			}

			object data;
			_loadProgress = _reference != null
				? Resources.Load<T>(_reference, _key, out data, OnLoaded)
				: Resources.Load<T>(_key, out data, OnLoaded);
			if (data is T loaded)
			{
				_data = loaded;
			}

			if (_loadProgress == null)
			{
				_status = AsyncOperationStatus.Failed;
				Debug.LogError("LoadResourceTask could not start loading '" + _key + "'.");
				return;
			}

			if (_loadProgress.IsDone && _status == AsyncOperationStatus.None)
			{
				_status = _loadProgress.Status;
				if (_status != AsyncOperationStatus.Succeeded)
				{
					_data = null;
				}
			}
		}

		private void OnLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
			_status = status;
			_data = status == AsyncOperationStatus.Succeeded && data is T loaded ? loaded : null;
		}

		public float PercentComplete()
		{
			if (_loadProgress != null)
			{
				return Mathf.Clamp01(_loadProgress.PercentComplete());
			}
			return IsDone ? 1f : 0f;
		}
	}
}
