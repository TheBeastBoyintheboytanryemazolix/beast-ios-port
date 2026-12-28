using UnityEngine;
using UnityEngine.EventSystems;

namespace GB.MobileControls
{
	public class TouchControlsEditorSurface : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
	{
		internal TouchControlsLayoutEditor Editor;

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}
	}
}
