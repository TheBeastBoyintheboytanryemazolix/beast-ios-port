using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Costumes;
using UnityEngine;

public class CostumesAssetBundleLoader
{
	[CompilerGenerated]
	private sealed class _003CLoadAllCostumeAssets_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CostumesAssetBundleLoader _003C_003E4__this;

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
		public _003CLoadAllCostumeAssets_003Ed__29(int _003C_003E1__state)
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
	private sealed class _003CLoadCostumeBundleDatabase_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CostumesAssetBundleLoader _003C_003E4__this;

		private string _003CbundlePath_003E5__2;

		private AssetBundleCreateRequest _003CasyncBundleRequest_003E5__3;

		private AssetBundle _003CassetBundle_003E5__4;

		private AssetBundleRequest _003CassetRequest_003E5__5;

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
		public _003CLoadCostumeBundleDatabase_003Ed__27(int _003C_003E1__state)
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
	private sealed class _003CLoadCostumeDatabases_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CostumesAssetBundleLoader _003C_003E4__this;

		private string _003CbundlePath_003E5__2;

		private AssetBundleCreateRequest _003CasyncBundleRequest_003E5__3;

		private AssetBundle _003CassetBundle_003E5__4;

		private AssetBundleRequest _003CassetRequest_003E5__5;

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
		public _003CLoadCostumeDatabases_003Ed__28(int _003C_003E1__state)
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

	public const string k_CostumeBundleDatabaseBundleName = "costume-bundle-database";

	public const string k_CostumeDatabasesBundleName = "costume-databases";

	public const string k_CostumeSharedMaterialsBundleName = "costume-shared-materials";

	public static readonly string k_AssetBundleDirectory;

	public const string k_CostumeAssetBundleDirectoryName = "costumeBundles";

	public const string StandaloneFolderName = "costumeBundlesStandalone";

	public const string k_CostumeScriptableObjectsDirectory = "Assets/Costumes/BundleAssets/ScriptableObjects";

	public const string k_CostumeSharedMaterialsDirectory = "Assets/Costumes/BundleAssets/Materials";

	public const string k_CostumeDatabasePath = "Assets/Costumes/BundleAssets/ScriptableObjects/CostumeDatabase.asset";

	public const string k_CostumePresetDatabasePath = "Assets/Costumes/BundleAssets/ScriptableObjects/CostumePresetDatabase.asset";

	public const string k_CostumeBundleDatabasePath = "Assets/Costumes/BundleAssets/ScriptableObjects/CostumeBundleDatabase.asset";

	private static readonly string k_CostumeDatabaseAssetName;

	private static readonly string k_CostumePresetDatabaseAssetName;

	private static readonly string k_CostumeBundleDatabaseAssetName;

	private CostumeBundleDatabase m_CostumeBundleDatabase;

	public static string CostumeBundlesFolderName => null;

	public static string k_CostumeAssetBundleDirectory => null;

	public CostumeDatabase CostumeDatabase { get; private set; }

	public CostumePresetDatabase CostumePresetDatabase { get; private set; }

	[IteratorStateMachine(typeof(_003CLoadCostumeBundleDatabase_003Ed__27))]
	public IEnumerator LoadCostumeBundleDatabase()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CLoadCostumeDatabases_003Ed__28))]
	public IEnumerator LoadCostumeDatabases()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CLoadAllCostumeAssets_003Ed__29))]
	public IEnumerator LoadAllCostumeAssets()
	{
		return null;
	}

	public void UnloadAllCostumeBundles()
	{
	}
}
