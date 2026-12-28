using System.Collections.Generic;
using UnityEngine;

namespace GB.Online
{
	public class GBPanelRed : MonoBehaviour
	{
		public const bool UsarPanelAntiguo = false;

		private bool _abierto;

		private bool _verEstado;

		private string _ip;

		private string _puerto;

		private List<string> _ipsLocales;

		private float _proximasIps;

		private GUIStyle _caja;

		private GUIStyle _texto;

		private GUIStyle _titulo;

		private GUIStyle _boton;

		private GUIStyle _campo;

		private GUIStyle _toggle;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnGUI()
		{
		}

		private void DibujarPanel(float ancho, float alto)
		{
		}

		private void DibujarEstadoPartida()
		{
		}

		private void Estilos()
		{
		}
	}
}
