using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Costumes
{
	public class CostumeBundleDatabase : ScriptableObject
	{
		[CompilerGenerated]
		private sealed class _003CLoadAllCostumeBundles_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CostumeBundleDatabase _003C_003E4__this;

			public CostumeDatabase costumeDatabase;

			private AssetBundleCreateRequest _003CasyncBundleRequest_003E5__2;

			private List<CostumeBundle>.Enumerator _003C_003E7__wrap2;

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
			public _003CLoadAllCostumeBundles_003Ed__4(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CLoadCostumeBundleAssets_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CostumeBundleDatabase _003C_003E4__this;

			public CostumeBundle costumeBundle;

			private AssetBundleCreateRequest _003CasyncBundleRequest_003E5__2;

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
			public _003CLoadCostumeBundleAssets_003Ed__5(int _003C_003E1__state)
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

		public List<CostumeBundle> CostumeBundles;

		[NonSerialized]
		private AssetBundle m_SharedMaterialsAssetBundle;

		private string k_CostumeBundleDatabasePath => null;

		[IteratorStateMachine(typeof(_003CLoadAllCostumeBundles_003Ed__4))]
		public IEnumerator LoadAllCostumeBundles(CostumeDatabase costumeDatabase)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CLoadCostumeBundleAssets_003Ed__5))]
		private IEnumerator LoadCostumeBundleAssets(CostumeBundle costumeBundle, CostumeDatabase costumeDatabase)
		{
			return null;
		}

		public void UnloadAllCostumeBundles()
		{
		}

		public void UnloadCostumeMaterialsBundle()
		{
		}
	}
}
