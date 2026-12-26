using GB.Networking.Utils.Spawn;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Game
{
	public static class AquariumWavesSetup
	{
		public const string SceneName = "Aquarium";

		private static readonly string[] DoorNames;

		private const float InwardDistance = 1.5f;

		private const int WavesTentacles = 2;

		private const float WavesTentacleAggression = 0.3f;

		private static bool _waitingForScene;

		public static void Apply()
		{
		}

		private static void OnActiveSceneChanged(Scene previous, Scene next)
		{
		}

		private static void Setup()
		{
		}

		private static GameObject FindRootObject(string name)
		{
			return null;
		}

		private static void CreateDoorSpawn(GameObject door, GBSpawnPoint[] playerPoints, int index)
		{
		}

		private static Vector3 FindInsidePoint(Vector3 doorway, Vector3 inward)
		{
			return default;
		}

		private static Vector3 LevelCenter(GBSpawnPoint[] playerPoints, float height)
		{
			return default;
		}

		private static Transform FindChild(Transform root, string name)
		{
			return null;
		}

		private static void SetupTentacles()
		{
		}
	}
}
