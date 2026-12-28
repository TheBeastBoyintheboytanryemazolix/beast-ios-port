using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Movil
{
	public static class GBEscalaLightmap
	{
		private static readonly int Id;

		private static readonly Dictionary<string, float> Mapas;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Iniciar()
		{
		}

		private static void AlCargar(Scene escena, LoadSceneMode modo)
		{
		}

		private static void AlDescargar(Scene escena)
		{
		}

		public static void Aplicar()
		{
		}
	}
}
