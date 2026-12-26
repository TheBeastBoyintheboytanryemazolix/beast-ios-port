using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GB.Setup;
using UnityEngine;
using UnityEngine.InputSystem;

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

		[CompilerGenerated]
		private sealed class _003CLoadConfigs_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PersistantButtonController _003C_003E4__this;

			private ResourceRequest _003CmenuInputConfigAsyncLoadRequest_003E5__2;

			private ResourceRequest _003CprefabAsyncLoadRequest_003E5__3;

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
			public _003CLoadConfigs_003Ed__31(int _003C_003E1__state)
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

		private const string rightAlignedPrefabPath = "Menu/PersistantButtonPair";

		private const string leftAlignedPrefabPath = "Menu/PersistantButtonPair-Left";

		private const string uiConfigPath = "Menu/MenuInputConfig";

		private const float k_SwitchButtonVerticalSpacing = 40f;

		private InputDevice m_LastDetectedDevice;

		private ControllerType _controllerType;

		public GameObject standardButtonParent;

		public GameObject customButtonParent;

		public GameObject systemButtonParent;

		public GameObject customButtonParentLeft;

		[Tooltip("Mostrar la barra de ayudas de botones (PersistantMenuUI). Desactivada por defecto.")]
		public bool showPromptBar;

		private CanvasGroup _promptBarGroup;

		private GameObject rightAlignedPrefab;

		private GameObject leftAlignedPrefab;

		private List<ElementContainer> buttons;

		private MenuInputConfig tracker;

		private ControllerGUIDContainer[] overridingcontroller;

		private bool _showingSystemButtons;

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

		public bool HasFinishedAsyncLoading()
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CLoadConfigs_003Ed__31))]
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

		private void ApplyPromptBarVisibility()
		{
		}

		private void OnLanguageChanged()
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

		public void ShowAllButtons()
		{
		}

		public void HideAllButtons()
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

		private ElementContainer GenerateEC(InputMapActions action, Transform parent, ButtonHorizontalAlignment buttonHorizontalAlignment = ButtonHorizontalAlignment.Right)
		{
			return default;
		}
	}
}
