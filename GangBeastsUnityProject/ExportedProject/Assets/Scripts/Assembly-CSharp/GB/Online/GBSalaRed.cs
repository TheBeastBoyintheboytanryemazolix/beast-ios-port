using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Costumes;
using Femur;
using GB.Platform.Lobby;
using GB.UI.Beasts;
using UnityEngine;

namespace GB.Online
{
	public class GBSalaRed : MonoBehaviour
	{
		public enum Rol
		{
			Ninguno = 0,
			Anfitrion = 1,
			Cliente = 2
		}

		public class Bestia
		{
			public byte estado;

			public int color;

			public int equipo;

			public byte[] traje;
		}

		public class Miembro
		{
			public int grupo;

			public string nombre;

			public List<Bestia> bestias;

			public bool Listo => false;
		}

		private class Conexion
		{
			public int grupo;

			public TcpClient tcp;

			public NetworkStream flujo;

			public readonly object bloqueo;

			public bool cerrada;
		}

		private const byte MsgHola = 1;

		private const byte MsgBestias = 2;

		private const byte MsgSala = 3;

		private const byte MsgEmpezar = 4;

		private const byte MsgExpulsar = 5;

		private const byte MsgOpciones = 6;

		private const byte MsgDesconectado = 250;

		private const int MaxBestias = 8;

		private const string ClaveNombre = "GB_RED_NOMBRE";

		private static GBSalaRed _instancia;

		private Rol _rol;

		private TcpListener _escucha;

		private Thread _hiloEscucha;

		private Conexion _servidor;

		private readonly Dictionary<int, Conexion> _clientes;

		private readonly ConcurrentQueue<(int grupo, byte tipo, byte[] datos)> _entrada;

		private int _siguienteGrupo;

		private int _miGrupo;

		private readonly Miembro _yo;

		private readonly Dictionary<int, Miembro> _miembros;

		private string _ipAnfitrion;

		private int _puerto;

		private float _proximoEnvio;

		private float _proximaLectura;

		private string _firmaLocal;

		private readonly Dictionary<int, byte[]> _cacheTrajes;

		private readonly Dictionary<int, string> _trajesAplicados;

		private readonly Dictionary<int, Actor.Voice> _vocesFijas;

		private readonly HashSet<int> _visibles;

		private int _modoHost;

		private string _mapaHost;

		private int _victoriasHost;

		private float _proximasOpciones;

		private static int _vueltaRol;

		private static string _vueltaIp;

		private static int _vueltaPuerto;

		private float _reintentarHasta;

		private float _proximoReintento;

		private const float TiempoVuelta = 45f;

		private static bool _partidaCompletada;

		private bool _enPausa;

		public static GBSalaRed Instancia => null;

		public static bool Activa => false;

		public static bool EsAnfitrion => false;

		public static bool EsCliente => false;

		public Rol RolActual => Rol.Ninguno;

		public string Estado { get; private set; }

		public string OpcionModo { get; private set; }

		public string OpcionMapa { get; private set; }

		public string OpcionVictorias { get; private set; }

		public bool EstadoEsError { get; private set; }

		public string IpAnfitrion => null;

		public int Puerto => 0;

		public int MiGrupo => 0;

		public static string Nombre
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<Miembro> Miembros()
		{
			return null;
		}

		public bool EsYo(Miembro m)
		{
			return false;
		}

		public int TotalBestias()
		{
			return 0;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReiniciarEstaticos()
		{
		}

		public bool Hospedar(int puerto)
		{
			return false;
		}

		private void BucleEscucha()
		{
		}

		public void EnviarEmpezar(int puertoJuego, int total)
		{
		}

		private void CerrarTrasEmpezar()
		{
		}

		public static bool PuedeEmpezar(out string motivo)
		{
			motivo = null;
			return false;
		}

		public void Conectar(string ip, int puerto)
		{
		}

		private void Conectar(string ip, int puerto, bool cancelarVuelta)
		{
		}

		public static void VolverTrasPartida()
		{
		}

		public static void AlTerminarPartidaRed(string motivo)
		{
		}

		private void AbrirSalaTrasDesconexion()
		{
		}

		private void EjecutarVuelta()
		{
		}

		private void ReintentarVuelta()
		{
		}

		public void Salir(bool limpiarEstado = true)
		{
		}

		private void Salir(bool limpiarEstado, bool cancelarVuelta)
		{
		}

		private void OnDestroy()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnApplicationPause(bool pausa)
		{
		}

		private void Update()
		{
		}

		private void Procesar(int grupo, byte tipo, byte[] datos)
		{
		}

		private byte[] EscribirHola()
		{
			return null;
		}

		private void LeerHola(int grupo, byte[] datos)
		{
		}

		private static byte[] EscribirBestias(List<Bestia> bestias)
		{
			return null;
		}

		private static void EscribirBestias(BinaryWriter w, List<Bestia> bestias)
		{
		}

		private static List<Bestia> LeerBestias(BinaryReader r)
		{
			return null;
		}

		private void DifundirSala()
		{
		}

		private void LeerSala(byte[] datos)
		{
		}

		private bool LeerOpciones()
		{
			return false;
		}

		private bool LeerBestiasLocales(bool forzar)
		{
			return false;
		}

		private static int HuellaBytes(byte[] datos)
		{
			return 0;
		}

		private byte[] TrajeSerializado(int indice)
		{
			return null;
		}

		private static string ClaveTraje(byte[] datos)
		{
			return null;
		}

		private static CostumeSaveEntry TrajeDesdeBytes(byte[] datos)
		{
			return null;
		}

		private void AplicarMiembrosRemotos()
		{
		}

		private void QuitarBestiasRemotas()
		{
		}

		private void QuitarGrupo(OnlineBeastSetupTracker online, BeastMenuManager menu, int grupo)
		{
		}

		private static bool MismosBytes(byte[] a, byte[] b)
		{
			return false;
		}

		private void Enviar(Conexion c, byte tipo, byte[] datos)
		{
		}

		private void BucleLectura(Conexion c)
		{
		}

		private static bool LeerExacto(NetworkStream flujo, byte[] buffer, int largo)
		{
			return false;
		}

		private static void Cerrar(Conexion c)
		{
		}

		private void PonerEstado(string texto, bool error = false)
		{
		}
	}
}
