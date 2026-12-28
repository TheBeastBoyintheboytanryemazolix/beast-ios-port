using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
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

		public SceneData SceneData => _sceneData;

		public AsyncOperationStatus Status => _status;

		public bool IsDone => _status != AsyncOperationStatus.None && !Loading && (Activated || !NeedsActivated);

		public bool Loading => (_dataLoading != null && !_dataLoading.IsDone) || (_sceneLoading.IsValid() && !_sceneLoading.IsDone) || (_activateLoading != null && !_activateLoading.isDone) || (_customLoading && _customSceneOp != null && !_customSceneOp.isDone);

		public bool Activated => _activateOnLoad || (_activateLoading != null && _activateLoading.isDone) || (_sceneLoading.IsValid() && _sceneLoading.IsDone && _sceneInstance.Scene.IsValid() && _sceneInstance.Scene.isLoaded);

		public bool NeedsActivated => !_activateOnLoad && _sceneLoading.IsValid() && _sceneLoading.IsDone && _status == AsyncOperationStatus.Succeeded && !Activated;

		internal SceneLoadTask(OnLoaded onComplete, LoadSceneMode loadMode = LoadSceneMode.Single, bool activateOnLoad = true, int priority = 100)
		{
			_onComplete = onComplete;
			_loadMode = loadMode;
			_activateOnLoad = activateOnLoad;
			_priority = priority;
			_status = AsyncOperationStatus.None;
		}

		internal void LoadSceneWithData(AssetReference sceneDataRef, string key)
		{
			_sceneDataRef = sceneDataRef;
			if (sceneDataRef == null)
			{
				_status = AsyncOperationStatus.Failed;
				_onComplete?.Invoke(this);
				return;
			}

			object data;
			_dataLoading = GB.Core.Resources.LoadLoadedAsset(sceneDataRef, key, out data, OnDataLoaded);
			_sceneData = data as SceneData;
			if (_dataLoading == null)
			{
				_status = AsyncOperationStatus.Failed;
				_onComplete?.Invoke(this);
			}
		}

		internal void LoadScene(SceneData sceneData, string key)
		{
			_sceneData = sceneData;
			LoadScene(sceneData != null ? sceneData.SceneRef : null, key);
		}

		internal void LoadScene(AssetReference sceneRef, string key)
		{
			_sceneLoadRef = sceneRef;
			if (sceneRef == null)
			{
				_status = AsyncOperationStatus.Failed;
				_onComplete?.Invoke(this);
				return;
			}

			try
			{
				_sceneLoading = Addressables.LoadSceneAsync(sceneRef, _loadMode, _activateOnLoad, _priority);
				if (!_sceneLoading.IsValid())
				{
					_status = AsyncOperationStatus.Failed;
					_onComplete?.Invoke(this);
					return;
				}
				_sceneLoading.Completed += OnSceneLoadCompleted;
			}
			catch (Exception exception)
			{
				_status = AsyncOperationStatus.Failed;
				Debug.LogException(exception);
				_onComplete?.Invoke(this);
			}
		}

		private void OnDataLoaded(AsyncOperationStatus status, AssetReference item, object data)
		{
			if (status != AsyncOperationStatus.Succeeded || !(data is SceneData))
			{
				_status = status == AsyncOperationStatus.None ? AsyncOperationStatus.Failed : status;
				_onComplete?.Invoke(this);
				return;
			}

			_sceneData = (SceneData)data;
			LoadScene(_sceneData.SceneRef, _sceneDataRef != null ? _sceneDataRef.RuntimeKey.ToString() : string.Empty);
		}

		private void OnSceneLoadCompleted(AsyncOperationHandle<SceneInstance> obj)
		{
			_status = obj.Status;
			if (obj.Status == AsyncOperationStatus.Succeeded)
			{
				_sceneInstance = obj.Result;
			}
			else
			{
				Debug.LogError("Addressables scene load failed: " + obj.OperationException);
			}
			_onComplete?.Invoke(this);
		}

		internal void LoadCustomMap(GBCustomMaps.Map map, MonoBehaviour runner)
		{
		}

		private IEnumerator NotifyWhenReadyToActivate()
		{
			while (_sceneLoading.IsValid() && !_sceneLoading.IsDone && _sceneLoading.PercentComplete < 0.9f)
			{
				yield return null;
			}
			if (NeedsActivated)
			{
				ActivateScene();
			}
		}

		private void OnCustomSceneCompleted(AsyncOperation op)
		{
			_customSceneOp = op;
			_customLoading = false;
			_status = AsyncOperationStatus.Succeeded;
			_onComplete?.Invoke(this);
		}

		public void ActivateScene()
		{
			if (!NeedsActivated) return;
			_activateLoading = _sceneInstance.ActivateAsync();
			if (_activateLoading != null)
			{
				_activateLoading.completed += OnActivated;
			}
		}

		private void OnActivated(AsyncOperation obj)
		{
			_activateLoading = obj;
		}

		public float PercentComplete()
		{
			if (_customLoading && _customSceneOp != null)
			{
				return Mathf.Clamp01(_customSceneOp.progress);
			}

			if (_sceneLoading.IsValid())
			{
				return Mathf.Clamp01(_sceneLoading.PercentComplete);
			}

			if (_dataLoading != null)
			{
				return Mathf.Clamp01(_dataLoading.PercentComplete());
			}

			return IsDone ? 1f : 0f;
		}
	}
}
