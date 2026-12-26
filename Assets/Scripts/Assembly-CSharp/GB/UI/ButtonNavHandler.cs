using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GB.UI
{
	public class ButtonNavHandler : MonoBehaviour, IMoveHandler, IEventSystemHandler, ISelectHandler, IDeselectHandler, IPointerEnterHandler
	{
		[SerializeField]
		[Tooltip("Add a reference to a disabled GameObject here, that will be enabled when this button is selected")]
		private GameObject onSelectAdditionalGameObject;

		[SerializeField]
		[Tooltip("As above, but for component references")]
		private MonoBehaviour[] onSelectAdditionalComponents;

		[SerializeField]
		private float sizeIncreasePercentOnSelect;

		[SerializeField]
		private float sizeIncreaseWobbleOnSelect;

		[SerializeField]
		private float sizeIncreaseWobbleSpeed;

		[SerializeField]
		private bool allowNonButtonMoveActions;

		[SerializeField]
		private GameObject overrideWobbleGO;

		private Transform _wobbleTransformCached;

		private bool isSelected;

		private Vector3 cachedStartingScale;

		private Selectable selectable;

		private Navigation storedNavigation;

		private IMoveHandler[] nonButtonMoveHandlers;

		public Transform WobbleTransformCached => null;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		public Selectable GetNextSelectable(AxisEventData eventData)
		{
			return null;
		}

		private Selectable GetNextAvailableButton(MoveDirection direction)
		{
			return null;
		}

		private void TriggerMoveHandlers(AxisEventData eventData)
		{
		}

		public void OnMove(AxisEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnSelect(BaseEventData eventData)
		{
		}

		public void OnDeselect(BaseEventData eventData)
		{
		}
	}
}
