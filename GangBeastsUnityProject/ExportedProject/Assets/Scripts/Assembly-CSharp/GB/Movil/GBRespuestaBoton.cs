using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GB.Movil
{
	public class GBRespuestaBoton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		private Image _fondo;

		private Color _normal;

		private Color _pulsado;

		public void Configurar(Image fondo, Color normal, Color pulsado)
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

		private void Soltar()
		{
		}
	}
}
