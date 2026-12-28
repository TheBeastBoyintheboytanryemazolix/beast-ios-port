using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Game
{
	public static class GBPuntosLanzamiento
	{
		private struct Arista
		{
			public int a;

			public int b;

			public int opuesto;

			public int veces;
		}

		private const string Etiqueta = "Throw Point";

		private const string NombreRaiz = "AIThrowPoints (GB)";

		private const float Separacion = 2.5f;

		private const float PasoBorde = 1f;

		private const float Fuera = 1.2f;

		private const float CaidaMinima = 6f;

		private const float AlcanceRayo = 60f;

		public static void Asegurar()
		{
		}

		private static bool DaAlVacio(Vector3 p, Vector3 fuera)
		{
			return false;
		}

		private static bool Dinamico(Collider c)
		{
			return false;
		}

		private static Scene EscenaDelMapa()
		{
			return default;
		}

		private static void Sumar(Dictionary<long, Arista> aristas, int a, int b, int opuesto)
		{
		}
	}
}
