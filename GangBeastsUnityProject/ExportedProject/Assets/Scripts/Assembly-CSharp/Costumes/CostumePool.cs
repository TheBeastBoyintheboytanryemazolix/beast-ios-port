using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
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
			List<object> keys = new List<object>(3);
			if (CostumesAssetBundleLoader.CostumePresetDatabaseRef != null)
			{
				keys.Add(CostumesAssetBundleLoader.CostumePresetDatabaseRef);
			}
			if (_beastLoader != null && _beastLoader.AssetsCache != null)
			{
				keys.Add(_beastLoader.AssetsCache);
			}
			keys.Add(CostumeDatabase.COSTUMES_LABEL);
			return keys;
		}

		public bool HasFinishedAsyncLoading()
		{
			return _isDone;
		}

		public bool HasErrors()
		{
			return _isDone &&
				(m_CostumeDatabase == null || !m_CostumeDatabase.IsLoaded ||
				 m_CostumePresetDatabase == null ||
				 (_beastLoader != null && _beastLoader.Status == AsyncOperationStatus.Failed));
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
			// Save-data migration and cloud synchronization are handled by the
			// platform save bootstrapper. Keep this coroutine frame-stepped so
			// the pool does not report ready before the load callback returns.
			yield return null;
			_playerLoading = null;
		}

		public int AddUserCostume(CostumeSaveEntry costumeSaveEntry, bool allowlocked = false)
		{
			return 0;
		}

		public void AddUserCostumes(List<CostumeSaveEntry> costumeSaveObjects, bool allowlocked = false)
		{
		}

		private void AddUserCostumeSave(CostumeSaveEntry save, string name = null)
		{
		}

		public void AddUserCostumeSaveAt(int index, CostumeSaveEntry save, string name = null)
		{
		}

		private void AddUserCostumeInstance(string name, Actor costumeInstance)
		{
		}

		private void AddUserCostumeInstanceAt(int index, string name, Actor costumeInstance)
		{
		}

		public void UpdateUserCostumeAt(int index, CostumeSaveEntry costumeSaveEntry)
		{
		}

		public void DeleteUserCostumeAt(int index)
		{
		}

		public CostumeSaveEntry GetRandomCostume()
		{
			return null;
		}

		public CostumeSaveEntry GetCostumeEntry(int costumeIndex)
		{
			return null;
		}

		public int GetCostumeEntryIndex(ushort[] costumeArticals)
		{
			return 0;
		}

		public int GetCostumeEntryIndex(NetCostumeArticle[] costumeArticals)
		{
			return 0;
		}

		public List<CostumeSaveEntry> VettCostumeSaveEntryList(List<CostumeSaveEntry> costumeSaveEntries, bool removeDubbleSloted = true, bool isUnlocked = true, bool isEnabled = true)
		{
			return null;
		}

		public CostumeSaveEntry VettCostumeSaveEntry(CostumeSaveEntry costumeSaveEntry, bool removeDubbleSloted = true, bool isUnlocked = true, bool isEnabled = true)
		{
			return null;
		}

		public List<CostumeSaveEntry.CostumeSaveItem> UnlockedCostumeSaveItems(List<CostumeSaveEntry.CostumeSaveItem> costumeSaveItems, bool isUnlocked = false, bool isEnabled = false)
		{
			return null;
		}

		public List<CostumeSaveEntry.CostumeSaveItem> RemoveDubbleSlotedCostumeSaveItems(List<CostumeSaveEntry.CostumeSaveItem> costumeSaveItems)
		{
			return null;
		}
	}
}
