using System;

namespace GB.Movil
{
	[Serializable]
	public class GBOpcionesGraficas
	{
		public const int PresetAuto = -1;

		public const int PresetPatata = 0;

		public const int PresetBajo = 1;

		public const int PresetMedio = 2;

		public const int PresetAlto = 3;

		public const int PresetUltra = 4;

		public const int PresetPersonalizado = 5;

		private const string Clave = "GB_GRAFICOS_MOVIL_V1";

		public int preset;

		public float escala;

		public int fps;

		public int sombras;

		public bool sombrasDinamicas;

		public int calidadSombrasDinamicas;

		public int msaa;

		public bool hdr;

		public bool posprocesado;

		public bool niebla;

		public bool ssao;

		public int texturas;

		public int detalle;

		public int fisica;

		public bool termica;

		public bool mostrarFps;

		public float brillo;

		public static string NombrePreset(int p)
		{
			return null;
		}

		public void PonerPreset(int nuevo, int presetDispositivo)
		{
		}

		private void Poner(float escala, int fps, int sombras, int msaa, bool hdr, bool post, bool niebla, bool ssao, int texturas, int detalle, int fisica)
		{
		}

		public GBOpcionesGraficas Clonar()
		{
			return null;
		}

		public bool IgualQue(GBOpcionesGraficas o)
		{
			return false;
		}

		public static GBOpcionesGraficas Cargar()
		{
			return null;
		}

		public void Guardar()
		{
		}
	}
}
