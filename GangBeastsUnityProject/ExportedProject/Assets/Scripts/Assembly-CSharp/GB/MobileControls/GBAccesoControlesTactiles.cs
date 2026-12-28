using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GB.MobileControls
{
	public class GBAccesoControlesTactiles : MonoBehaviour
	{
		private const string NombreBoton = "Touch Controls";

		private const string NombreMandos = "GB Controllers";

		private const float SeparacionMinima = 115f;

		private float _proxima;

		private static readonly HashSet<int> _hechos;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		private void Update()
		{
		}

		public static void Revisar()
		{
		}

		private static Button Clonar(Button plantilla, string nombre, string etiqueta, UnityAction accion)
		{
			return null;
		}
	}
}
