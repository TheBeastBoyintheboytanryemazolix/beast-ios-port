using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Stages.Elevators
{
	public class GBVolumeLightChispas : MonoBehaviour
	{
		private const string NombreShader = "Unlit/VolumeLight";

		private ParticleSystem _chispas;

		private Renderer _renderer;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Registrar()
		{
		}

		private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
		{
		}

		private static void Preparar(Scene escena)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
