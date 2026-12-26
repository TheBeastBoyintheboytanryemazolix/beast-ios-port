using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace GB.MobileControls
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	public class TouchActionButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		public enum Shape
		{
			Circle = 0,
			RoundedRect = 1
		}

		[Header("Accion")]
		[Tooltip("Boton del mando virtual que se pulsa. Con las asignaciones del juego (como un mando de Xbox): South (A)=Saltar/Aceptar, East (B)=Cabezazo, mantener=caer/Cancelar, West (X)=Patada, North (Y)=Levantar, LeftShoulder/RightShoulder=agarrar con la mano izquierda/derecha, Start=pausa.")]
		public GamepadButton gamepadButton;

		[Header("Textos")]
		[Tooltip("Texto principal (letra grande).")]
		public string letter;

		[Tooltip("Texto pequeño bajo la letra. Puede quedar vacio.")]
		public string caption;

		[Tooltip("ZONAS LT/RT (2026-09-23): es una zona de toque grande (estilo Standoff 2) en vez de un boton. MobileTouchControls la muestra solo con 'triggerZones' activo; el editor cambia su color de relleno junto con el del borde.")]
		public bool isZone;

		[Header("Aspecto")]
		public Shape shape;

		[Tooltip("Color de la letra.")]
		public Color accentColor;

		[Tooltip("Color del relleno. Transparente por defecto (el boton sigue recibiendo toques aunque no se vea).")]
		public Color fillColor;

		[Tooltip("Color del relleno mientras se pulsa (una ligera respuesta visual).")]
		public Color pressedFillColor;

		[Tooltip("Color del borde.")]
		public Color borderColor;

		[Tooltip("Grosor del borde, en unidades del Canvas (pantalla de referencia 1920x1080). Se ignora en los botones circulares si se asigna un 'Ring Sprite'.")]
		[Range(1f, 20f)]
		public float borderWidth;

		public Color captionColor;

		[Tooltip("Muestra el borde.")]
		public bool showRing;

		public float letterSize;

		public float captionSize;

		[Range(0f, 1f)]
		public float idleAlpha;

		[Range(0f, 1f)]
		public float pressedAlpha;

		[Range(0.6f, 1f)]
		[Tooltip("Escala mientras esta pulsado.")]
		public float pressedScale;

		[Range(0.3f, 2.5f)]
		[Tooltip("Escala de tamaño de este boton (1 = tamaño del Rect Transform). Tambien editable para todos a la vez en el componente MobileTouchControls.")]
		public float sizeScale;

		[Header("Sprites (vacio = generados por codigo)")]
		public Sprite backgroundSprite;

		[Tooltip("Sprite del borde (solo forma circular). Vacio = aro generado con el grosor 'Border Width'.")]
		public Sprite ringSprite;

		[Header("Referencias (se rellenan solas si estan vacias)")]
		public Image background;

		public Image ring;

		public TMP_Text letterText;

		public TMP_Text captionText;

		private bool _padPressed;

		private int _latchUntilFrame;

		private int _pointerId;

		private CanvasGroup _group;

		public bool TouchPressed { get; private set; }

		public bool PadPressed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsDown => false;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void Latch()
		{
		}

		private void Update()
		{
		}

		public void ResolveReferences()
		{
		}

		public void ApplyStyle()
		{
		}

		private void RefreshVisual()
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}
	}
}
