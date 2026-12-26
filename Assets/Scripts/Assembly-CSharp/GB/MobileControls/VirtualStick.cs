using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GB.MobileControls
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	public class VirtualStick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
	{
		[Header("Referencias (se rellenan solas si estan vacias)")]
		public Image background;

		public Image knob;

		[Tooltip("Borde del fondo (hijo 'Ring'; se crea solo si falta).")]
		public Image ring;

		[Tooltip("Borde de la bola (hijo 'Ring' de 'Knob'; se crea solo si falta).")]
		public Image knobRing;

		[Header("Aspecto")]
		[Tooltip("Sprite del fondo. Vacio = circulo generado por codigo.")]
		public Sprite backgroundSprite;

		[Tooltip("Sprite de la bola. Vacio = circulo generado por codigo.")]
		public Sprite knobSprite;

		[Tooltip("Relleno del fondo. Transparente por defecto (sigue recibiendo toques).")]
		public Color fillColor;

		[Tooltip("Color del borde del fondo.")]
		public Color borderColor;

		[Range(1f, 30f)]
		[Tooltip("Grosor del borde del fondo, en unidades del Canvas.")]
		public float borderWidth;

		[Tooltip("Relleno de la bola. Transparente por defecto.")]
		public Color knobFillColor;

		[Tooltip("Color del borde de la bola.")]
		public Color knobBorderColor;

		[Range(1f, 30f)]
		[Tooltip("Grosor del borde de la bola, en unidades del Canvas.")]
		public float knobBorderWidth;

		[Range(0f, 1f)]
		[Tooltip("Opacidad del conjunto cuando NO se toca.")]
		public float idleAlpha;

		[Range(0f, 1f)]
		[Tooltip("Opacidad del conjunto mientras se toca.")]
		public float pressedAlpha;

		[Header("Comportamiento")]
		[Range(0.2f, 1.2f)]
		[Tooltip("Recorrido maximo de la bola, como fraccion del radio del fondo.")]
		public float travel;

		[Range(0f, 0.9f)]
		[Tooltip("Zona muerta: por debajo de este valor (0-1) la entrada se ignora.")]
		public float deadZone;

		[Range(0.3f, 2.5f)]
		[Tooltip("Escala de tamaño del joystick (1 = tamaño del Rect Transform).")]
		public float sizeScale;

		[Header("Correr (mantener el joystick empujado)")]
		public bool runEnabled;

		[Range(0.3f, 1f)]
		[Tooltip("Cuanto hay que empujar el joystick (0-1) para empezar a contar.")]
		public float runThreshold;

		[Range(0f, 3f)]
		[Tooltip("Segundos que hay que mantenerlo empujado para empezar a correr.")]
		public float runHoldSeconds;

		[Range(0f, 1f)]
		[Tooltip("Si el joystick vuelve por debajo de este valor (0-1), se deja de correr.")]
		public float runKeepThreshold;

		[Tooltip("Color del borde del fondo mientras se corre.")]
		public Color runBorderColor;

		[Tooltip("Color del borde de la bola mientras se corre.")]
		public Color runKnobBorderColor;

		[Tooltip("Relleno de la bola mientras se corre.")]
		public Color runKnobFillColor;

		private int _pointerId;

		private CanvasGroup _group;

		private float _runTimer;

		private float _runBlend;

		public Vector2 Value { get; private set; }

		public bool IsHeld => false;

		public bool IsRunning { get; private set; }

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void UpdateRun()
		{
		}

		private void ApplyColors()
		{
		}

		public void ResolveReferences()
		{
		}

		public void ApplyStyle()
		{
		}

		public void ResetInput()
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		private void UpdateFromPointer(PointerEventData eventData)
		{
		}
	}
}
