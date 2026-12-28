using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GB.Camara
{
	public class GBBotonRepetir : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		public Action Accion;

		private bool _pulsado;

		private float _siguiente;

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}
	}
}
