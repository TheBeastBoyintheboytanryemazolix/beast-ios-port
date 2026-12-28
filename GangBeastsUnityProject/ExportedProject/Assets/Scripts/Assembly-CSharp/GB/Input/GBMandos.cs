using UnityEngine;

namespace GB.Input
{
	public static class GBMandos
	{
		private const int VendorSony = 1356;

		private const int ProductoDualShock3 = 616;

		private const int InicioEjes = 28;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Iniciar()
		{
		}

		private static string Gatillo(string nombre, int eje)
		{
			return null;
		}
	}
}
