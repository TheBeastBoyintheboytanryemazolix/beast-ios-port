using UnityEngine;

namespace GB.Movil
{
	public static class GBFiltroLogs
	{
		public const string Clave = "GB_LOGS_COMPLETOS";

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Aplicar()
		{
		}

		private static void Restaurar()
		{
		}
	}
}
