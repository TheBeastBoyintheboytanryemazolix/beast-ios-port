using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.Runtime.CompilerServices;
using GB.UI.Utils;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Data.Loading
{
	public class AssetsDownloader : ScriptableObject
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass16_0
		{
			public bool needToReload;

			internal void _003CDownload_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDownload_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AssetsDownloader _003C_003E4__this;

			public int endStep;

			public int startStep;

			private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

			private int _003CtotalStep_003E5__2;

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
			public _003CDownload_003Ed__16(int _003C_003E1__state)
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
		private sealed class _003CStartDownload_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AssetsDownloader _003C_003E4__this;

			public int totalStep;

			public int startStep;

			private AsyncOperationHandle _003CdownloadHandle_003E5__2;

			private float _003Cprogress_003E5__3;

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
			public _003CStartDownload_003Ed__17(int _003C_003E1__state)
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

		public readonly IList Assets = new List<object>();

		public LoadingBar LoadingBar { get; set; }

		private bool IsDownloading { get; set; }

		private AsyncOperationStatus DownloadingStatus { get; set; }

		private bool IsDownloadSuccessfully => !IsDownloading && DownloadingStatus == AsyncOperationStatus.Succeeded;

		public void Reset()
		{
			if (Assets != null)
			{
				Assets.Clear();
			}
			IsDownloading = false;
			DownloadingStatus = AsyncOperationStatus.None;
		}

		public IEnumerator Download(int startStep, int endStep)
		{
			int totalStep = Mathf.Max(0, endStep - startStep);

			while (!IsDownloadSuccessfully)
			{
				if (IsDownloading)
				{
					while (IsDownloading) yield return null;
				}
				else
				{
					yield return StartDownload(startStep, totalStep);
				}

				if (IsDownloadSuccessfully) break;

				Debug.LogError("Addressables dependency download failed (status: " + DownloadingStatus + ").");
				if (LoadingBar == null)
				{
					yield break;
				}

				bool retryRequested = false;
				LoadingBar.ActivateRetryUI(() => retryRequested = true);
				while (!retryRequested) yield return null;
				DownloadingStatus = AsyncOperationStatus.None;
			}

			if (LoadingBar != null) LoadingBar.UpdateLoad(endStep);
		}

		private IEnumerator StartDownload(int startStep, int totalStep)
		{
			IsDownloading = true;
			DownloadingStatus = AsyncOperationStatus.None;

			// Addressables 1.21 requires an explicit MergeMode when the key
			// argument is an enumerable. Passing IList through the single-key
			// overload produces InvalidKeyException ("No MergeMode is set...").
			// Also avoid sending an empty key collection to Addressables.
			if (Assets == null || Assets.Count == 0)
			{
				Debug.LogWarning("[GB Addressables] Startup dependency list is empty; skipping dependency download instead of passing an empty key collection.");
				DownloadingStatus = AsyncOperationStatus.Succeeded;
				IsDownloading = false;
				yield break;
			}

			for (int i = 0; i < Assets.Count; i++)
			{
				object key = Assets[i];
				AssetReference reference = key as AssetReference;
				Debug.Log("[GB Addressables] Startup dependency key[" + i + "] type=" +
					(key == null ? "<null>" : key.GetType().FullName) +
					"; runtimeKey=" + (reference != null ? reference.RuntimeKey : key));
			}

			Debug.Log("[GB Addressables] Requesting startup dependency download; keyCount=" + Assets.Count + "; mergeMode=Union.");
			AsyncOperationHandle downloadHandle;
			try
			{
				downloadHandle = Addressables.DownloadDependenciesAsync(Assets, Addressables.MergeMode.Union);
				Debug.Log("[GB Addressables] DownloadDependenciesAsync returned; valid=" + downloadHandle.IsValid() +
					"; done=" + (downloadHandle.IsValid() && downloadHandle.IsDone));
			}
			catch (Exception exception)
			{
				DownloadingStatus = AsyncOperationStatus.Failed;
				IsDownloading = false;
				Debug.LogException(exception);
				yield break;
			}

			float progress = 0f;
			float nextDiagnostic = Time.unscaledTime + 5f;
			while (downloadHandle.IsValid() && !downloadHandle.IsDone)
			{
				if (Time.unscaledTime >= nextDiagnostic)
				{
					Debug.Log("[GB Addressables] Startup download heartbeat; valid=" + downloadHandle.IsValid() +
						"; status=" + downloadHandle.Status + "; percent=" + downloadHandle.PercentComplete);
					nextDiagnostic = Time.unscaledTime + 5f;
				}
				float current = downloadHandle.PercentComplete;
				if (current > progress * 1.01f)
				{
					progress = current;
					if (LoadingBar != null)
					{
						LoadingBar.UpdateLoad(startStep + Mathf.FloorToInt(progress * totalStep));
					}
				}
				yield return null;
			}

			DownloadingStatus = downloadHandle.IsValid()
				? downloadHandle.Status
				: AsyncOperationStatus.Failed;
			Debug.Log("[GB Addressables] Startup download completed; valid=" + downloadHandle.IsValid() +
				"; status=" + DownloadingStatus + "; percent=" +
				(downloadHandle.IsValid() ? downloadHandle.PercentComplete : -1f));
			IsDownloading = false;

			if (downloadHandle.IsValid())
			{
				Addressables.Release(downloadHandle);
			}
		}
	}
}
