using System;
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

		[Tooltip("Texto principal (letra grande).")]
		[Header("Textos")]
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

		[Tooltip("Escala de tamaño de este boton (1 = tamaño del Rect Transform). Tambien editable para todos a la vez en el componente MobileTouchControls.")]
		[Range(0.3f, 2.5f)]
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

		[NonSerialized]
		public Sprite iconSprite;

		[Tooltip("Color del estilo Xbox (sustituye al amarillo de las piezas). Por defecto el dorado FFC000.")]
		public Color colorXbox;

		[Tooltip("Borde de los botones simplificados en el estilo Xbox. Por defecto negro, como las piezas Xbox.")]
		public Color bordeXbox;

		[Tooltip("No envia ningun boton al mando virtual; solo llama a 'alPulsar' al tocarlo (boton del invocador).")]
		public bool sinMando;

		[NonSerialized]
		public Action alPulsar;

		[Tooltip("Boton de los controles simplificados: 1 Manos, 2 Golpe, 3 Saltar; 0 = avanzados.")]
		public int rolSimple;

		private Image _icon;

		public bool ResaltadoExterno;

		private bool _padPressed;

		private int _latchUntilFrame;

		private int _pointerId;

		private CanvasGroup _group;

		private const float TiempoPulsado = 0.07f;

		private const float VisualMinimo = 0.08f;

		private static readonly Color TonoSombra;

		private const float BajadaIcono = 6f;

		private const float DistanciaSombra = 9f;

		private float _presion;

		private float _visualHasta;

		private Image _iconSombra;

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

		public int GrupoDeslizar => 0;

		public int DedoActual => 0;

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

		private void AplicarIcono(bool visible)
		{
		}

		private void AnimarIcono()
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

		public void TomarDedo(int pointerId)
		{
		}

		public void SoltarDedo()
		{
		}

		public float DistanciaRelativa(Vector2 pantalla, Camera camara)
		{
			return 0f;
		}

		public bool ContienePunto(Vector2 pantalla, Camera camara)
		{
			return false;
		}
	}
}
