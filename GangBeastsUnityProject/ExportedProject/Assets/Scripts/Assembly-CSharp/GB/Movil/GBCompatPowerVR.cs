using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace GB.Movil
{
	[DefaultExecutionOrder(10000)]
	public class GBCompatPowerVR : MonoBehaviour
	{
		public enum ModoUi
		{
			Apagado = 0,
			Textura = 1,
			PilaRenderer0 = 2,
			BaseDirecto = 3,
			BaseDirectoRenderer0 = 4,
			TexturaDespues = 5,
			Cadena = 6
		}

		private class Eslabon
		{
			public Camera camara;

			public RawImage fondo;

			public RenderTexture salida;
		}

		private class Capa
		{
			public Camera camara;

			public RawImage imagen;

			public RenderTexture textura;
		}

		private readonly List<Eslabon> _cadena;

		private readonly List<Eslabon> _activos;

		private RenderTexture _rtPrincipal;

		private Camera _principal;

		private Material _materialFondo;

		private const float ProfundidadUiPrimero = -100f;

		private const int OrdenCanvas = -1000;

		private static GBCompatPowerVR _instancia;

		private readonly List<Capa> _capas;

		private readonly HashSet<Camera> _convertidas;

		private float _siguienteProfundidad;

		private float _escalaGuardada;

		private bool _renderersListos;

		private Canvas _canvas;

		private Material _materialComposicion;

		private ModoUi _modo;

		private bool EsTextura => false;

		public static ModoUi Modo => ModoUi.Apagado;

		public static bool Activo => false;

		public static int Convertidas => 0;

		public static string ModoEnUso => null;

		public static string NombreModo(ModoUi modo)
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void CrearEslabon(Camera ui)
		{
		}

		private static void Asegurar(ref RenderTexture textura, string nombre)
		{
		}

		private static void PonerDestino(Camera camara, RenderTexture destino)
		{
		}

		private void ActualizarCadena()
		{
		}

		private void Convertir(Camera ui)
		{
		}

		private void CrearCapa(Camera ui)
		{
		}

		private void ActualizarCapas()
		{
		}

		private void PrepararRenderers()
		{
		}

		private void AntesDeCamara(ScriptableRenderContext contexto, Camera camara)
		{
		}

		private void DespuesDeCamara(ScriptableRenderContext contexto, Camera camara)
		{
		}
	}
}
