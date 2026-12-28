using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GB.View.UI;
using UnityEngine;
using UnityEngine.UI;

namespace GB.Setup
{
	public class GlobalSceneLoader : MonoBehaviour
	{
		[Serializable]
		private struct LogoSplash
		{
			public float fadeInTime;

			public Texture2D logoImage;

			public float showTime;

			public float fadeOutTime;

			public float fadeScale;

			public LogoSplash(Texture2D _logo, float _fadeIn, float _fadeOut, float _show, float _fadeScale)
			{
				fadeInTime = 0f;
				logoImage = null;
				showTime = 0f;
				fadeOutTime = 0f;
				fadeScale = 0f;
			}
		}

		public delegate bool ScreenWaitingCheckDelegate();

		[CompilerGenerated]
		private sealed class _003CDisplaySplashScreen_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			public int splash;

			public ScreenWaitingCheckDelegate isWaitingCheck;

			private float _003Ctime_003E5__2;

			private float _003CchangeSize_003E5__3;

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
			public _003CDisplaySplashScreen_003Ed__37(int _003C_003E1__state)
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
		private sealed class _003CFadeLoading_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			private float _003Ctime_003E5__2;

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
			public _003CFadeLoading_003Ed__36(int _003C_003E1__state)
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
		private sealed class _003CLoadAsyncResources_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			private int _003Ci2_003E5__2;

			private IPostAsyncLoadingActivator _003Cactivator_003E5__3;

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
			public _003CLoadAsyncResources_003Ed__34(int _003C_003E1__state)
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
		private sealed class _003CLoadGlobal_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			private int _003Ci_003E5__2;

			private IDeferredActivator _003Cactivator_003E5__3;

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
			public _003CLoadGlobal_003Ed__33(int _003C_003E1__state)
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
		private sealed class _003CLoadMenu_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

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
			public _003CLoadMenu_003Ed__35(int _003C_003E1__state)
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
		private sealed class _003CStart_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GlobalSceneLoader _003C_003E4__this;

			private int _003Ci_003E5__2;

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
			public _003CStart_003Ed__39(int _003C_003E1__state)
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

		public static GlobalSceneLoader Instance;

		public static readonly string GLOBAL_LOAD_SCENE;

		public static readonly string BOOT_LOAD_SCENE;

		[SerializeField]
		private List<LogoSplash> _logos;

		[SerializeField]
		private RawImage _logoImage;

		[SerializeField]
		private float _loadFadeTime;

		[SerializeField]
		private GameObject _loadingScreen;

		[SerializeField]
		private CanvasGroup _loadCanvas;

		[SerializeField]
		private UIController _loadingUI;

		[SerializeField]
		private GameObject _bootCameraHelper;

		private AsyncOperation globalLoader;

		private AsyncOperation menuLoader;

		private bool _skipping;

		private bool _startResourcesLoaded;

		private List<IDeferredActivator> m_DefferedActivators;

		private List<IAsyncResourceLoader> m_AsyncResourceLoaders;

		private List<IPostAsyncLoadingActivator> m_PostAsyncLoadingActivators;

		public bool StartResourcesLoaded => _startResourcesLoaded;

		private void RegisterDeferredActivatorInternal(IDeferredActivator activator)
		{
			if (activator == null) return;
			if (m_DefferedActivators == null) m_DefferedActivators = new List<IDeferredActivator>();
			if (!m_DefferedActivators.Contains(activator)) m_DefferedActivators.Add(activator);
		}

		private void RegisterAsyncResourceLoaderInternal(IAsyncResourceLoader loader)
		{
			if (loader == null) return;
			if (m_AsyncResourceLoaders == null) m_AsyncResourceLoaders = new List<IAsyncResourceLoader>();
			if (!m_AsyncResourceLoaders.Contains(loader)) m_AsyncResourceLoaders.Add(loader);
		}

		private void RegisterPostAsyncLoadingActivatorInternal(IPostAsyncLoadingActivator activator)
		{
			if (activator == null) return;
			if (m_PostAsyncLoadingActivators == null) m_PostAsyncLoadingActivators = new List<IPostAsyncLoadingActivator>();
			if (!m_PostAsyncLoadingActivators.Contains(activator)) m_PostAsyncLoadingActivators.Add(activator);
		}

		private void UnregisterDeferredActivatorInternal(IDeferredActivator activator)
		{
			if (m_DefferedActivators != null) m_DefferedActivators.Remove(activator);
		}

		private void UnregisterAsyncResourceLoaderInternal(IAsyncResourceLoader loader)
		{
			if (m_AsyncResourceLoaders != null) m_AsyncResourceLoaders.Remove(loader);
		}

		private void UnregisterPostAsyncLoadingActivatorInternal(IPostAsyncLoadingActivator activator)
		{
			if (m_PostAsyncLoadingActivators != null) m_PostAsyncLoadingActivators.Remove(activator);
		}

		public static void RegisterDeferredActivator(IDeferredActivator activator)
		{
			if (Instance != null) Instance.RegisterDeferredActivatorInternal(activator);
		}

		public static void RegisterAsyncResourceLoader(IAsyncResourceLoader loader)
		{
			if (Instance != null) Instance.RegisterAsyncResourceLoaderInternal(loader);
		}

		public static void RegisterPostAsyncLoadingActivator(IPostAsyncLoadingActivator activator)
		{
			if (Instance != null) Instance.RegisterPostAsyncLoadingActivatorInternal(activator);
		}

		public static void UnregisterDeferredActivator(IDeferredActivator activator)
		{
			if (Instance != null) Instance.UnregisterDeferredActivatorInternal(activator);
		}

		public static void UnregisterAsyncResourceLoader(IAsyncResourceLoader loader)
		{
			if (Instance != null) Instance.UnregisterAsyncResourceLoaderInternal(loader);
		}

		public static void UnregisterPostAsyncLoadingActivator(IPostAsyncLoadingActivator activator)
		{
			if (Instance != null) Instance.UnregisterPostAsyncLoadingActivatorInternal(activator);
		}

		[IteratorStateMachine(typeof(_003CLoadGlobal_003Ed__33))]
		private IEnumerator LoadGlobal()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CLoadAsyncResources_003Ed__34))]
		private IEnumerator LoadAsyncResources()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CLoadMenu_003Ed__35))]
		private IEnumerator LoadMenu()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CFadeLoading_003Ed__36))]
		private IEnumerator FadeLoading()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDisplaySplashScreen_003Ed__37))]
		private IEnumerator DisplaySplashScreen(int splash, ScreenWaitingCheckDelegate isWaitingCheck)
		{
			return null;
		}

		private void Awake()
		{
			Instance = this;
			if (m_DefferedActivators == null) m_DefferedActivators = new List<IDeferredActivator>();
			if (m_AsyncResourceLoaders == null) m_AsyncResourceLoaders = new List<IAsyncResourceLoader>();
			if (m_PostAsyncLoadingActivators == null) m_PostAsyncLoadingActivators = new List<IPostAsyncLoadingActivator>();
			_startResourcesLoaded = false;
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__39))]
		private IEnumerator Start()
		{
			return null;
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
			globalLoader = null;
			menuLoader = null;
		}

		private bool IsBlocked()
		{
			return false;
		}

		private bool IsWaitingOnAsyncResourceLoading()
		{
			if (m_AsyncResourceLoaders == null) return false;
			for (int i = 0; i < m_AsyncResourceLoaders.Count; i++)
			{
				IAsyncResourceLoader loader = m_AsyncResourceLoaders[i];
				if (loader != null && !loader.HasFinishedAsyncLoading()) return true;
			}
			return false;
		}

		private bool AnyButtonCheck()
		{
			return false;
		}
	}
}
