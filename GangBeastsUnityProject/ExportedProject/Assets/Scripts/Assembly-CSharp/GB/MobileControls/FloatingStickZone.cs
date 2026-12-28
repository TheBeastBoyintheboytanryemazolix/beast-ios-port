using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GB.MobileControls
{
	[RequireComponent(typeof(RectTransform))]
	[DisallowMultipleComponent]
	public class FloatingStickZone : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
	{
		public VirtualStick stick;

		[Tooltip("Color de la zona (relleno, borde y texto).")]
		public Color zoneColor;

		[Range(0f, 1f)]
		public float fillAlpha;

		[Range(0f, 1f)]
		public float pressedFillAlpha;

		[Range(0f, 1f)]
		public float borderAlpha;

		[Range(1f, 20f)]
		public float borderWidth;

		[Range(0f, 1f)]
		[Tooltip("Opacidad del conjunto en reposo.")]
		public float idleAlpha;

		[Range(0.3f, 2.5f)]
		public float sizeScale;

		public Image background;

		public Image ring;

		public TMP_Text label;

		private CanvasGroup _group;

		private int _pointerId;

		private Vector2 _home;

		[Tooltip("La zona solo se ve con el editor de controles abierto; en partida es invisible (pero sigue funcionando).")]
		public bool soloVisibleEnEditor;

		public bool IsHeld => false;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void ResolveReferences()
		{
		}

		public void ApplyStyle()
		{
		}

		private void Update()
		{
		}

		private void RefreshVisual()
		{
		}

		public void ReleaseAll()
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

		private static Color WithAlpha(Color color, float alpha)
		{
			return default;
		}
	}
}
