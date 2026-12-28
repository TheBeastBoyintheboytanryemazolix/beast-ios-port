using Bootstrap;
using CS.CorePlatform;
using CS.CorePlatform.None.Client;
using GB.Data.Loading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Core.Bootstrappers
{
	public class PlatformBootstrapper : Bootstrapper
	{
		public const string PLATFORM_CACHE = "Platform";

		private static bool _startActive;

		private static ICompleteTracker _loadingTracker;

		private static GameObject platformCarrier;

		private static BasePlatformManager newplatform;

		private static bool _dataSetup;

		public static bool IsReady => _dataSetup;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_startActive = false;
			_loadingTracker = null;
			platformCarrier = null;
			newplatform = null;
			_dataSetup = false;
		}

		public static void ForceStart(bool disable)
		{
			if (disable)
			{
				_startActive = false;
				return;
			}
			if (_startActive && _dataSetup) return;

			_startActive = true;
			if (LoadAssets())
			{
				CompleteBootstrap();
			}
			else if (_loadingTracker == null)
			{
				// No platform cache is available in this export. Fall back to
				// the explicit None platform so offline/local startup can proceed.
				SetupNone();
				_dataSetup = true;
			}
		}

		private static void OnResourceLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
			if (status != AsyncOperationStatus.Succeeded)
			{
				Debug.LogError("PlatformBootstrapper failed to load Platform cache; using None platform.");
				_loadingTracker = null;
				SetupNone();
				_dataSetup = true;
				_startActive = true;
				return;
			}

			_loadingTracker = null;
			CompleteBootstrap();
		}

		private static object LoadData(string arg)
		{
			IDataCache cache = GB.Core.Resources.GetCache(PLATFORM_CACHE);
			if (cache == null)
			{
				Debug.LogError("[PLATFORM] LoadData: Failed to get cache | Resources: " + PLATFORM_CACHE);
				return null;
			}

			object data = cache.GetData<object>(arg);
			if (data == null)
			{
				Debug.LogError("[PLATFORM] LoadData: Failed to find data | Key: " + arg + " | Cache: " + PLATFORM_CACHE);
			}
			return data;
		}

		protected override void Bootstrap()
		{
			ForceStart(false);
		}

		private static bool LoadAssets()
		{
			if (GB.Core.Resources.GetCache(PLATFORM_CACHE) != null)
			{
				return true;
			}

			if (_loadingTracker != null)
			{
				return _loadingTracker.IsDone && _loadingTracker.Status == AsyncOperationStatus.Succeeded;
			}

			AssetReference reference = GB.Core.Resources.GetRef(PLATFORM_CACHE);
			if (reference == null)
			{
				Debug.LogError("[PLATFORM] ForceStart: Failed to load data | Data: " + PLATFORM_CACHE + " | Status: no resource reference");
				return false;
			}

			object data;
			_loadingTracker = GB.Core.Resources.LoadLoadedAsset(reference, PLATFORM_CACHE, out data, OnResourceLoaded);
			if (_loadingTracker == null)
			{
				Debug.LogError("[PLATFORM] ForceStart: Failed to create Platform cache load operation.");
				return false;
			}

			return _loadingTracker.IsDone && _loadingTracker.Status == AsyncOperationStatus.Succeeded;
		}

		private static void SetupDataInformation()
		{
			// Resolve the platform data entries now that the Platform cache is ready.
			LoadData("Platform/NetworkData");
			LoadData("Platform/AchievementData");
			LoadData("Platform/StorageData");
			LoadData("Platform/DLCData");
			LoadData("Platform/StatisticsData");
			LoadData("Platform/AgeRatingData");
		}

		private static void SetupObject()
		{
			if (newplatform != null) return;

			GameObject prefab = LoadData("PlatformManager") as GameObject;
			if (prefab == null)
			{
				return;
			}

			platformCarrier = Instantiate(prefab);
			newplatform = platformCarrier != null ? platformCarrier.GetComponent<BasePlatformManager>() : null;
		}

		private static void SetupCSPlatform()
		{
			if (newplatform == null) return;
			newplatform.enabled = true;
		}

		private static void CompleteBootstrap()
		{
			if (_dataSetup) return;
			SetupObject();
			SetupDataInformation();
			if (newplatform != null)
			{
				SetupCSPlatform();
			}
			else
			{
				SetupNone();
			}
			_dataSetup = true;
		}

		private static void SetupNone()
		{
			if (newplatform == null)
			{
				platformCarrier = new GameObject("NonePlatformManager");
				newplatform = platformCarrier.AddComponent<NonePlatformManager>();
			}
			if (newplatform != null)
			{
				newplatform.enabled = true;
				newplatform.PassEntitlement();
			}
		}

		private static void OnOnlineConnectionLost()
		{
		}

		private static void OnLanguageChanged(Locale locale = null)
		{
		}

		public static void PauseGame(bool on)
		{
		}

		public static void OnSystemAwaken()
		{
		}

		private static void PS4OnLanguageChanged()
		{
		}

		private static void XboxOnLanguageChanged()
		{
		}
	}
}
