using System;
using System.Collections.Generic;
using GB.Networking.Objects;

namespace Costumes
{
	[Serializable]
	public class CostumeSaveEntry
	{
		[Serializable]
		public struct CostumeSaveItem
		{
			public ushort ItemId;

			public ushort ColorId;

			public CostumeSaveItem(ushort itemID)
			{
				ItemId = itemID;
				ColorId = 0;
			}

			public CostumeSaveItem(ushort itemID, ushort colorId)
			{
				ItemId = itemID;
				ColorId = colorId;
			}

			public CostumeSaveItem(CostumeObject costumeObj)
			{
				ItemId = costumeObj != null ? costumeObj._uid : (ushort)0;
				ColorId = 0;
			}
		}

		private const int COSTUME_VERSION = 1;

		public int Version;

		public string Name;

		public string Voice;

		public CostumeCloudSaveLoad.CostumeCloudData CloudData;

		public List<CostumeSaveItem> CostumeSaveItemList;

		public CostumeSaveEntry()
		{
			Version = COSTUME_VERSION;
			CostumeSaveItemList = new List<CostumeSaveItem>();
		}

		public CostumeSaveEntry(CostumeSaveEntryStruct entryStruct)
		{
			Version = entryStruct.Version;
			Name = entryStruct.Name;
			Voice = entryStruct.Voice;
			CloudData = new CostumeCloudSaveLoad.CostumeCloudData(entryStruct.CloudData);
			CostumeSaveItemList = entryStruct.CostumeSaveItems != null
				? new List<CostumeSaveItem>(entryStruct.CostumeSaveItems)
				: new List<CostumeSaveItem>();
		}

		public CostumeSaveEntry(CostumeSaveEntry entry)
		{
			Version = entry != null ? entry.Version : COSTUME_VERSION;
			Name = entry != null ? entry.Name : null;
			Voice = entry != null ? entry.Voice : null;
			CloudData = entry != null ? entry.CloudData : null;
			CostumeSaveItemList = entry != null && entry.CostumeSaveItemList != null
				? new List<CostumeSaveItem>(entry.CostumeSaveItemList)
				: new List<CostumeSaveItem>();
		}

		public CostumeSaveEntry(ushort[] itemIDs, bool colours = false)
		{
			Version = COSTUME_VERSION;
			CostumeSaveItemList = new List<CostumeSaveItem>();
			InitFromShortArray(itemIDs, colours);
		}

		public CostumeSaveEntry(NetCostumeArticle[] articles)
		{
			Version = COSTUME_VERSION;
			CostumeSaveItemList = new List<CostumeSaveItem>();
			if (articles == null) return;
			for (int i = 0; i < articles.Length; i++)
			{
				if (articles[i] != null)
					CostumeSaveItemList.Add(new CostumeSaveItem(articles[i].ItemId, articles[i].ColorId));
			}
		}

		private void InitFromShortArray(ushort[] ids, bool colours = false)
		{
			if (CostumeSaveItemList == null) CostumeSaveItemList = new List<CostumeSaveItem>();
			if (ids == null) return;
			int stride = colours ? 2 : 1;
			for (int i = 0; i < ids.Length; i += stride)
			{
				ushort color = colours && i + 1 < ids.Length ? ids[i + 1] : (ushort)0;
				CostumeSaveItemList.Add(new CostumeSaveItem(ids[i], color));
			}
		}

		public ushort[] ExtractCostumeItemIDs(bool colours = false)
		{
			if (CostumeSaveItemList == null) return new ushort[0];
			int stride = colours ? 2 : 1;
			ushort[] result = new ushort[CostumeSaveItemList.Count * stride];
			for (int i = 0; i < CostumeSaveItemList.Count; i++)
			{
				result[i * stride] = CostumeSaveItemList[i].ItemId;
				if (colours) result[i * stride + 1] = CostumeSaveItemList[i].ColorId;
			}
			return result;
		}

		public static bool Match(CostumeSaveEntryStruct A, CostumeSaveEntry B)
		{
			if (B == null) return false;
			if (A.Version != B.Version || !string.Equals(A.Name, B.Name, StringComparison.Ordinal) ||
				!string.Equals(A.Voice, B.Voice, StringComparison.Ordinal) ||
				!CostumeSaveEntryStruct.CostumeCloudDataStruct.Equal(A.CloudData, new CostumeSaveEntryStruct.CostumeCloudDataStruct(B.CloudData))) return false;
			CostumeSaveItem[] items = A.CostumeSaveItems ?? new CostumeSaveItem[0];
			List<CostumeSaveItem> other = B.CostumeSaveItemList ?? new List<CostumeSaveItem>();
			if (items.Length != other.Count) return false;
			for (int i = 0; i < items.Length; i++)
				if (items[i].ItemId != other[i].ItemId || items[i].ColorId != other[i].ColorId) return false;
			return true;
		}

		public static bool Match(CostumeSaveEntry A, CostumeSaveEntry B, bool voiceCheck = false)
		{
			if (ReferenceEquals(A, B)) return true;
			if (A == null || B == null) return false;
			if (!string.Equals(A.Name, B.Name, StringComparison.Ordinal)) return false;
			if (voiceCheck && !string.Equals(A.Voice, B.Voice, StringComparison.Ordinal)) return false;
			List<CostumeSaveItem> left = A.CostumeSaveItemList ?? new List<CostumeSaveItem>();
			List<CostumeSaveItem> right = B.CostumeSaveItemList ?? new List<CostumeSaveItem>();
			if (left.Count != right.Count) return false;
			for (int i = 0; i < left.Count; i++)
				if (left[i].ItemId != right[i].ItemId || left[i].ColorId != right[i].ColorId) return false;
			return true;
		}
	}
}
