using System.Collections.Generic;
using UnityEditor.PostProcessing;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GB.Movil
{
	public static class GBCalidadMovil
	{
		private static readonly HashSet<UniversalAdditionalCameraData> _sinPosprocesado;

		private static readonly string[] CamposUrp;

		private static readonly Dictionary<string, object> _estadoUrp;

		private static readonly Dictionary<ScriptableRendererFeature, bool> _estadoEfectos;

		public static bool Activo { get; private set; }

		public static int PresetDispositivo { get; private set; }

		public static bool GpuPowerVR => false;

		public static GBOpcionesGraficas Opciones { get; private set; }

		public static int BajadaTermica { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Iniciar()
		{
		}

		public static int Detectar()
		{
			return 0;
		}

		public static void Aplicar(GBOpcionesGraficas opciones, bool guardar)
		{
		}

		public static void Reaplicar()
		{
		}

		private static void AplicarInterno()
		{
		}

		public static void PonerBajadaTermica(int nivel)
		{
		}

		public static UnityEditor.PostProcessing.GraphicsSettings PerfilJuego()
		{
			return null;
		}

		public static List<int> FpsDisponibles()
		{
			return null;
		}

		private static void AntesDeCamara(ScriptableRenderContext contexto, Camera camara)
		{
		}

		private static void PonerEfectos(UniversalRenderPipelineAsset urp, bool niebla, bool ssao)
		{
		}

		private static void PonerEntero(UniversalRenderPipelineAsset urp, string nombre, int valor)
		{
		}

		private static void GuardarEstadoEditor()
		{
		}

		private static void RestaurarEstadoEditor()
		{
		}

		private static void PonerCampo(UniversalRenderPipelineAsset urp, string nombre, bool valor)
		{
		}

		private static void PonerResolucionSombras(UniversalRenderPipelineAsset urp, int resolucion)
		{
		}

		private static int NumeroTras(string texto, string prefijo)
		{
			return 0;
		}
	}
}
