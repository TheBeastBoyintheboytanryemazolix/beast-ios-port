using System.Collections.Generic;
using GB.Networking.Utils.Spawn;
using UnityEngine;

namespace GB.Stages.Dam
{
	public class GBDamSpawnsSeguros : MonoBehaviour
	{
		[Tooltip("Distancia maxima (m) entre el punto y el suelo que tiene debajo para darlo por bueno.")]
		public float sueloMaximo;

		private void Start()
		{
		}

		private bool TieneSuelo(Vector3 p, out RaycastHit golpe)
		{
			golpe = default;
			return false;
		}

		private static GBSpawnPoint Cercano(List<GBSpawnPoint> lista, Vector3 p)
		{
			return null;
		}

		private bool Recolocar(GBSpawnPoint malo, GBSpawnPoint valido, int desfase)
		{
			return false;
		}
	}
}
