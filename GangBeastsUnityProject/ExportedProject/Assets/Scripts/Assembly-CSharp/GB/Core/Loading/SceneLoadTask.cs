using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GB.Data.Loading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace GB.Core.Loading
{
	public class SceneLoadTask : ICompleteTracker
	{
		public delegate void OnLoaded(SceneLoadTask sceneLoaded);

		[CompilerGenerated]
		private sealed class _003CNotifyWhenReadyToActivate_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SceneLoadTask _003C_003E4__this;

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
			public _003CNotifyWhenReadyToActivate_003Ed__33(int _003C_003E1__state)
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

		private LoadSceneMode _loadMode;

		private bool _activateOnLoad;

		private int _priority;

		private OnLoaded _onComplete;

		private AssetReference _sceneDataRef;

		private AssetReference _sceneLoadRef;

		private SceneData _sceneData;

		private SceneInstance _sceneInstance;

		private AsyncOperationStatus _status;

		private ICompleteTracker _dataLoading;

		private AsyncOperationHandle<SceneInstance> _sceneLoading;

		private AsyncOperation _activateLoading;

		private AsyncOperation _customSceneOp;

		private bool _customLoading;

		public SceneData SceneData => null;

		public AsyncOperationStatus Status => AsyncOperationStatus.None;

		public bool IsDone => false;

		public bool Loading => false;

		public bool Activated => false;

		public bool NeedsActivated => false;

		internal SceneLoadTask(OnLoaded onComplete, LoadSceneMode loadMode = LoadSceneMode.Single, bool activateOnLoad = true, int priority = 100)
		{
		}

		internal void LoadSceneWithData(AssetReference sceneDataRef, string key)
		{
		}

		internal void LoadScene(AssetReference sceneRef, string key)
		{
		}

		private void OnDataLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
		}

		private void OnSceneLoadCompleted(AsyncOperationHandle<SceneInstance> obj)
		{
		}

		internal void LoadCustomMap(GBCustomMaps.Map map, MonoBehaviour runner)
		{
		}

		[IteratorStateMachine(typeof(_003CNotifyWhenReadyToActivate_003Ed__33))]
		private IEnumerator NotifyWhenReadyToActivate()
		{
			return null;
		}

		private void OnCustomSceneCompleted(AsyncOperation op)
		{
		}

		public void ActivateScene()
		{
		}

		private void OnActivated(AsyncOperation obj)
		{
		}

		public float PercentComplete()
		{
			return 0f;
		}
	}
}
