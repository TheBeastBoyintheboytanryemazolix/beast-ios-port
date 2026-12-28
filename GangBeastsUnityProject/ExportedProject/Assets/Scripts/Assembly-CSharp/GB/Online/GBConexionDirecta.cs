using System.Collections.Generic;
using GB.Game;
using GB.Gamemodes;
using GB.Networking.Objects;
using UnityEngine;
using UnityEngine.Networking;

namespace GB.Online
{
	public static class GBConexionDirecta
	{
		private const string ClaveHospedar = "GB_RED_HOSPEDAR";

		private const string ClaveIp = "GB_RED_IP";

		private const string ClavePuerto = "GB_RED_PUERTO";

		public const int PuertoPorDefecto = 5999;

		private static bool _cargado;

		private static bool _hospedar;

		private static string _ip;

		private static int _puerto;

		private static bool _eventosServidor;

		private static readonly Dictionary<long, int> _coloresSala;

		private static readonly Dictionary<long, Color> _coloresRgbSala;

		private static GameModeEnum? _modoBandas;

		private static int _bestiasBandas;

		private static int _totalEsperado;

		private static bool _avisarAlArrancar;

		private const int JugadoresSalaGrande = 4;

		private const int PaquetesSalaGrande = 256;

		private static List<string> _ipsCache;

		private static float _ipsCacheHasta;

		public static bool AnfitrionEnRed { get; private set; }

		public static bool ClienteEnRed { get; private set; }

		public static string UltimoEstado { get; internal set; }

		public static bool HospedarEnRed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static string Ip
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static int Puerto
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int MiembrosEsperados { get; private set; }

		public static bool DiagnosticoActivo => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReiniciarEstaticos()
		{
		}

		public static void PrepararAnfitrion()
		{
		}

		public static int ColorDeSala(NetBeast bestia)
		{
			return 0;
		}

		private static long ClaveBestia(NetBeast bestia)
		{
			return 0L;
		}

		public static Color ColorRgbDeSala(NetBeast bestia)
		{
			return default;
		}

		public static void RepartirBandas(GameMode modo)
		{
		}

		private static void PreasignarFutbol(GameMode modo, List<NetBeast> bestias)
		{
		}

		private static void EngancharEventosServidor()
		{
		}

		public static void AjustarEnviosSalaGrande(NetworkConnection conexion)
		{
		}

		private static void AlCrearGameManager()
		{
		}

		private static void AlPrecargarServidor()
		{
		}

		private static void AlArrancarServidor()
		{
		}

		private static void AlPararServidor()
		{
		}

		public static void ReiniciarTrasVolverAlMenu()
		{
		}

		private static void AlPararCliente()
		{
		}

		public static bool Unirse(string ip, int puerto)
		{
			return false;
		}

		public static int JugadoresLocales()
		{
			return 0;
		}

		public static void Diagnostico(string texto)
		{
		}

		public static bool EnMenu()
		{
			return false;
		}

		public static List<string> IpsLocalesCache()
		{
			return null;
		}

		public static List<string> IpsLocales()
		{
			return null;
		}

		private static void Cargar()
		{
		}

		private static void Guardar()
		{
		}
	}
}
