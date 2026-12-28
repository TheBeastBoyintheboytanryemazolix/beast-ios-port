using GB.Data.Loading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Config
{
	public class GBConfigResourceLoader : MonoBehaviour
	{
		public const string CONFIG_TAG = "GBConfig";
		public static GBConfigData _configData;
		public static string RegionVersion;

		public static GBConfigData ConfigData
		{
			get
			{
				if (_configData == null)
				{
					LoadData();
				}
				return _configData;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_configData = null;
			RegionVersion = null;
		}

		public void Awake()
		{
			if (_configData == null)
			{
				LoadData();
			}
		}

		private static void OnConfigLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
			if (status == AsyncOperationStatus.Succeeded)
			{
				_configData = data as GBConfigData;
			}
			else
			{
				_configData = null;
			}

			if (_configData == null)
			{
				Debug.LogError("Error: Couldn't load GBConfig resource");
			}
		}

		private static void LoadData()
		{
			if (_configData != null)
			{
				return;
			}

			object data;
			ICompleteTracker tracker = GB.Core.Resources.Load<GBConfigData>(CONFIG_TAG, out data, OnConfigLoaded);
			_configData = data as GBConfigData;

			if (tracker == null)
			{
				Debug.LogError("Error: Couldn't load GBConfig resource");
			}
			else if (tracker.IsDone && tracker.Status != AsyncOperationStatus.Succeeded)
			{
				_configData = null;
				Debug.LogError("Error: Couldn't load GBConfig resource");
			}
		}

		public static string GetVersion()
		{
			GBConfigData config = ConfigData;
			return config != null ? config.GetVersion() : null;
		}
	}
}
