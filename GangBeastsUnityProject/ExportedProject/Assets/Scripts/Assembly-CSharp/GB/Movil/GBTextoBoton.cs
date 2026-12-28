using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GB.Movil
{
	public class GBTextoBoton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		public TextMeshProUGUI Texto;

		private Color _normal;

		private bool _pulsado;

		public Color Normal
		{
			get
			{
				return default;
			}
			set
			{
			}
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

		private void Soltar()
		{
		}
	}
}
