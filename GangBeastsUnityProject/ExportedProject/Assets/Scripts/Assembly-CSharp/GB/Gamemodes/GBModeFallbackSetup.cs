using System.Collections.Generic;
using GB.Networking.Utils.Spawn;
using UnityEngine;

namespace GB.Gamemodes
{
	public static class GBModeFallbackSetup
	{
		private const int HillPointCount = 3;

		private static readonly List<GameObject> _generated;

		public static bool AnchorHill { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
		}

		public static void Clear()
		{
		}

		public static void EnsureHillPoints()
		{
		}

		public static void EnsureFlagBases(List<int> gangIds)
		{
		}

		private static int FlagLayer()
		{
			return 0;
		}

		private static bool HasPoints(GBSpawnPoint.SpawnPointTypes type)
		{
			return false;
		}

		private static List<Vector3> PlayerSpawnPositions()
		{
			return null;
		}

		private static Vector3 Centre(List<Vector3> positions)
		{
			return default;
		}

		private static List<Vector3> SpreadPositions(List<Vector3> candidates, int count)
		{
			return null;
		}

		private static Vector3 Ground(Vector3 position)
		{
			return default;
		}

		private static bool IsSafe(Vector3 position, float radius)
		{
			return false;
		}

		private static void CreatePoint(string name, Vector3 position, GBSpawnPoint.SpawnPointTypes type, int team)
		{
		}

		private static int LayerCollidingWith(int layer)
		{
			return 0;
		}

		private static void CreateCapturePoint(int gangId, Vector3 position, int flagLayer)
		{
		}
	}
}
