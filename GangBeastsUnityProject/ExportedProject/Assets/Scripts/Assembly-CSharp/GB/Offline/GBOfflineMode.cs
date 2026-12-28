using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GB.Offline
{
	public static class GBOfflineMode
	{
		public const bool Enabled = true;

		private static readonly string[] OnlineButtonNames;

		public static Button BotonOnline { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Init()
		{
		}

		private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		private static bool EnPantallaDemo(Transform t)
		{
			return false;
		}

		public static void Reparar()
		{
		}

		private static void PatchScene(Scene scene)
		{
		}
	}
}
