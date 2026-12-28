using System;
using System.Collections.Generic;
using GB.Data.Loading;
using GB.Networking.Utils.Spawn;
using UnityEngine;

namespace GB.Game.Data
{
	[Serializable]
	[CreateAssetMenu(fileName = "RumbleData", menuName = "Gang Beasts/Data/Game/Rumble Data", order = 1)]
	public class RumbleData : ScriptableObject, IDataRegister
	{
		[SerializeField]
		public List<GameObject> beastTypePref;

		[SerializeField]
		public List<int> fallbackColourIndex;

		[SerializeField]
		public List<GBSpawnPoint.SpawnPointTypes> fallbackSpawnLocations;

		[SerializeField]
		public List<string> fallbackCostumes;

		[SerializeField]
		public float spawnTime;

		[SerializeField]
		public List<BeastSetup> beasts;

		[SerializeField]
		public string overCode;

		[SerializeField]
		public Color overColour;

		public int GetRandomColour()
		{
			if (fallbackColourIndex == null || fallbackColourIndex.Count == 0) return 0;
			return fallbackColourIndex[UnityEngine.Random.Range(0, fallbackColourIndex.Count)];
		}

		public int GetRandomSpawn()
		{
			if (fallbackSpawnLocations == null || fallbackSpawnLocations.Count == 0) return 0;
			return (int)fallbackSpawnLocations[UnityEngine.Random.Range(0, fallbackSpawnLocations.Count)];
		}

		public string GetRandomCostume()
		{
			if (fallbackCostumes == null || fallbackCostumes.Count == 0) return null;
			return fallbackCostumes[UnityEngine.Random.Range(0, fallbackCostumes.Count)];
		}

		public GameObject GetSpawnObject(int type)
		{
			if (beastTypePref == null || beastTypePref.Count == 0) return null;
			if (type >= 0 && type < beastTypePref.Count) return beastTypePref[type];
			return beastTypePref[0];
		}

		public void Register()
		{
			if (beastTypePref == null) return;
			for (int i = 0; i < beastTypePref.Count; i++)
			{
				GameObject prefab = beastTypePref[i];
				if (prefab != null) NetObjectRegistery.Register(prefab);
			}
		}

		public void Unregister()
		{
			if (beastTypePref == null) return;
			for (int i = 0; i < beastTypePref.Count; i++)
			{
				GameObject prefab = beastTypePref[i];
				if (prefab != null) NetObjectRegistery.Unregister(prefab);
			}
		}
	}
}
