using System.Collections.Generic;
using Femur;
using UnityEngine;

namespace GB.Game
{
	public static class GBLanzamientoGrupal
	{
		private class Eleccion
		{
			public GameObject Punto;

			public float Hasta;
		}

		private static readonly Dictionary<Actor, Eleccion> _elecciones;

		public static int Lanzamientos;

		private static readonly Dictionary<Actor, Vector2> _llevando;

		private static readonly Dictionary<Actor, float> _senales;

		private static readonly Dictionary<Actor, float> _bloqueos;

		private const float ImpulsoFuera = 8f;

		private const float ImpulsoArriba = 4f;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		public static bool LlevaDemasiado(Actor victima)
		{
			return false;
		}

		public static bool Senalado(Actor victima)
		{
			return false;
		}

		public static bool Bloqueado(Actor victima)
		{
			return false;
		}

		public static void Lanzar(Actor victima, Vector3 punto)
		{
		}

		public static GameObject Punto(Actor bot, Actor victima, GameObject[] puntos)
		{
			return null;
		}
	}
}
