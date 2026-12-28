using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GB.Setup;
using UnityEngine;

namespace GB.Core.Loading
{
	public class LoadScreenSystem : MonoBehaviour, IAsyncResourceLoader
	{
		private sealed class _003CAwaitPrepPipeCompletion_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LoadScreenSystem _003C_003E4__this;

			public Action onComplete;

			private bool _003Ccomplete_003E5__2;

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
			public _003CAwaitPrepPipeCompletion_003Ed__51(int _003C_003E1__state)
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
		private sealed class _003CAwaitPrepPipeCompletion_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LoadScreenSystem _003C_003E4__this;

			public Action onComplete;

			private bool _003Ccomplete_003E5__2;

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
			public _003CAwaitPrepPipeCompletion_003Ed__57(int _003C_003E1__state)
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

		private const string LOADING_ADDRESSABLE_LABEL = "Loading";

		private float LoadScreenFadeTime;

		[CompilerGenerated]
		private static Action m_PreLoadingScreenShown;

		[CompilerGenerated]
		private static Action m_OnLoadingScreenShown;

		[CompilerGenerated]
		private static Action m_OnLoadingScreenHidden;

		private List<IEnumerator> _showPrepPipePrimedActions;

		private float minimumLoadScreenTime;

		private float timeOnLoadScreen;

		private bool HideFadeActive;

		private bool ShowFadeActive;

		private Action internalOnHideCompleted;

		private Action internalOnShowCompleted;

		private bool loadScreenActive;

		private CameraClearFlags loadScreenClearFlags;

		private Color loadScreenBackgroundColour;

		private LayerMask loadScreenCullMask;

		private CameraClearFlags inGameClearFlags;

		private Color inGameClearColour;

		private LayerMask inGameCullMask;

		private LoadScreenDisplayHandler _displayHandlerRef;

		[CompilerGenerated]
		private static Action m_PreLoadingScreenShown;

		[CompilerGenerated]
		private static Action m_OnLoadingScreenShown;

		[CompilerGenerated]
		private static Action m_OnLoadingScreenHidden;

		public bool LoadScreenActive => loadScreenActive;

		public bool Ocultandose => HideFadeActive;

		public LoadScreenDisplayHandler LoadingScreen => _displayHandlerRef;

		public static event Action PreLoadingScreenShown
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

		public static event Action OnLoadingScreenShown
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

		public static event Action OnLoadingScreenHidden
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

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			m_PreLoadingScreenShown = null;
			m_OnLoadingScreenShown = null;
			m_OnLoadingScreenHidden = null;
		}

		private void Awake()
		{
			_showPrepPipePrimedActions = new List<IEnumerator>();
			_displayHandlerRef = GetComponentInChildren<LoadScreenDisplayHandler>(true);
			GlobalSceneLoader.RegisterAsyncResourceLoader(this);
		}

		public void BeginAsyncLoading()
		{
			if (_displayHandlerRef != null && !_displayHandlerRef.HasLoadedConfig())
			{
				_displayHandlerRef.LoadConfig();
			}
		}

		public IList<object> GetAssetKeys()
		{
			var keys = new List<object> { LOADING_ADDRESSABLE_LABEL };
			if (_displayHandlerRef != null && _displayHandlerRef.LoadingScreenArchiveRef != null)
			{
				keys.Add(_displayHandlerRef.LoadingScreenArchiveRef);
			}
			return keys;
		}

		public bool HasFinishedAsyncLoading()
		{
			return _displayHandlerRef != null && !_displayHandlerRef.IsLoading;
		}

		public bool HasErrors()
		{
			return _displayHandlerRef != null && !_displayHandlerRef.IsLoading && !_displayHandlerRef.HasLoadedConfig();
		}

		private void Start()
		{
			if (_displayHandlerRef == null)
			{
				_displayHandlerRef = GetComponentInChildren<LoadScreenDisplayHandler>(true);
			}
			if (_showPrepPipePrimedActions == null) _showPrepPipePrimedActions = new List<IEnumerator>();
		}

		private void OnDestroy()
		{
			GlobalSceneLoader.UnregisterAsyncResourceLoader(this);
		}

		public void RepositionImage()
		{
		}

		private void Update()
		{
		}

		public void PrepareEventResponses()
		{
		}

		private void RegisterEventResponsesClient()
		{
		}

		private void RegisterEventResponsesServer()
		{
		}

		private void OnJoinedGame()
		{
		}

		private void PrepareLoadScreen()
		{
		}

		private void OnNewLevelLoad()
		{
		}

		private void HidePersistantUI()
		{
		}

		public void OverrideStoredCameraDetails(LayerMask newMask, CameraClearFlags clearFlags)
		{
		}

		public void RegisterPrepPipeRequirement(IEnumerator coroutine)
		{
		}

		public void ShowLoadingScreen(float minimumDisplayTime, Action onCompleteResponse = null, float fadeTimeOverride = -1f, bool overridePrepPipe = false)
		{
		}

		public void HideLoadingScreen(Action onCompleteResponse = null, float fadeTimeOverride = -1f, bool forceOverride = false)
		{
		}

		[IteratorStateMachine(typeof(_003CAwaitPrepPipeCompletion_003Ed__57))]
		[IteratorStateMachine(typeof(_003CAwaitPrepPipeCompletion_003Ed__51))]
		private IEnumerator AwaitPrepPipeCompletion(Action onComplete)
		{
			return null;
		}
	}
}
