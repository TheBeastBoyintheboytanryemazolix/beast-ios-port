using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.Camara
{
	[Serializable]
	public class GBAjustesCamaraLibre
	{
		public const float DistanciaPorDefecto = 6f;

		public const float EncuadrePorDefecto = 1.05f;

		public int version;

		public float distanciaMinima;

		public float encuadre;

		public float elevacion;

		public float giro;

		public Vector3 rotacion;

		public float zoom;

		public float fovMaximo;

		public float transicion;

		public List<GBAjustesInterior> interiores;

		private static GBAjustesCamaraLibre _actual;

		public static string Ruta => null;

		public static GBAjustesCamaraLibre Actual => null;

		public static float EscalaFov(float zoom)
		{
			return 0f;
		}

		private static GBAjustesCamaraLibre Cargar()
		{
			return null;
		}

		public static void Guardar()
		{
		}

		public static void Recargar()
		{
		}

		public GBAjustesInterior Interior(string nombre)
		{
			return null;
		}

		public void RestablecerNormal()
		{
		}

		public static void RestablecerInterior(GBAjustesInterior a, int seccion)
		{
		}
	}
}
