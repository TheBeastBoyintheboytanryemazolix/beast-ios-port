using System;
using System.Linq;

namespace Costumes
{
	[Serializable]
	public struct CostumeSaveEntryStruct
	{
		public struct CostumeCloudDataStruct
		{
			public string id;

			public string code;

			public string data;

			public string timestamp;

			public CostumeCloudDataStruct(CostumeCloudSaveLoad.CostumeCloudData cloudData)
			{
				id = cloudData != null ? cloudData.id : null;
				code = cloudData != null ? cloudData.code : null;
				data = cloudData != null ? cloudData.data : null;
				timestamp = cloudData != null ? cloudData.timestamp : null;
			}

			public bool IsEmpty()
			{
				return string.IsNullOrEmpty(id) && string.IsNullOrEmpty(code) &&
					string.IsNullOrEmpty(data) && string.IsNullOrEmpty(timestamp);
			}

			public bool Equals(CostumeCloudDataStruct other)
			{
				return string.Equals(id, other.id, StringComparison.Ordinal) &&
					string.Equals(code, other.code, StringComparison.Ordinal) &&
					string.Equals(data, other.data, StringComparison.Ordinal) &&
					string.Equals(timestamp, other.timestamp, StringComparison.Ordinal);
			}

			public override bool Equals(object other)
			{
				return other is CostumeCloudDataStruct value && Equals(value);
			}

			public static bool Equal(CostumeCloudDataStruct data1, CostumeCloudDataStruct data2)
			{
				return data1.Equals(data2);
			}

			public override int GetHashCode()
			{
				unchecked { int hash = 17; hash = hash * 31 + (id == null ? 0 : id.GetHashCode()); hash = hash * 31 + (code == null ? 0 : code.GetHashCode()); hash = hash * 31 + (data == null ? 0 : data.GetHashCode()); return hash * 31 + (timestamp == null ? 0 : timestamp.GetHashCode()); }
			}

			public static bool operator ==(CostumeCloudDataStruct data1, CostumeCloudDataStruct data2)
			{
				return data1.Equals(data2);
			}

			public static bool operator !=(CostumeCloudDataStruct data1, CostumeCloudDataStruct data2)
			{
				return !data1.Equals(data2);
			}
		}

		public int Version;

		public string Name;

		public string Voice;

		public CostumeCloudDataStruct CloudData;

		public CostumeSaveEntry.CostumeSaveItem[] CostumeSaveItems;

		public CostumeSaveEntryStruct(CostumeSaveEntry entry)
		{
			Version = entry != null ? entry.Version : 1;
			Name = entry != null ? entry.Name : null;
			Voice = entry != null ? entry.Voice : null;
			CloudData = new CostumeCloudDataStruct(entry != null ? entry.CloudData : null);
			CostumeSaveItems = entry != null && entry.CostumeSaveItemList != null
				? entry.CostumeSaveItemList.ToArray()
				: new CostumeSaveEntry.CostumeSaveItem[0];
		}

		public bool IsEmpty()
		{
			return string.IsNullOrEmpty(Name) && string.IsNullOrEmpty(Voice) &&
				(CostumeSaveItems == null || CostumeSaveItems.Length == 0) && CloudData.IsEmpty();
		}

		public bool Equals(CostumeSaveEntryStruct other)
		{
			if (Version != other.Version || !string.Equals(Name, other.Name, StringComparison.Ordinal) ||
				!string.Equals(Voice, other.Voice, StringComparison.Ordinal) || !CloudData.Equals(other.CloudData)) return false;
			if (CostumeSaveItems == null || other.CostumeSaveItems == null) return CostumeSaveItems == other.CostumeSaveItems;
			if (CostumeSaveItems.Length != other.CostumeSaveItems.Length) return false;
			for (int i = 0; i < CostumeSaveItems.Length; i++)
				if (CostumeSaveItems[i].ItemId != other.CostumeSaveItems[i].ItemId ||
					CostumeSaveItems[i].ColorId != other.CostumeSaveItems[i].ColorId) return false;
			return true;
		}

		public override bool Equals(object other)
		{
			return other is CostumeSaveEntryStruct value && Equals(value);
		}

		public static bool Equal(CostumeSaveEntryStruct entry1, CostumeSaveEntryStruct entry2)
		{
			return entry1.Equals(entry2);
		}

		public override int GetHashCode()
		{
			unchecked { int hash = 17; hash = hash * 31 + Version; hash = hash * 31 + (Name == null ? 0 : Name.GetHashCode()); hash = hash * 31 + (Voice == null ? 0 : Voice.GetHashCode()); hash = hash * 31 + CloudData.GetHashCode(); if (CostumeSaveItems != null) for (int i = 0; i < CostumeSaveItems.Length; i++) { hash = hash * 31 + CostumeSaveItems[i].ItemId; hash = hash * 31 + CostumeSaveItems[i].ColorId; } return hash; }
		}

		public static bool operator ==(CostumeSaveEntryStruct entry1, CostumeSaveEntryStruct entry2)
		{
			return entry1.Equals(entry2);
		}

		public static bool operator !=(CostumeSaveEntryStruct entry1, CostumeSaveEntryStruct entry2)
		{
			return !entry1.Equals(entry2);
		}
	}
}
