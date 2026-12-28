using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GB.MobileControls
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(TouchActionButton))]
	public class TouchZoneMarker : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
	{
		[Tooltip("Diametro del circulo, en unidades del Canvas.")]
		public float markerSize;

		[Range(0f, 1f)]
		public float markerAlpha;

		public Image marker;

		private TouchActionButton _button;

		private int _pointerId;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void EnsureMarker()
		{
		}

		private void Update()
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

		private void Place(PointerEventData eventData)
		{
		}

		private void Hide()
		{
		}
	}
}
