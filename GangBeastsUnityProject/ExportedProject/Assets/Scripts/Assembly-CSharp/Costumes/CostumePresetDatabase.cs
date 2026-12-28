using System;
using System.Collections.Generic;
using UnityEngine;

namespace Costumes
{
	[Serializable]
	public class CostumePresetDatabase : ScriptableObject
	{
		[Serializable]
		public class CostumePreset
		{
			public bool Unlocked;

			public bool Unlockable;

			public DLC_NAME[] DlcUnlocks;

			public string[] achievementUnlocks;

			public CostumeSaveEntry CostumeSaveEntry;
		}

		[SerializeField]
		public List<CostumePreset> CostumePresets;

		public void AddNewCostumePreset()
		{
			if (CostumePresets == null) CostumePresets = new List<CostumePreset>();
			CostumePresets.Add(new CostumePreset
			{
				Unlocked = false,
				Unlockable = true,
				CostumeSaveEntry = new CostumeSaveEntry()
			});
		}

		public void AddCostumePreset(CostumeSaveEntry costumeSaveEntry)
		{
			if (costumeSaveEntry == null) return;
			if (CostumePresets == null) CostumePresets = new List<CostumePreset>();
			CostumePresets.Add(new CostumePreset
			{
				Unlocked = true,
				Unlockable = false,
				CostumeSaveEntry = new CostumeSaveEntry(costumeSaveEntry)
			});
		}

		public void RemovePresetAtIndex(int index)
		{
			if (CostumePresets != null && index >= 0 && index < CostumePresets.Count)
			{
				CostumePresets.RemoveAt(index);
			}
		}

		public List<CostumeSaveEntry> GetUnlockedPresetCostumeSaveObjects()
		{
			List<CostumeSaveEntry> result = new List<CostumeSaveEntry>();
			if (CostumePresets == null) return result;
			for (int i = 0; i < CostumePresets.Count; i++)
			{
				CostumePreset preset = CostumePresets[i];
				if (preset != null && preset.Unlocked && preset.CostumeSaveEntry != null)
				{
					result.Add(new CostumeSaveEntry(preset.CostumeSaveEntry));
				}
			}
			return result;
		}

		public CostumeSaveEntry GetCostumeByPresetName(string name)
		{
			if (CostumePresets == null || string.IsNullOrEmpty(name)) return null;
			for (int i = 0; i < CostumePresets.Count; i++)
			{
				CostumePreset preset = CostumePresets[i];
				if (preset != null && preset.CostumeSaveEntry != null &&
					string.Equals(preset.CostumeSaveEntry.Name, name, StringComparison.Ordinal))
				{
					return new CostumeSaveEntry(preset.CostumeSaveEntry);
				}
			}
			return null;
		}

		public int MoveObject(int index, int newIndex)
		{
			if (CostumePresets == null || index < 0 || index >= CostumePresets.Count) return -1;
			newIndex = Mathf.Clamp(newIndex, 0, CostumePresets.Count - 1);
			CostumePreset preset = CostumePresets[index];
			CostumePresets.RemoveAt(index);
			CostumePresets.Insert(newIndex, preset);
			return newIndex;
		}
	}
}
