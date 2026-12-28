using System.Collections.Generic;
using Femur;
using UnityEngine;

namespace GB.Zombis
{
	public static class GBDesmembrar
	{
		public const int Segmentos = 10;

		public static readonly string[] Nombres;

		public static float VidaTrozos;

		public static bool Registro;

		private static Mesh _horneado;

		private static readonly List<Vector3> _v;

		private static readonly List<Vector3> _n;

		private static readonly List<Vector2> _uv;

		private static readonly List<int> _tri;

		private static int[] _remapeo;

		private static readonly List<Vector3> _vNuevo;

		private static readonly List<Vector3> _nNuevo;

		private static readonly List<Vector2> _uvNuevo;

		private static readonly MaterialPropertyBlock _bloque;

		public static int UltimosTrozos { get; private set; }

		public static float UltimoCosteMs { get; private set; }

		public static int UltimosTriangulos { get; private set; }

		public static int Desmembrar(Actor actor, float fuerza = 4f)
		{
			return 0;
		}

		private static GBTrozo Trozo(GBTrozo[] trozos, int s, Transform ancla)
		{
			return null;
		}

		private static int SegmentoDe(Transform t, Dictionary<Transform, int> segDe)
		{
			return 0;
		}

		private static int Cercano(Vector3 p, Transform[] ancla)
		{
			return 0;
		}

		private static int TrocearPiel(SkinnedMeshRenderer piel, Dictionary<Transform, int> segDe, Transform[] ancla, GBTrozo[] trozos)
		{
			return 0;
		}

		private static void OcultarBestia(Actor actor)
		{
		}
	}
}
