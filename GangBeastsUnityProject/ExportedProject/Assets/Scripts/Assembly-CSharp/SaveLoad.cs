using System;
using Costumes;
using CS.CorePlatform;
using UnityEngine;

public class SaveLoad : MonoBehaviour
{
	private static Action m_OnLoadComplete;
	private static SaveLoad _instance;
	private SaveDatabase _saveDatabase;
	private CostumeSaveLoad _costumeSaveLoad;

	public static SaveLoad I => _instance;
	public bool HasLoaded => _saveDatabase != null;

	public CostumeSaveLoad CostumeSaveLoad
	{
		get
		{
			if (_costumeSaveLoad == null && _saveDatabase != null)
				_costumeSaveLoad = new CostumeSaveLoad(this, _saveDatabase.CostumeSaveDatabase);
			return _costumeSaveLoad;
		}
	}

	public static event Action OnLoadComplete
	{
		add { m_OnLoadComplete += value; }
		remove { m_OnLoadComplete -= value; }
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		_instance = null;
		m_OnLoadComplete = null;
	}

	public void Awake()
	{
		_instance = this;
		Load();
	}

	public void OnDestroy()
	{
		if (_instance == this) _instance = null;
	}

	public void Save()
	{
		if (_saveDatabase == null) return;
		BasePlatformManager platform = BasePlatformManager.Instance;
		if (platform == null || platform.StorageDisabled) return;
		platform.Save("costumes.dat", JsonUtility.ToJson(_saveDatabase), true);
	}

	public void Load()
	{
		string json = null;
		BasePlatformManager platform = BasePlatformManager.Instance;
		if (platform != null && !platform.StorageDisabled)
		{
			// Native storage API returns the serialized database through ref data.
			platform.Load("costumes.dat", ref json, true);
		}

		if (!string.IsNullOrEmpty(json))
		{
			try
			{
				_saveDatabase = JsonUtility.FromJson<SaveDatabase>(json);
			}
			catch (Exception exception)
			{
				Debug.LogWarning("[SaveLoad] Could not deserialize costumes.dat: " + exception.Message);
				_saveDatabase = null;
			}
		}

		if (_saveDatabase == null) _saveDatabase = new SaveDatabase();
		if (_saveDatabase.CostumeSaveDatabase == null)
			_saveDatabase.CostumeSaveDatabase = new CostumeSaveDatabase();

		if (_costumeSaveLoad != null)
			_costumeSaveLoad.Reload(this, _saveDatabase.CostumeSaveDatabase);

		Action callback = m_OnLoadComplete;
		if (callback != null) callback();
	}
}
