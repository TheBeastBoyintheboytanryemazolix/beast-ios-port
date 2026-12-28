using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.AddressableAssets;

namespace Costumes
{
	public class CostumeDatabase
	{
		private sealed class _003CLoad_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CostumeDatabase _003C_003E4__this;

			private AsyncOperationHandle<IList<CostumeObject>> _003Cop_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CLoad_003Ed__12(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				return false;
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CLoad_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CostumeDatabase _003C_003E4__this;

			private AsyncOperationHandle<IList<CostumeObject>> _003Cop_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CLoad_003Ed__13(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public const string COSTUMES_LABEL = "Costume";

		public const string COSTUME_ITEMS_LABEL = "CostumeItem";

		private List<CostumeObject> CostumeObjects;

		private SortedList<uint, CostumeObject> searchSpeeder;

		private static CostumeDatabase _instance;

		private static readonly object _lock = new object();

		public List<string> Tags;

		[SerializeField]
		private ushort currentUID;

		public bool IsLoaded { get; private set; }

		public static CostumeDatabase Instance
		{
			get
			{
				lock (_lock)
				{
					if (_instance == null) _instance = new CostumeDatabase();
					return _instance;
				}
			}
		}

		public IEnumerator Load()
		{
			if (IsLoaded) yield break;

			AsyncOperationHandle<IList<CostumeObject>> operation =
				Addressables.LoadAssetsAsync<CostumeObject>(COSTUMES_LABEL, null);

			while (!operation.IsDone)
			{
				yield return null;
			}

			if (operation.Status == AsyncOperationStatus.Succeeded)
			{
				ParseCostumeOperationResult(operation.Result);
			}
			else
			{
				Debug.LogError("CostumeDatabase failed to load Addressables label '" + COSTUMES_LABEL + "': " +
					operation.OperationException);
				IsLoaded = false;
			}

			if (operation.IsValid())
			{
				Addressables.Release(operation);
			}
		}

		public CostumeObject GetCostumeObjectWithID(ushort id, bool isEnabled = false, bool isUnlocked = false)
		{
			if (searchSpeeder != null && searchSpeeder.TryGetValue(id, out CostumeObject costume))
			{
				if (isEnabled && !costume.Enabled) return null;
				if (isUnlocked && !IsUnlocked(costume)) return null;
				return costume;
			}
			return null;
		}

		public List<CostumeObject> GetAllCostumeObjects(bool isEnabled = true, bool isUnlocked = true)
		{
			List<CostumeObject> result = new List<CostumeObject>();
			if (CostumeObjects == null) return result;
			for (int i = 0; i < CostumeObjects.Count; i++)
			{
				CostumeObject costume = CostumeObjects[i];
				if (costume == null) continue;
				if (isEnabled && !costume.Enabled) continue;
				if (isUnlocked && !IsUnlocked(costume)) continue;
				result.Add(costume);
			}
			return result;
		}

		private List<CostumeObject> GetEnabled(List<CostumeObject> costumeObjectList)
		{
			List<CostumeObject> result = new List<CostumeObject>();
			if (costumeObjectList == null) return result;
			for (int i = 0; i < costumeObjectList.Count; i++)
			{
				if (costumeObjectList[i] != null && costumeObjectList[i].Enabled) result.Add(costumeObjectList[i]);
			}
			return result;
		}

		private List<CostumeObject> GetUnlocked(List<CostumeObject> costumeObjectList)
		{
			List<CostumeObject> result = new List<CostumeObject>();
			if (costumeObjectList == null) return result;
			for (int i = 0; i < costumeObjectList.Count; i++)
			{
				if (costumeObjectList[i] != null && IsUnlocked(costumeObjectList[i])) result.Add(costumeObjectList[i]);
			}
			return result;
		}

		private bool IsUnlocked(CostumeObject costumeObject)
		{
			return costumeObject != null && costumeObject.Unlocked;
		}

		private void ParseCostumeOperationResult(IList<CostumeObject> result)
		{
			CostumeObjects = new List<CostumeObject>();
			searchSpeeder = new SortedList<uint, CostumeObject>();
			Tags = new List<string>();

			if (result != null)
			{
				for (int i = 0; i < result.Count; i++)
				{
					CostumeObject costume = result[i];
					if (costume == null) continue;
					CostumeObjects.Add(costume);
					uint key = costume._uid;
					if (!searchSpeeder.ContainsKey(key)) searchSpeeder.Add(key, costume);
					if (costume.Tags != null)
					{
						for (int t = 0; t < costume.Tags.Count; t++)
						{
							string tag = costume.Tags[t];
							if (!string.IsNullOrEmpty(tag) && !Tags.Contains(tag)) Tags.Add(tag);
						}
					}
				}
			}

			CostumeObjects.Sort((a, b) => a.SortOrder.CompareTo(b.SortOrder));
			IsLoaded = true;
		}

		public ushort GetCurrentUID()
		{
			return currentUID;
		}

		public bool CreateNewCostumeObjectWithUid(ushort uid)
		{
			if (searchSpeeder != null && searchSpeeder.ContainsKey(uid)) return false;
			if (CostumeObjects == null) CostumeObjects = new List<CostumeObject>();
			if (searchSpeeder == null) searchSpeeder = new SortedList<uint, CostumeObject>();
			CostumeObject costume = ScriptableObject.CreateInstance<CostumeObject>();
			costume.Init(uid);
			CostumeObjects.Add(costume);
			searchSpeeder[(uint)uid] = costume;
			if (uid >= currentUID) currentUID = (ushort)(uid + 1);
			return true;
		}

		public int CostumeObjectsCount()
		{
			return CostumeObjects != null ? CostumeObjects.Count : 0;
		}

		public CostumeObject GetCostumeOjectAtIndex(int index)
		{
			return CostumeObjects != null && index >= 0 && index < CostumeObjects.Count ? CostumeObjects[index] : null;
		}

		public int MoveCostumeOject(int index, int newIndex)
		{
			if (CostumeObjects == null || index < 0 || index >= CostumeObjects.Count) return -1;
			newIndex = Mathf.Clamp(newIndex, 0, CostumeObjects.Count - 1);
			CostumeObject item = CostumeObjects[index];
			CostumeObjects.RemoveAt(index);
			CostumeObjects.Insert(newIndex, item);
			return newIndex;
		}

		public CostumeObject GetCostumeOjectWithID(ushort id, bool isEnabled = false, bool isUnlocked = false)
		{
			return GetCostumeObjectWithID(id, isEnabled, isUnlocked);
		}

		public void RemoveCostumeObjectAtIndex(int index)
		{
			if (CostumeObjects == null || index < 0 || index >= CostumeObjects.Count) return;
			CostumeObject removed = CostumeObjects[index];
			CostumeObjects.RemoveAt(index);
			if (removed != null && searchSpeeder != null) searchSpeeder.Remove(removed._uid);
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
