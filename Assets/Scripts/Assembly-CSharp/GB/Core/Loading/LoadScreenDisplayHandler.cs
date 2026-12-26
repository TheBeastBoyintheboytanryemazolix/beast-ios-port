using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace GB.Core.Loading
{
	public class LoadScreenDisplayHandler : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CLoadConfig_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LoadScreenDisplayHandler _003C_003E4__this;

			private ResourceRequest _003Crequest_003E5__2;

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
			public _003CLoadConfig_003Ed__17(int _003C_003E1__state)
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

		[SerializeField]
		private RawImage _backgroundImage;

		[SerializeField]
		private RawImage _foregroundImage;

		[SerializeField]
		private TextReplacer _mainTitle;

		[SerializeField]
		private TextReplacer _subTitle;

		[SerializeField]
		private TextReplacer _loadingText;

		[SerializeField]
		private Canvas _loadingCanvas;

		[SerializeField]
		private RectTransform _loadingTransform;

		[SerializeField]
		private Transform _layoutParent;

		public Image ProgressBar;

		private Dictionary<UnityEngine.Object, LoadScreenLayoutManager> _forgroundLayouts;

		private string _subTitleCode;

		private string _titleCode;

		private string _backgroundLevel;

		private string _gameMode;

		private LoadingScreenArchive _screenArchieve;

		private LoadScreenLayoutManager _currentLayout;

		private float _totalLoaded;

		[IteratorStateMachine(typeof(_003CLoadConfig_003Ed__17))]
		public IEnumerator LoadConfig()
		{
			return null;
		}

		public bool HasLoadedConfig()
		{
			return false;
		}

		private void Start()
		{
		}

		private void NetClientExit_OnClientDisconnected(string reason)
		{
		}

		private void OnDestroy()
		{
		}

		public void Reregister()
		{
		}

		private void Update()
		{
		}

		private void SetTotalLoaded(float loadedClients)
		{
		}

		public void SetSceneLoading(string name)
		{
		}

		public void SetGameModeLoading(string name)
		{
		}

		public void SetSubTitle(string name)
		{
		}

		public void DirectSetTitle(string text)
		{
		}

		public void SetTitle(string name)
		{
		}

		public void GenerateLoadingScreen()
		{
		}

		public void SelectTitle()
		{
		}

		public void SelectSubTitle()
		{
		}

		public void SelectBackgroundImage()
		{
		}

		public void SelectOverlay()
		{
		}

		private LoadScreenLayoutManager GetLayoutFor(LoadingScreenArchive.Hint selectedHint)
		{
			return null;
		}

		public void ShowImage()
		{
		}

		public void HideImage()
		{
		}

		public void RepositionImage()
		{
		}

		public Texture RandomImage(Texture[] options)
		{
			return null;
		}

		public void SetupForMenu()
		{
		}
	}
}
