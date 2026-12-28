using UnityEngine;

namespace GB.Online
{
	public static class GBWifiBajaLatencia
	{
		private const int ModoAltoRendimiento = 3;

		private const int ModoBajaLatencia = 4;

		private const int AndroidConBajaLatencia = 29;

		private static AndroidJavaObject _bloqueo;

		private static bool _activo;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReiniciarEstaticos()
		{
		}

		public static void Actualizar(bool querido)
		{
		}

		private static void Crear()
		{
		}
	}
}
