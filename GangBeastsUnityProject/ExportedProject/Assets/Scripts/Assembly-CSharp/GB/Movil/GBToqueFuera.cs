using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GB.Movil
{
	public class GBToqueFuera : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerClickHandler
	{
		public Action alTocar;

		public Action alPulsar;

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}
	}
}
