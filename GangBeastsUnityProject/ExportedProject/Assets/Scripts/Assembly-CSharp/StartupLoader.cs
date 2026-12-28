using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Costumes;
using GB.Setup;
using GB.Core.Bootstrappers;
using CS.CorePlatform;

public class StartupLoader : MonoBehaviour
{
	[Serializable]
	public class StringEvent : UnityEvent
	{
	}

	private enum LoadType
	{
		Platform = 0,
		Load = 1
	}

	[SerializeField]
	public StringEvent PassedEvent;

	[SerializeField]
	public StringEvent DemoEvent;

	[SerializeField]
	private Slider _loadBar;

	private Coroutine _checkerLooper;

	[SerializeField]
	private LoadType _loadType;

	[SerializeField]
	private bool _loadDataOnEnable;

	private bool _loadedSaveData;

	private bool _passed;

	[SerializeField]
	private bool _runOnLobbySetup;

	private void OnEnable()
		{

			_passed = false;
			if (_loadDataOnEnable && SaveLoad.I != null && !SaveLoad.I.HasLoaded)
				SaveLoad.I.Load();

			SaveLoad.OnLoadComplete += CheckReady;
			CostumePool.OnPoolLoaded += CheckReady;
			GlobalSceneLoader.OnStoppedBeforeMenu += CheckReady;

			CheckReady();
			if (!_passed) _checkerLooper = StartCoroutine(ReadyChecker());
		}

	private void GotEntitlement(bool effect)
		{

			CheckReady();
		}

	private void OnDisable()
		{

			SaveLoad.OnLoadComplete -= CheckReady;
			CostumePool.OnPoolLoaded -= CheckReady;
			GlobalSceneLoader.OnStoppedBeforeMenu -= CheckReady;
			if (_checkerLooper != null)
			{
				StopCoroutine(_checkerLooper);
				_checkerLooper = null;
			}
		}

	private IEnumerator ReadyChecker()
		{

			while (!_passed)
			{
				CheckReady();
				if (!_passed) yield return new WaitForSeconds(1f);
			}
		}

	private bool Ready()
		{

			bool platformReady = PlatformBootstrapper.IsReady;
			bool resourcesReady = GlobalSceneLoader.Instance != null && GlobalSceneLoader.Instance.StartResourcesLoaded;
			CostumePool pool = CostumePool.I;
			bool costumesReady = pool != null && !pool.IsLoading;
			SaveLoad save = SaveLoad.I;
			bool saveReady = save != null && save.HasLoaded;
			_loadedSaveData = saveReady;

			int readyCount = 0;
			if (platformReady) readyCount++;
			if (resourcesReady) readyCount++;
			if (costumesReady) readyCount++;
			if (saveReady) readyCount++;

			int total = 4;
			if (_loadType == LoadType.Load)
			{
				BasePlatformManager manager = BasePlatformManager.Instance;
				bool storageReady = manager == null || (!manager.IsLocalLoading && !manager.IsLoadBlocked);
				bool entitlementReady = manager == null ||
					(BasePlatformManager.EntitlementChecked && BasePlatformManager.HasEntitlement);
				if (storageReady) readyCount++;
				if (entitlementReady) readyCount++;
				total = 6;
			}

			bool lobbyReady = !_runOnLobbySetup || BasePlatformManager.GameSetup;
			if (_runOnLobbySetup)
			{
				total++;
				if (lobbyReady) readyCount++;
			}

			if (_loadBar != null) _loadBar.value = Mathf.Clamp01((float)readyCount / total);
			return readyCount == total && lobbyReady;
		}

	public void CheckReady()
		{

			if (_passed || !Ready()) return;
			_passed = true;
			if (_checkerLooper != null)
			{
				StopCoroutine(_checkerLooper);
				_checkerLooper = null;
			}
			StartupEvent();
		}

	private void StartGame()
	{
	}

	private void StartupEvent()
		{

			if (PassedEvent != null) PassedEvent.Invoke();
		}

	private void PS4OldSaveLayoutChange(string[] obj)
	{
	}
}
