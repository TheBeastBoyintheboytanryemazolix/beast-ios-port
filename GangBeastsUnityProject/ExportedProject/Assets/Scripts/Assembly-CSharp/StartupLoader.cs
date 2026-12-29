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
		// The boot-scene GlobalSceneLoader is destroyed when LoadMenu switches
		// to the menu scene. Do not use its Instance as a menu readiness gate:
		// the native StartupLoader.Ready implementation does not depend on it.
		BasePlatformManager manager = BasePlatformManager.Instance;
		bool platformReady = PlatformBootstrapper.IsReady;
		bool managerReady = manager != null;

		int readyCount = 0;
		int total;

		if (_loadType == LoadType.Load)
		{
			SaveLoad save = SaveLoad.I;
			CostumePool pool = CostumePool.I;
			bool saveReady = save != null && save.HasLoaded;
			bool costumesReady = pool != null && !pool.IsLoading;
			bool storageReady = managerReady && !manager.IsLocalLoading && !manager.IsLoadBlocked;
			bool entitlementReady = managerReady &&
				BasePlatformManager.EntitlementChecked && BasePlatformManager.HasEntitlement;

			if (platformReady) readyCount++;
			if (managerReady) readyCount++;
			if (saveReady) readyCount++;
			if (costumesReady) readyCount++;
			if (storageReady) readyCount++;
			if (entitlementReady) readyCount++;
			total = 6;
		}
		else
		{
			bool entitlementChecked = managerReady && BasePlatformManager.EntitlementChecked;
			bool entitlementReady = managerReady && BasePlatformManager.HasEntitlement;

			if (platformReady) readyCount++;
			if (managerReady) readyCount++;
			if (entitlementChecked) readyCount++;
			if (entitlementReady) readyCount++;
			total = 4;
		}

		bool lobbyReady = !_runOnLobbySetup || BasePlatformManager.GameSetup;
		if (_runOnLobbySetup)
		{
			total++;
			if (lobbyReady) readyCount++;
		}

		if (_loadBar != null)
		{
			_loadBar.value = Mathf.Clamp01((float)readyCount / total);
		}

		_loadedSaveData = _loadType == LoadType.Load && SaveLoad.I != null && SaveLoad.I.HasLoaded;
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
