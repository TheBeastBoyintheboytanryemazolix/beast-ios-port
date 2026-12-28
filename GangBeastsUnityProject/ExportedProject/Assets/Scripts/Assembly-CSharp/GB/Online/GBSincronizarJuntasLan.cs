using System.Collections.Generic;
using CoreNet.StateSync.Routers;
using CoreNet.StateSync.Syncs;
using UnityEngine;

namespace GB.Online
{
	public static class GBSincronizarJuntasLan
	{
		private class Forzado
		{
			public TransformSyncRouter router;

			public int hechas;

			public float proxima;
		}

		public static bool Activo;

		private const int PorFotograma = 6;

		private const float EsperaAsentar = 0.6f;

		private static bool _enRed;

		private const int Repeticiones = 4;

		private static readonly float[] EsperaRepeticion;

		private static float _proximaBusqueda;

		private static readonly HashSet<int> _descartados;

		private static readonly Queue<BaseSyncRouter> _porForzar;

		private static readonly HashSet<int> _enCola;

		private static readonly List<Forzado> _repitiendo;

		private static int _indiceRepeticion;

		public static int Asentados { get; private set; }

		public static int Forzados { get; private set; }

		public static int Reenvios { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		public static void Revisar(List<BaseSyncRouter> routers)
		{
		}

		private static void Buscar(List<BaseSyncRouter> routers)
		{
		}

		private static bool TieneDisparadorDeJunta(BaseSync sync)
		{
			return false;
		}
	}
}
