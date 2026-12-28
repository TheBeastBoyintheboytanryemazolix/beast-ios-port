using GB.Data.Loading;
using GB.Core;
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
			if (_configData != null) return;

			// GBConfig is an entry in the shared Core-Data AddressableDataCache,
			// not a top-level Addressables address. The native loader reads the
			// already-loaded cache through Global.Resources.
			Global global = Global.Instance;
			if (global == null || global.Resources == null) return;
			if (global.Resources.Loading || global.Resources.Status == AsyncOperationStatus.None) return;

			_configData = global.Resources.GetData<GBConfigData>(CONFIG_TAG);
			if (_configData == null)
			{
				Debug.LogError("Error: Couldn't load GBConfig resource from Core-Data.");
			}
		}

		public static string GetVersion()
		{
			GBConfigData config = ConfigData;
			return config != null ? config.GetVersion() : null;
		}
	}
}
