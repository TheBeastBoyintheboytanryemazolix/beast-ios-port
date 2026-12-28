using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace GB.Movil
{
	public class GBBrilloMovil : MonoBehaviour
	{
		public const float BajadaSinHdr = -1f;

		public const float BrilloMin = -1f;

		public const float BrilloMax = 0.5f;

		private static GBBrilloMovil _instancia;

		private Volume _volumen;

		private ColorAdjustments _ajustes;

		private float _siguiente;

		private int _reintentos;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		public static void Aplicar()
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void AlCargar(Scene escena, LoadSceneMode modo)
		{
		}

		private void Update()
		{
		}

		private void Recalcular()
		{
		}

		private Volume VolumenBase(out float exposicion)
		{
			exposicion = default;
			return null;
		}
	}
}
