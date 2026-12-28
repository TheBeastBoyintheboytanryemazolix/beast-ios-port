using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;
using System.Runtime.CompilerServices;
using Costumes;
using GB.Core;
using GB.Data.Loading;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.AddressableAssets;

public class CostumesAssetBundleLoader
{
	private sealed class _003CLoadCostumeDatabases_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CostumesAssetBundleLoader _003C_003E4__this;

		private AssetReference _003CassetRequestPres_003E5__2;

		private LoadResourceTask<CostumePresetDatabase> _003CdataPres_003E5__3;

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
		public _003CLoadCostumeDatabases_003Ed__17(int _003C_003E1__state)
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
	private sealed class _003CLoadCostumeDatabases_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CostumesAssetBundleLoader _003C_003E4__this;

		private AssetReference _003CassetRequestPres_003E5__2;

		private LoadResourceTask<CostumePresetDatabase> _003CdataPres_003E5__3;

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
		public _003CLoadCostumeDatabases_003Ed__18(int _003C_003E1__state)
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

	public const string k_CostumeDatabasesBundleName = "costume-databases";

	public const string k_CostumeSharedMaterialsBundleName = "costume-shared-materials";

	public static readonly string k_AssetBundleDirectory;

	public const string k_CostumeScriptableObjectsDirectory = "Assets/Costumes/BundleAssets/ScriptableObjects";

	public const string k_CostumeSharedMaterialsDirectory = "Assets/Costumes/BundleAssets/Materials";

	public const string k_CostumePresetDatabasePath = "Assets/Costumes/BundleAssets/ScriptableObjects/CostumePresetDatabase.asset";

	private static readonly string k_CostumePresetDatabaseAssetName;

	public const string k_CostumeBundleDatabaseBundleName = "costume-bundle-database";

	public const string k_CostumeAssetBundleDirectoryName = "costumeBundles";

	public static readonly string k_CostumeAssetBundleDirectory;

	public const string k_CostumeDatabasePath = "Assets/Costumes/BundleAssets/ScriptableObjects/CostumeDatabase.asset";

	public const string k_CostumeBundleDatabasePath = "Assets/Costumes/BundleAssets/ScriptableObjects/CostumeBundleDatabase.asset";

	private static readonly string k_CostumeDatabaseAssetName;

	private static readonly string k_CostumeBundleDatabaseAssetName;

	private static readonly AssetReference s_CostumePresetDatabaseRef = new AssetReference("78e01c17aba181f4b8fce6dccfe53939");

	public static AssetReference CostumePresetDatabaseRef => s_CostumePresetDatabaseRef;

	public CostumeDatabase CostumeDatabase { get; private set; }

	public CostumePresetDatabase CostumePresetDatabase { get; private set; }

	public IEnumerator LoadCostumeDatabases()
	{
		CostumeDatabase database = Costumes.CostumeDatabase.Instance;
		if (!database.IsLoaded)
		{
			yield return database.Load();
		}
		CostumeDatabase = database;

		if (CostumePresetDatabase == null)
		{
			object data;
			ICompleteTracker tracker = GB.Core.Resources.Load<CostumePresetDatabase>(
				CostumePresetDatabaseRef,
				"CostumePresetDatabase",
				out data,
				OnPresetDatabaseLoaded);
			CostumePresetDatabase = data as CostumePresetDatabase;

			while (tracker != null && !tracker.IsDone)
			{
				yield return null;
			}

			if (tracker == null || tracker.Status != AsyncOperationStatus.Succeeded || CostumePresetDatabase == null)
			{
				Debug.LogError("CostumesAssetBundleLoader failed to load CostumePresetDatabase.");
			}
		}
	}

	private void OnPresetDatabaseLoaded(AsyncOperationStatus status, AssetReference item, object data)
	{
		CostumePresetDatabase = status == AsyncOperationStatus.Succeeded ? data as CostumePresetDatabase : null;
	}

	public void ReleaseAssets()
	{
		if (CostumePresetDatabaseRef != null)
		{
			GB.Core.Resources.Release(CostumePresetDatabaseRef);
		}
		CostumePresetDatabase = null;
		CostumeDatabase = null;
	}
}
