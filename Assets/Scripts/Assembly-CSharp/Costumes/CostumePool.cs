using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using GB.Networking.Objects;
using GB.Setup;
using UnityEngine;

namespace Costumes
{
	public class CostumePool : MonoBehaviour, IAsyncResourceLoader
	{
		[CompilerGenerated]
		private sealed class _003CLoadCostumeAssets_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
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
			public _003CLoadCostumeAssets_003Ed__25(int _003C_003E1__state)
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
		private sealed class _003CLoadPlayerDataStepped_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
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
			public _003CLoadPlayerDataStepped_003Ed__29(int _003C_003E1__state)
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

		public ColorDatabase PlayerColorDatabase;

		public ColorDatabase UserColorDatabase;

		public List<CostumeSaveEntry> _presetCostumes;

		public List<CostumeSaveEntry> _userCostumes;

		private Coroutine _playerLoading;

		private CostumesAssetBundleLoader m_CostumesAssetBundleLoader;

		public CostumeDatabase m_CostumeDatabase;

		public CostumePresetDatabase m_CostumePresetDatabase;

		[CompilerGenerated]
		private static Action m_OnPoolLoaded;

		public CostumeDatabase CostumeDatabase => null;

		public CostumePresetDatabase CostumePresetDatabase => null;

		public int CostumeCount => 0;

		public int CustomCostumeCount => 0;

		public bool IsLoading => false;

		public static event Action OnPoolLoaded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Awake()
		{
		}

		public void BeginAsyncLoading()
		{
		}

		public bool HasFinishedAsyncLoading()
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CLoadCostumeAssets_003Ed__25))]
		private IEnumerator LoadCostumeAssets()
		{
			return null;
		}

		public void OnDestroy()
		{
		}

		private void LoadPresetCostumes()
		{
		}

		private void LoadPlayerData()
		{
		}

		[IteratorStateMachine(typeof(_003CLoadPlayerDataStepped_003Ed__29))]
		private IEnumerator LoadPlayerDataStepped()
		{
			return null;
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
