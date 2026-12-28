using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.Runtime.CompilerServices;
using Femur;
using GB.Data.Loading;
using GB.Networking.Objects;
using GB.Setup;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Costumes
{
	public class CostumePool : MonoBehaviour, IAsyncResourceLoader
	{
		private sealed class _003CLoadCostumeAssets_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CostumePool _003C_003E4__this;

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
			public _003CLoadCostumeAssets_003Ed__32(int _003C_003E1__state)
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

		private sealed class _003CLoadPlayerDataStepped_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CostumePool _003C_003E4__this;

			private List<CostumeSaveEntry> _003CsaveData_003E5__2;

			private int _003Ci_003E5__3;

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
			public _003CLoadPlayerDataStepped_003Ed__36(int _003C_003E1__state)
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
		private sealed class _003CLoadCostumeAssets_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CostumePool _003C_003E4__this;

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
			public _003CLoadCostumeAssets_003Ed__35(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CLoadPlayerDataStepped_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CostumePool _003C_003E4__this;

			private List<CostumeSaveEntry> _003CsaveData_003E5__2;

			private int _003Ci_003E5__3;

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
			public _003CLoadPlayerDataStepped_003Ed__39(int _003C_003E1__state)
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

		public static CostumePool I;

		[CompilerGenerated]
		private static Action m_OnPoolLoaded;

		public ColorDatabase PlayerColorDatabase;

		public ColorDatabase UserColorDatabase;

		public List<CostumeSaveEntry> _presetCostumes;

		public List<CostumeSaveEntry> _userCostumes;

		[SerializeField]
		private ResourceCache _beastLoader;

		private Coroutine _playerLoading;

		private CostumesAssetBundleLoader m_CostumesAssetBundleLoader;

		public CostumeDatabase m_CostumeDatabase;

		public CostumePresetDatabase m_CostumePresetDatabase;

		private bool _isDone;

		private Coroutine _loadCoroutine;

		[CompilerGenerated]
		private static Action m_OnPoolLoaded;

		public CostumeDatabase CostumeDatabase => m_CostumeDatabase;

		public CostumePresetDatabase CostumePresetDatabase => m_CostumePresetDatabase;

		public IDataCache BeastResources => _beastLoader != null ? _beastLoader.Cache : null;

		public int CostumeCount => (_presetCostumes != null ? _presetCostumes.Count : 0) + (_userCostumes != null ? _userCostumes.Count : 0);

		public int CustomCostumeCount => _userCostumes != null ? _userCostumes.Count : 0;

		public bool IsLoading => !_isDone || _loadCoroutine != null || _playerLoading != null;

		public static event Action OnPoolLoaded
		{
			add
			{
				m_OnPoolLoaded += value;
			}
			remove
			{
				m_OnPoolLoaded -= value;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			I = null;
			m_OnPoolLoaded = null;
		}

		public void Awake()
		{
			I = this;
			if (_presetCostumes == null) _presetCostumes = new List<CostumeSaveEntry>();
			if (_userCostumes == null) _userCostumes = new List<CostumeSaveEntry>();
			if (m_CostumesAssetBundleLoader == null) m_CostumesAssetBundleLoader = new CostumesAssetBundleLoader();
			GlobalSceneLoader.RegisterAsyncResourceLoader(this);
		}

		public void BeginAsyncLoading()
		{
			if (_isDone || _loadCoroutine != null) return;
			_loadCoroutine = StartCoroutine(LoadCostumeAssets());
		}

		public IList<object> GetAssetKeys()
		{
			// Native CostumePool.GetAssetKeys requests the two runtime labels
			// consumed by CostumeDatabase and ActorCostume, plus the preset DB ref.
			return new List<object>
			{
				"Costume",
				"CostumeItem",
				CostumesAssetBundleLoader.CostumePresetDatabaseRef
			};
		}

		public bool HasFinishedAsyncLoading()
		{
			return _isDone;
		}

		public bool HasErrors()
		{
			// Native HasErrors reports an error only after initialization has
			// finished, and then checks the two database object references.
			// It does not treat the beast-resource cache's status as this
			// loader's error flag.
			return _isDone && (m_CostumeDatabase == null || m_CostumePresetDatabase == null);
		}

		private IEnumerator LoadCostumeAssets()
		{
			_isDone = false;
			if (m_CostumesAssetBundleLoader == null)
			{
				m_CostumesAssetBundleLoader = new CostumesAssetBundleLoader();
			}

			yield return m_CostumesAssetBundleLoader.LoadCostumeDatabases();
			m_CostumeDatabase = m_CostumesAssetBundleLoader.CostumeDatabase;
			m_CostumePresetDatabase = m_CostumesAssetBundleLoader.CostumePresetDatabase;

			if (m_CostumeDatabase == null || !m_CostumeDatabase.IsLoaded || m_CostumePresetDatabase == null)
			{
				Debug.LogError("CostumePool could not initialize costume databases.");
				_isDone = true;
				_loadCoroutine = null;
				m_OnPoolLoaded?.Invoke();
				yield break;
			}

			LoadPresetCostumes();
			if (_beastLoader != null)
			{
				_beastLoader.LoadData();
			}

			LoadPlayerData();
			while ((_beastLoader != null && _beastLoader.Loading()) || _playerLoading != null)
			{
				yield return null;
			}

			_isDone = true;
			_loadCoroutine = null;
			m_OnPoolLoaded?.Invoke();
		}

		public void OnDestroy()
		{
			GlobalSceneLoader.UnregisterAsyncResourceLoader(this);
			if (_loadCoroutine != null) StopCoroutine(_loadCoroutine);
			if (_playerLoading != null) StopCoroutine(_playerLoading);
			if (_beastLoader != null) _beastLoader.Release();
			if (m_CostumesAssetBundleLoader != null) m_CostumesAssetBundleLoader.ReleaseAssets();
			if (I == this) I = null;
		}

		private void LoadPresetCostumes()
		{
			_presetCostumes = m_CostumePresetDatabase != null
				? m_CostumePresetDatabase.GetUnlockedPresetCostumeSaveObjects()
				: new List<CostumeSaveEntry>();
		}

		private void LoadPlayerData()
		{
			if (_userCostumes == null) _userCostumes = new List<CostumeSaveEntry>();
			if (_playerLoading == null) _playerLoading = StartCoroutine(LoadPlayerDataStepped());
		}

		private IEnumerator LoadPlayerDataStepped()
		{
			// Native IL2CPP reads the local costume save list, vets each entry,
			// and adds it to the in-memory user-costume list one entry per frame.
			// It does not substitute a one-frame delay for this migration.
			SaveLoad saveLoad = SaveLoad.I;
			CostumeSaveLoad costumeSaveLoad = saveLoad != null ? saveLoad.CostumeSaveLoad : null;
			List<CostumeSaveEntry> saveData = costumeSaveLoad != null
				? costumeSaveLoad.GetCostumeSaveList()
				: null;

			if (_userCostumes == null)
			{
				_userCostumes = new List<CostumeSaveEntry>();
			}

			if (saveData != null)
			{
				for (int i = 0; i < saveData.Count; i++)
				{
					CostumeSaveEntry vetted = VettCostumeSaveEntry(saveData[i], true, true, true);
					_userCostumes.Add(vetted);
					yield return null;
				}
			}

			_playerLoading = null;
		}

		public int AddUserCostume(CostumeSaveEntry costumeSaveEntry, bool allowlocked = false)
		{
			if (costumeSaveEntry == null) return -1;
			CostumeSaveEntry vetted = VettCostumeSaveEntry(costumeSaveEntry, true, !allowlocked, true);
			if (vetted == null) return -1;
			if (_userCostumes == null) _userCostumes = new List<CostumeSaveEntry>();
			for (int i = 0; i < _userCostumes.Count; i++)
			{
				if (CostumeSaveEntry.Match(_userCostumes[i], vetted, true)) return i;
			}
			_userCostumes.Add(vetted);
			return _userCostumes.Count - 1;
		}

		public void AddUserCostumes(List<CostumeSaveEntry> costumeSaveObjects, bool allowlocked = false)
		{
			if (costumeSaveObjects == null) return;
			for (int i = 0; i < costumeSaveObjects.Count; i++)
			{
				AddUserCostume(costumeSaveObjects[i], allowlocked);
			}
		}

		private void AddUserCostumeSave(CostumeSaveEntry save, string name = null)
		{
			if (save == null) return;
			CostumeSaveEntry copy = new CostumeSaveEntry(save);
			if (!string.IsNullOrEmpty(name)) copy.Name = name;
			AddUserCostume(copy, true);
		}

		public void AddUserCostumeSaveAt(int index, CostumeSaveEntry save, string name = null)
		{
			if (save == null) return;
			if (_userCostumes == null) _userCostumes = new List<CostumeSaveEntry>();
			CostumeSaveEntry copy = new CostumeSaveEntry(save);
			if (!string.IsNullOrEmpty(name)) copy.Name = name;
			copy = VettCostumeSaveEntry(copy, true, false, true);
			if (copy == null) return;
			index = Mathf.Clamp(index, 0, _userCostumes.Count);
			_userCostumes.Insert(index, copy);
		}

		private void AddUserCostumeInstance(string name, Actor costumeInstance)
		{
		}

		private void AddUserCostumeInstanceAt(int index, string name, Actor costumeInstance)
		{
		}

		public void UpdateUserCostumeAt(int index, CostumeSaveEntry costumeSaveEntry)
		{
			if (_userCostumes == null || index < 0 || index >= _userCostumes.Count || costumeSaveEntry == null) return;
			_userCostumes[index] = VettCostumeSaveEntry(costumeSaveEntry, true, false, true);
		}

		public void DeleteUserCostumeAt(int index)
		{
			if (_userCostumes != null && index >= 0 && index < _userCostumes.Count)
			{
				_userCostumes.RemoveAt(index);
			}
		}

		public CostumeSaveEntry GetRandomCostume()
		{
			int count = CostumeCount;
			return count > 0 ? GetCostumeEntry(UnityEngine.Random.Range(0, count)) : null;
		}

		public CostumeSaveEntry GetCostumeEntry(int costumeIndex)
		{
			int userCount = _userCostumes != null ? _userCostumes.Count : 0;
			int presetCount = _presetCostumes != null ? _presetCostumes.Count : 0;
			int total = userCount + presetCount;
			if (total == 0) return null;
			int index = costumeIndex % total;
			if (index < 0) index += total;
			if (index < userCount) return _userCostumes[index];
			return _presetCostumes[index - userCount];
		}

		public int GetCostumeEntryIndex(ushort[] costumeArticals)
		{
			return GetCostumeEntryIndex(new CostumeSaveEntry(costumeArticals));
		}

		public int GetCostumeEntryIndex(NetCostumeArticle[] costumeArticals)
		{
			return GetCostumeEntryIndex(new CostumeSaveEntry(costumeArticals));
		}

		private int GetCostumeEntryIndex(CostumeSaveEntry search)
		{
			if (search == null) return -1;
			List<CostumeSaveEntry.CostumeSaveItem> wanted =
				search.CostumeSaveItemList ?? new List<CostumeSaveEntry.CostumeSaveItem>();
			for (int i = 0; i < CostumeCount; i++)
			{
				CostumeSaveEntry candidate = GetCostumeEntry(i);
				if (candidate == null) continue;
				List<CostumeSaveEntry.CostumeSaveItem> items =
					candidate.CostumeSaveItemList ?? new List<CostumeSaveEntry.CostumeSaveItem>();
				if (items.Count != wanted.Count) continue;
				bool match = true;
				for (int j = 0; j < items.Count; j++)
				{
					if (items[j].ItemId != wanted[j].ItemId || items[j].ColorId != wanted[j].ColorId)
					{
						match = false;
						break;
					}
				}
				if (match) return i;
			}
			return -1;
		}

		public List<CostumeSaveEntry> VettCostumeSaveEntryList(List<CostumeSaveEntry> costumeSaveEntries, bool removeDubbleSloted = true, bool isUnlocked = true, bool isEnabled = true)
		{
			List<CostumeSaveEntry> result = new List<CostumeSaveEntry>();
			if (costumeSaveEntries == null) return result;
			for (int i = 0; i < costumeSaveEntries.Count; i++)
			{
				CostumeSaveEntry vetted = VettCostumeSaveEntry(costumeSaveEntries[i], removeDubbleSloted, isUnlocked, isEnabled);
				if (vetted != null) result.Add(vetted);
			}
			return result;
		}

		public CostumeSaveEntry VettCostumeSaveEntry(CostumeSaveEntry costumeSaveEntry, bool removeDubbleSloted = true, bool isUnlocked = true, bool isEnabled = true)
		{
			if (costumeSaveEntry == null) return null;
			CostumeSaveEntry result = new CostumeSaveEntry(costumeSaveEntry);
			List<CostumeSaveEntry.CostumeSaveItem> items = UnlockedCostumeSaveItems(
				costumeSaveEntry.CostumeSaveItemList, isUnlocked, isEnabled);
			if (removeDubbleSloted) items = RemoveDubbleSlotedCostumeSaveItems(items);
			result.CostumeSaveItemList = items;
			return result;
		}

		public List<CostumeSaveEntry.CostumeSaveItem> UnlockedCostumeSaveItems(List<CostumeSaveEntry.CostumeSaveItem> costumeSaveItems, bool isUnlocked = false, bool isEnabled = false)
		{
			List<CostumeSaveEntry.CostumeSaveItem> result = new List<CostumeSaveEntry.CostumeSaveItem>();
			if (costumeSaveItems == null || m_CostumeDatabase == null) return result;
			for (int i = 0; i < costumeSaveItems.Count; i++)
			{
				CostumeSaveEntry.CostumeSaveItem item = costumeSaveItems[i];
				CostumeObject costume = m_CostumeDatabase.GetCostumeObjectWithID(item.ItemId, isEnabled, isUnlocked);
				if (costume != null) result.Add(item);
			}
			return result;
		}

		public List<CostumeSaveEntry.CostumeSaveItem> RemoveDubbleSlotedCostumeSaveItems(List<CostumeSaveEntry.CostumeSaveItem> costumeSaveItems)
		{
			List<CostumeSaveEntry.CostumeSaveItem> result = new List<CostumeSaveEntry.CostumeSaveItem>();
			if (costumeSaveItems == null || m_CostumeDatabase == null) return result;
			HashSet<int> occupiedSlots = new HashSet<int>();
			for (int i = 0; i < costumeSaveItems.Count; i++)
			{
				CostumeSaveEntry.CostumeSaveItem item = costumeSaveItems[i];
				CostumeObject costume = m_CostumeDatabase.GetCostumeObjectWithID(item.ItemId);
				if (costume == null) continue;
				int slot = (int)costume.PrimaryPart;
				if (slot != 0 && !occupiedSlots.Add(slot)) continue;
				result.Add(item);
			}
			return result;
		}
	}
}
