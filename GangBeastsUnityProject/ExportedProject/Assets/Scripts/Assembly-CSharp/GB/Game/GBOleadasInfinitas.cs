using GB.Game.Data;
using UnityEngine;

namespace GB.Game
{
	public static class GBOleadasInfinitas
	{
		public static bool Activo;

		public const int Maximo = 8;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		public static Wave Generar(WavesData datos, int ronda)
		{
			return null;
		}
	}
}
