using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GB.Core;
using GB.Setup;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Menu
{
	public class PersistantButtonController : MonoBehaviour, IAsyncResourceLoader
	{
		public enum ButtonHorizontalAlignment
		{
			Right = 0,
			Left = 1
		}

		private struct ControllerGUIDContainer
		{
			public ControllerType action;

			public string[] guids;

			public ControllerGUIDContainer(ControllerType type, string[] guidList)
			{
				action = ControllerType.None;
				guids = null;
			}
		}

		public enum ControllerType
		{
			None = 0,
			Xbox = 1,
			PS4 = 2,
			KBM = 3,
			Switch = 4,
			Switch_Horizontal = 5
		}

		private struct ElementContainer
		{
			public InputMapActions action;

			public PersistantButtonElement element;

			public ElementContainer(InputMapActions ac, PersistantButtonElement elem)
			{
				action = InputMapActions.Accept;
				element = null;
			}
		}

		private sealed class _003CLoadConfigs_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PersistantButtonController _003C_003E4__this;

			private LoadResourceTask<MenuInputConfig> _003CmenuInputConfigAsyncLoadRequest_003E5__2;

			private LoadResourceTask<GameObject> _003CprefabRightAsyncLoadRequest_003E5__3;

			private LoadResourceTask<GameObject> _003CprefabLeftAsyncLoadRequest_003E5__4;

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
			public _003CLoadConfigs_003Ed__32(int _003C_003E1__state)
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

		private sealed class _003CGenerateEC_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ButtonHorizontalAlignment buttonHorizontalAlignment;

			public PersistantButtonController _003C_003E4__this;

			public Transform parent;

			public InputMapActions action;

			private AsyncOperationHandle<GameObject> _003CcreateTask_003E5__2;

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
			public _003CGenerateEC_003Ed__55(int _003C_003E1__state)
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
		private sealed class _003CLoadConfigs_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PersistantButtonController _003C_003E4__this;

			private LoadResourceTask<MenuInputConfig> _003CmenuInputConfigAsyncLoadRequest_003E5__2;

			private LoadResourceTask<GameObject> _003CprefabRightAsyncLoadRequest_003E5__3;

			private LoadResourceTask<GameObject> _003CprefabLeftAsyncLoadRequest_003E5__4;

			private int[] _003C_003E7__wrap4;

			private int _003C_003E7__wrap5;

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
			public _003CLoadConfigs_003Ed__34(int _003C_003E1__state)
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
		private sealed class _003CGenerateEC_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ButtonHorizontalAlignment buttonHorizontalAlignment;

			public PersistantButtonController _003C_003E4__this;

			public Transform parent;

			public InputMapActions action;

			private AsyncOperationHandle<GameObject> _003CcreateTask_003E5__2;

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
			public _003CGenerateEC_003Ed__57(int _003C_003E1__state)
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
		private AssetReference rightAlignedPrefabPath;

		[SerializeField]
		private AssetReference leftAlignedPrefabPath;

		[SerializeField]
		private AssetReference uiConfigPath;

		private const float k_SwitchButtonVerticalSpacing = 40f;

		[SerializeField]
		private Canvas _uiCanvas;

		private InputDevice m_LastDetectedDevice;

		private ControllerType _controllerType;

		public GameObject standardButtonParent;

		public GameObject customButtonParent;

		public GameObject systemButtonParent;

		public GameObject customButtonParentLeft;

		private List<ElementContainer> buttons;

		private MenuInputConfig tracker;

		private ControllerGUIDContainer[] overridingcontroller;

		private bool _showingSystemButtons;

		private Coroutine _loadRoutine;

		private bool _hasErrors;

		private GameObject rightAlignedPrefab;

		private GameObject leftAlignedPrefab;

		public ControllerType ShownController
		{
			get
			{
				return ControllerType.None;
			}
			set
			{
			}
		}

		public bool ShowSystemButtons
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void BeginAsyncLoading()
		{
		}

		public IList<object> GetAssetKeys()
		{
			return null;
		}

		public bool HasFinishedAsyncLoading()
		{
			return false;
		}

		public bool HasErrors()
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CLoadConfigs_003Ed__34))]
		private IEnumerator LoadConfigs()
		{
			return null;
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void OnLanguageChanged(Locale locale)
		{
		}

		public void UpdateButtonText(InputMapActions action, string text, bool upperCase = true, bool shouldLocalise = true)
		{
		}

		public Action GetCallbackForAction(InputMapActions action)
		{
			return null;
		}

		public void SetButtonCallback(InputMapActions action)
		{
		}

		public void SetButtonCallback(InputMapActions action, Action callback)
		{
		}

		public void RemoveButtonCallback(InputMapActions action, Action callback)
		{
		}

		public void RemoveButtonCallbacks(InputMapActions action)
		{
		}

		private void CheckActiveController()
		{
		}

		private void UpdateControllerType()
		{
		}

		public InputMapActions[] CurrentlyShownInputs()
		{
			return null;
		}

		public void ShowButton(InputMapActions action)
		{
		}

		public void HideButton(InputMapActions action)
		{
		}

		public void UnuseButton(InputMapActions action)
		{
		}

		public void ShowAllButtons()
		{
		}

		public void HideAllButtons(bool clearActives = true)
		{
		}

		public void RefreshHiddenButtons()
		{
		}

		public void ShowMainButtons()
		{
		}

		public void HideMainButtons()
		{
		}

		public void HideAllCustomButtons()
		{
		}

		[IteratorStateMachine(typeof(_003CGenerateEC_003Ed__57))]
		private IEnumerator GenerateEC(InputMapActions action, Transform parent, ButtonHorizontalAlignment buttonHorizontalAlignment = ButtonHorizontalAlignment.Right)
		{
			return null;
		}

		private void OnLanguageChanged()
		{
		}

		public void HideAllButtons()
		{
		}
	}
}
