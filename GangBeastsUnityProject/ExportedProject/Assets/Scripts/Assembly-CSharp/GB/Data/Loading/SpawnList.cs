using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Data.Loading
{
	[CreateAssetMenu(fileName = "SpawnList", menuName = "Gang Beasts/Data/Spawn List", order = 1)]
	public class SpawnList : ScriptableObject, ILoadedAsset, ICompleteTracker, IDataRegister
	{
		public enum SpawnType
		{
			Object = 0,
			Actor = 1
		}

		[Serializable]
		public struct SpawnInfo
		{
			public SpawnType Type;

			public GameObject Item;

			public Vector3 Offset;

			public bool RandomRotate;
		}

		[SerializeField]
		private GameObject _winItem;

		[SerializeField]
		private SpawnInfo[] _spawnables;

		public GameObject WinItem => _winItem;

		public SpawnInfo[] Spawnables => _spawnables;

		public bool IsDone => true;

		public AsyncOperationStatus Status => AsyncOperationStatus.Succeeded;

		public void LoadData(Action OnComplete = null)
		{
			// Native implementation is intentionally synchronous and empty.
		}

		public void Register()
		{
			if (_spawnables == null) return;
			for (int i = 0; i < _spawnables.Length; i++)
			{
				GameObject prefab = _spawnables[i].Item;
				if (prefab != null) ClientScene.RegisterPrefab(prefab);
			}
		}

		public void Unregister()
		{
			if (_spawnables == null) return;
			for (int i = 0; i < _spawnables.Length; i++)
			{
				GameObject prefab = _spawnables[i].Item;
				if (prefab != null) ClientScene.UnregisterPrefab(prefab);
			}
		}

		public bool Loading()
		{
			return false;
		}

		public void Unload()
		{
		}

		public float PercentComplete()
		{
			return 1f;
		}
	}
}
