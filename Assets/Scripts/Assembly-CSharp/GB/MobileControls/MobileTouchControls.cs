using System.Collections.Generic;
using GB.Input;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Users;
using UnityEngine.UI;

namespace GB.MobileControls
{
	[DisallowMultipleComponent]
	public class MobileTouchControls : MonoBehaviour
	{
		public enum VisibilityMode
		{
			InGameOnly = 0,
			Always = 1
		}

		public enum ZoneFeedback
		{
			Always = 0,
			OnlyWhenPressed = 1,
			None = 2
		}

		public const string ResourcePath = "MobileTouchControls";

		[Header("Cuando se activan")]
		[Tooltip("Crear los controles en Android/iOS.")]
		public bool enableOnMobile;

		[Tooltip("Crear los controles tambien en el Editor de Unity. El mando virtual se une al jugador del teclado. Para usarlos con el raton como si fuera un dedo, ver MobileControlsMouseSimulator.")]
		public bool enableInEditor;

		[Tooltip("InGameOnly: solo se ven dentro de un mapa (no en el menu ni en la carga inicial).")]
		public VisibilityMode visibility;

		[Tooltip("Segundos sin tocar la pantalla tras los que los controles se desvanecen (0 = nunca). Un toque los vuelve a mostrar.")]
		public float autoHideSeconds;

		[Tooltip("Ocultar los controles tactiles si hay un mando fisico conectado (Bluetooth/USB).")]
		public bool hideWhenPhysicalGamepad;

		[Header("Aspecto general")]
		[Range(0f, 1f)]
		[Tooltip("Opacidad de TODO el conjunto (se multiplica por la de cada elemento).")]
		public float globalOpacity;

		[Tooltip("Ajustar el contenido a la zona segura de la pantalla (muescas y bordes redondeados).")]
		public bool useSafeArea;

		[Tooltip("Orden de dibujo del Canvas (mayor = por encima).")]
		public int sortingOrder;

		[Tooltip("Aplicar los estilos del Inspector cada frame para verlos en vivo mientras juegas en el Editor (en el movil no hace falta).")]
		public bool liveStyleUpdate;

		[Header("Elementos (se rellenan solos si estan vacios)")]
		public RectTransform layoutRoot;

		public VirtualStick stick;

		public TouchActionPad pad;

		public TouchActionButton[] buttons;

		[Header("Sprites opcionales (los usa el menu de creacion)")]
		public Sprite circleSprite;

		public Sprite ringSprite;

		public Sprite roundedSprite;

		[Header("Modos (editor de controles)")]
		[Tooltip("LT/RT como zonas grandes en las esquinas superiores en vez de botones.")]
		public bool triggerZones;

		[Tooltip("Joystick flotante: aparece donde se toca dentro de su zona.")]
		public bool floatingStick;

		[Tooltip("Zonas LT/RT: siempre visibles, solo visibles al tocarlas, o sin ningun cambio al tocarlas.")]
		public ZoneFeedback zoneFeedback;

		public TouchActionButton leftZone;

		public TouchActionButton rightZone;

		public FloatingStickZone stickZone;

		private readonly HashSet<string> _layoutHidden;

		private bool _showHiddenElements;

		private int _modeStateKey;

		private static MobileTouchControls _instance;

		private CanvasGroup _rootGroup;

		private bool _wasVisible;

		private Rect _lastSafeArea;

		private Vector2Int _lastScreenSize;

		private float _pairTimer;

		private bool _physicalGamepadActive;

		private float _idleTimer;

		private float _fade;

		private UnityInputSystemManager _inputManager;

		private readonly Dictionary<GamepadButton, bool> _aggregate;

		private TouchControlsLayout _defaultLayout;

		private bool _editing;

		private bool _selectWasDown;

		private int _selectLabelState;

		public static ZoneFeedback CurrentZoneFeedback => ZoneFeedback.Always;

		public static MobileTouchControls Instance => null;

		public TouchControlsLayout DefaultLayout => null;

		public bool IsEditing => false;

		public bool ZonesActiveNow => false;

		public bool FloatingStickActiveNow => false;

		public static bool IsRunRequestedFor(InputUser user)
		{
			return false;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Bootstrap()
		{
		}

		private bool ShouldRunOnThisPlatform()
		{
			return false;
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void EnsureExtraElements()
		{
		}

		private static TouchActionButton CreateTriggerZone(RectTransform parent, bool left)
		{
			return null;
		}

		private static FloatingStickZone CreateStickZone(RectTransform parent, VirtualStick stick)
		{
			return null;
		}

		private bool IsMenuScene()
		{
			return false;
		}

		public bool IsLayoutHidden(string id)
		{
			return false;
		}

		public void SetLayoutHidden(IEnumerable<string> hiddenIds, bool showHidden)
		{
		}

		public bool IsHiddenByMode(GameObject element)
		{
			return false;
		}

		private void RefreshModeVisibility(bool force)
		{
		}

		public void BeginEdit()
		{
		}

		public void EndEdit()
		{
		}

		public void ApplySafeAreaNow()
		{
		}

		private void OnDestroy()
		{
		}

		public void ResolveReferences()
		{
		}

		[ContextMenu("Aplicar estilo a todos los elementos")]
		public void ApplyAllStyles()
		{
		}

		private void Update()
		{
		}

		private bool AnyControlHeld()
		{
			return false;
		}

		private bool IsVisibleNow()
		{
			return false;
		}

		private void PushInput()
		{
		}

		private void RefreshSelectLabel(bool inGame)
		{
		}

		private void ReleaseEverything()
		{
		}

		private void TryPairTouchscreenWithVirtualUser()
		{
		}

		private void ApplySafeArea(bool force)
		{
		}

		private static RectTransform NewRect(string name, Transform parent)
		{
			return null;
		}

		private static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
		{
		}

		private static void Stretch(RectTransform rect)
		{
		}

		private static Image AddImage(RectTransform rect, Color color, bool raycast)
		{
			return null;
		}

		private static TMP_Text AddText(string name, RectTransform parent, float y, float height)
		{
			return null;
		}

		private static TouchActionButton CreateButton(RectTransform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, GamepadButton gamepadButton, string letter, string caption, Color accent, TouchActionButton.Shape shape, float letterSize, float captionSize)
		{
			return null;
		}

		public static MobileTouchControls CreateDefaultHierarchy(Sprite circle = null, Sprite ring = null, Sprite rounded = null)
		{
			return null;
		}
	}
}
