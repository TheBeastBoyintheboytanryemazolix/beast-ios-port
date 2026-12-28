using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Data.Loading
{
	public class ResourceLoader : MonoBehaviour
	{
		[SerializeField]
		private ResourceCache _resource;

		public IDataCache Cache => _resource != null ? _resource.Cache : null;

		public bool Loading => _resource != null && _resource.Loading();

		public AsyncOperationStatus Status => _resource != null ? _resource.Status : AsyncOperationStatus.Failed;

		public AssetReference this[int index] => _resource != null ? _resource[index] : null;

		public AssetReference this[string key] => _resource != null ? _resource[key] : null;

		private void Awake()
		{
			if (_resource == null)
			{
				return;
			}

			// The native implementation starts the cache only when it is idle
			// and has not already reached a non-None operation status.
			if (!_resource.Loading() && _resource.Status == AsyncOperationStatus.None)
			{
				_resource.LoadData();
			}
		}

		private void OnDestroy()
		{
			if (_resource != null)
			{
				_resource.Release();
			}
		}

		public T GetData<T>(string key) where T : class
		{
			return _resource != null ? _resource.GetData<T>(key) : null;
		}

		public T GetData<T>(int index) where T : class
		{
			return _resource != null ? _resource.GetData<T>(index) : null;
		}
	}
}
