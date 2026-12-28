using System.Collections.Generic;
using GB.Input;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Users;
using UnityEngine.SceneManagement;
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

		private class VisualSimple
		{
			public Image icono;

			public Image insignia;

			public Image iconoMantener;

			public Image progreso;

			public float diametroProgreso;

			public Image aroXbox;

			public float diametroAroXbox;

			public float grosorAroXbox;
		}

		public const string ResourcePath = "MobileTouchControls";

		[Tooltip("Crear los controles en Android/iOS.")]
		[Header("Cuando se activan")]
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
		[Tooltip("Opacidad de TODO el conjunto (se multiplica por la de cada elemento).")]
		[Range(0f, 1f)]
		public float globalOpacity;

		[Range(0.2f, 1f)]
		[Tooltip("Opacidad general por defecto (instalacion nueva y Restablecer todo). Una disposicion guardada conserva la del jugador.")]
		[Header("Estilo Xbox (2026-11-05)")]
		public float opacidadXboxPorDefecto;

		[Tooltip("Grosor del borde negro de los botones simplificados, en fraccion del diametro (los avanzados: 0.047).")]
		[Range(0.01f, 0.15f)]
		public float grosorAroXbox;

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

		[Tooltip("LT/RT como zonas grandes en las esquinas superiores en vez de botones.")]
		[Header("Modos (editor de controles)")]
		public bool triggerZones;

		[Tooltip("Joystick flotante: aparece donde se toca dentro de su zona.")]
		public bool floatingStick;

		[Tooltip("Zonas LT/RT: siempre visibles, solo visibles al tocarlas, o sin ningun cambio al tocarlas.")]
		public ZoneFeedback zoneFeedback;

		[Tooltip("Deslizar el dedo entre A/B/X/Y (y entre LT/RT) pulsa el boton al que llega y suelta el anterior.")]
		public bool slideBetweenButtons;

		public int controlStyle;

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

		private static readonly Dictionary<string, string> RotulosIngles;

		private readonly Dictionary<TouchActionButton, string> _rotuloOriginal;

		private int _idioma;

		private float _proximoIdioma;

		public TouchActionButton summonButton;

		private static string _escenaActiva;

		private Canvas _lienzo;

		private bool _lienzoBuscado;

		private float _proximoEstiloEditor;

		private bool _selectWasDown;

		private int _selectLabelState;

		public const int RolManos = 1;

		public const int RolGolpe = 2;

		public const int RolSaltar = 3;

		[Tooltip("Controles simplificados (dos pulgares) en vez de los avanzados (como un mando). Solo en partida.")]
		public bool simplified;

		public TouchActionButton simpleManos;

		public TouchActionButton simpleGolpe;

		public TouchActionButton simpleSaltar;

		public FloatingStickZone simpleStickZone;

		[Header("Simplificados: gestos (segundos y margenes)")]
		[Tooltip("Mantener MANOS este tiempo = agarrar con las dos manos (antes del agarre del juego, 0.2 s).")]
		public float ManosAmbas;

		[Tooltip("Mantener GOLPE este tiempo = cabezazo.")]
		public float GolpeCabezazo;

		[Tooltip("Duracion de la pulsacion generada para patada y cabezazo.")]
		public float Pulso;

		[Tooltip("Distancia al centro de un boton (1 = su borde) a la que el pulgar deslizado lo pulsa.")]
		public float TreparEntrada;

		[Tooltip("Distancia a la que el pulgar deslizado lo suelta (mayor que la de entrada: no parpadea en el borde).")]
		public float TreparSalida;

		private bool _treparGesto;

		[Tooltip("Mantener SALTAR este tiempo = tumbarse (X); antes, al soltar es un salto.")]
		public float SaltarTumbar;

		[Tooltip("Lo que tarda X en tumbar en el juego (solo para el aro de progreso de SALTAR).")]
		public float TumbarJuego;

		[Tooltip("Duracion de la pulsacion de A al soltar SALTAR.")]
		public float PulsoSalto;

		[Tooltip("MANOS solo levanta (Y) si el pulgar esta mas lejos que esto de GOLPE.")]
		public float LevantarLejosDeGolpe;

		private bool _golpeGesto;

		private bool _manosGesto;

		private float _saltarDesde;

		private bool _saltarTumbado;

		private bool _saltarDirecto;

		private float _saltoHasta;

		private float _manosDesde;

		private bool _manosDerecha;

		private float _golpeDesde;

		private bool _golpeCabezazo;

		private float _patadaHasta;

		private float _cabezazoHasta;

		private static readonly Color XboxNegro;

		private readonly Dictionary<TouchActionButton, VisualSimple> _visuales;

		private Image _iconoZona;

		public static int CurrentStyle => 0;

		public static ZoneFeedback CurrentZoneFeedback => ZoneFeedback.Always;

		public static MobileTouchControls Instance => null;

		public TouchControlsLayout DefaultLayout => null;

		public bool IsEditing => false;

		private static string EscenaActiva => null;

		private Canvas LienzoPropio => null;

		public bool ZonesActiveNow => false;

		public bool FloatingStickActiveNow => false;

		public bool SimplifiedActiveNow => false;

		public static bool IsRunRequestedFor(InputUser user)
		{
			return false;
		}

		public static bool IsClimbRequestedFor(InputUser user)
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

		private void TraducirRotulos()
		{
		}

		private void EnsureExtraElements()
		{
		}

		private TouchActionButton CreateSummonButton()
		{
			return null;
		}

		private static TouchActionButton CreateTriggerZone(RectTransform parent, bool left)
		{
			return null;
		}

		private static FloatingStickZone CreateStickZone(RectTransform parent, VirtualStick stick)
		{
			return null;
		}

		private static void AlCambiarEscena(Scene anterior, Scene nueva)
		{
		}

		private static bool EsEscenaDeMenu(string sceneName)
		{
			return false;
		}

		private bool IsMenuScene()
		{
			return false;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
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

		private void DeslizarDedos()
		{
		}

		private static bool PosicionDelDedo(int pointerId, out Vector2 posicion)
		{
			posicion = default;
			return false;
		}

		internal static void FijarAlfa(CanvasGroup grupo, float alfa)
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

		private void EnsureSimplifiedElements()
		{
		}

		public void GBPrepararPrefab()
		{
		}

		private TouchActionButton CrearBotonSimple(string nombre, int rol, GamepadButton boton, Vector2 posicion, float diametro, Color color)
		{
			return null;
		}

		private void TraducirSimplificados(bool espanol)
		{
		}

		public static string NombreSimple(int rol, bool espanol)
		{
			return null;
		}

		private void AplicarEstiloSimplificados()
		{
		}

		private void EstiloBotonSimple(TouchActionButton b, Sprite alTocar, Sprite alMantener, bool xbox)
		{
		}

		private static void Colocar(RectTransform r, Vector2 min, Vector2 max)
		{
		}

		private void ProgresoMantener(TouchActionButton b, float progreso)
		{
		}

		private void AplicarSimplificados()
		{
		}

		private static void Resaltar(TouchActionButton b, bool valor)
		{
		}

		private static bool Pulsado(TouchActionButton b)
		{
			return false;
		}

		private void Sumar(GamepadButton boton, bool valor)
		{
		}

		private static bool EncimaDe(TouchActionButton b, Vector2 pantalla, Camera camara)
		{
			return false;
		}

		private Camera CamaraDelCanvas()
		{
			return null;
		}

		private void SoltarSimplificados()
		{
		}
	}
}
