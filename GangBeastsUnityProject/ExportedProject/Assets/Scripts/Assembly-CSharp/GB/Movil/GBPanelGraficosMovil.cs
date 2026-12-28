using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GB.Movil
{
	public class GBPanelGraficosMovil : MonoBehaviour
	{
		public static readonly Color Amarillo;

		public static readonly Color Rosa;

		public static readonly Color Naranja;

		private static readonly Color Etiqueta;

		private static GBPanelGraficosMovil _abierto;

		private static readonly HashSet<int> _enganchados;

		private GBOpcionesGraficas _original;

		private GBOpcionesGraficas _o;

		private readonly List<Action> _refrescos;

		private readonly List<KeyValuePair<int, GBTextoBoton>> _botonesPreset;

		private GameObject _seleccionPrevia;

		private bool _overridePrevio;

		private bool _espanol;

		private CanvasGroup _grupo;

		private RectTransform _contenido;

		private float _aparicion;

		private bool _cerrando;

		private RectTransform _ventana;

		public static bool EstaAbierto => false;

		public static void Enganchar(Button boton)
		{
		}

		public static void Abrir()
		{
		}

		private string T(string espanol, string ingles)
		{
			return null;
		}

		private void Construir()
		{
		}

		private string NombreApi(GBApiGrafica.Api api)
		{
			return null;
		}

		private void PedirApi(GBApiGrafica.Api api)
		{
		}

		private void CerrarVentana()
		{
		}

		private void Cambio(bool personalizado)
		{
		}

		private void Refrescar()
		{
		}

		private void Guardar()
		{
		}

		private void Cancelar()
		{
		}

		private void Cerrar()
		{
		}

		internal static void Difuminar(bool activar)
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		private void Selector(string titulo, Vector2 pos, Func<string> valor, Action<int> cambiar, bool cuentaComoPreset = true)
		{
		}

		private void Interruptor(string titulo, Vector2 pos, Func<bool> valor, Action<bool> poner, bool cuentaComoPreset)
		{
		}

		private GBTextoBoton BotonTexto(RectTransform padre, string texto, float tam, Vector2 pos, Vector2 caja, Action alPulsar)
		{
			return null;
		}

		private static TextMeshProUGUI Texto(RectTransform padre, string texto, float tam, Vector2 pos, Vector2 caja, TextAlignmentOptions alineacion, Color color)
		{
			return null;
		}

		private static RectTransform Rect(string nombre, Transform padre)
		{
			return null;
		}

		private static void Estirar(RectTransform r)
		{
		}
	}
}
