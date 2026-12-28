using UnityEngine;
using UnityEngine.EventSystems;

namespace GB.MobileControls
{
	public class TouchControlsEditorDragHandle : MonoBehaviour, IDragHandler, IEventSystemHandler
	{
		internal RectTransform Target;

		public void OnDrag(PointerEventData eventData)
		{
		}
	}
}
