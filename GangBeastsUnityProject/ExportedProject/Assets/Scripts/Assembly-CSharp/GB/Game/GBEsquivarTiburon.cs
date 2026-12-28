using System.Collections.Generic;
using Femur;
using UnityEngine;

namespace GB.Game
{
	public class GBEsquivarTiburon
	{
		public static bool Activo;

		public const float Probabilidad = 0.3f;

		private const float Alcance = 6f;

		private const float TiempoHuida = 0.9f;

		private static SharkActor[] _tiburones;

		private static float _proximaBusquedaTiburones;

		private readonly Actor _actor;

		private readonly ControlHandeler_Computer _control;

		private readonly HashSet<SharkActor> _decididos;

		private SharkActor _amenaza;

		private float _huirHasta;

		private float _proximaRevision;

		public static int Tiradas { get; private set; }

		public static int Esquivas { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReiniciarEstaticos()
		{
		}

		public GBEsquivarTiburon(Actor actor, ControlHandeler_Computer control)
		{
		}

		private static bool Lanzado(SharkActor s)
		{
			return false;
		}

		public void Actualizar()
		{
		}

		public void Ajustar()
		{
		}

		private void Revisar()
		{
		}

		private static Vector3 Plano(Vector3 v)
		{
			return default;
		}
	}
}
