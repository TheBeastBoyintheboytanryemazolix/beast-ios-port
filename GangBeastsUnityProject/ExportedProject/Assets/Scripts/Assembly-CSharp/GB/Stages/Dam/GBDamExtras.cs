using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Stages.Dam
{
	public static class GBDamExtras
	{
		public const string NombreEscena = "Dam";

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Iniciar()
		{
		}

		private static void AlCargar(Scene escena, LoadSceneMode modo)
		{
		}

		public static bool AlturaCoronacion(Scene escena, out float altura, out Vector3 centro)
		{
			altura = default;
			centro = default;
			return false;
		}
	}
}
