using System.Collections.Generic;
using Femur;
using GB.Networking.Objects;
using GB.Networking.Utils.Spawn;
using UnityEngine;

namespace GB.Game
{
	public static class GBFutbolBots
	{
		public enum Rol
		{
			Portero = 0,
			Atacante = 1,
			Apoyo = 2,
			Defensa = 3
		}

		public class Bot
		{
			public NetBeast Beast;

			public int Gang;

			public bool EquipoHumano;

			public Rol Rol;

			public Vector3 Casa;

			public Quaternion Giro;

			public GBBotFutbol Cerebro;

			public float TiempoMuerto;

			public Vector3 UltimaPosicion;

			public float VivoDesde;
		}

		public const int TOTAL_BOTS = 7;

		public const int JUGADORES_POR_EQUIPO = 4;

		private static readonly List<Actor> _humanos;

		private static readonly Dictionary<NetBeast, KeyValuePair<int, Color>> _originalesLan;

		private const int CONTROLLER_INICIAL = 300;

		private const float ESPERA_REAPARICION = 2f;

		private static readonly ushort[] TrajeEquipoHumano;

		private static readonly ushort[] TrajeEquipoRival;

		private static readonly ushort[] Pelos;

		private static readonly List<ushort> _pelosPartida;

		private static readonly List<Bot> _bots;

		private static GameMode_Football _modo;

		private static Football _balon;

		private static FootballGoal _porteriaHumano;

		private static FootballGoal _porteriaRival;

		private static readonly Dictionary<FootballGoal, int> _gangsOriginales;

		private static Actor _humano;

		private static NetBeast _humanoBeast;

		private static int _gangOriginalHumano;

		private static Color _colorOriginalHumano;

		private static int _gangHumano;

		private static int _gangRival;

		private static bool _terminado;

		private static GBFutbolBotsDirector _director;

		public static bool Activo => false;

		public static bool Terminado => false;

		public static GameMode_Football Modo => null;

		public static Football Balon => null;

		public static Actor Humano => null;

		public static IReadOnlyList<Bot> Bots => null;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
		}

		public static void PrepararRonda(GameMode_Football modo, FootballGoal[] porterias, Football balon, GBSpawnPoint puntoBalon)
		{
		}

		private static void BarajarPelos()
		{
		}

		private static void PrepararRondaLan(GameMode_Football modo, FootballGoal[] porterias, GBSpawnPoint puntoBalon, List<NetBeast> humanos)
		{
		}

		public static void PreasignarEquiposLan(GameMode modo, List<NetBeast> bestias)
		{
		}

		private static int EquipoElegido(NetBeast h, Color color0, Color color1)
		{
			return 0;
		}

		private static float DistanciaColor(Color a, Color b)
		{
			return 0f;
		}

		private static void AsignarEquipoLan(NetBeast h, int gang)
		{
		}

		private static void CrearEquipoLan(ref int indice, int gang, bool equipoHumano, int cantidad, ushort[] traje, Vector3 centro)
		{
		}

		public static void FinRonda()
		{
		}

		public static void Limpiar()
		{
		}

		public static FootballGoal PorteriaPropia(int gang)
		{
			return null;
		}

		public static FootballGoal PorteriaContraria(int gang)
		{
			return null;
		}

		public static Vector3 Centro(FootballGoal porteria)
		{
			return default;
		}

		public static Vector3 Plano(Vector3 v)
		{
			return default;
		}

		public static bool EsPerseguidor(Bot bot, Vector3 balon)
		{
			return false;
		}

		public static Vector3 PosicionDe(Actor actor)
		{
			return default;
		}

		public static bool Vivo(Actor actor)
		{
			return false;
		}

		internal static void Actualizar(float dt)
		{
		}

		private static void CrearBot(int indice, int gang, bool equipoHumano, Rol rol, Color primario, Color traje, ushort[] piezas, Vector3 centro)
		{
		}

		private static void CalcularCasa(Bot bot, Vector3 centro)
		{
		}

		private static void Aparecer(Bot bot, bool nuevo, bool bloquear)
		{
		}

		private static int ElegirGangRival(int gangHumano)
		{
			return 0;
		}
	}
}
