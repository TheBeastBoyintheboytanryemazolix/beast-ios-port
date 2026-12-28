using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

namespace GB.Online
{
	public class GBDescubrimientoLan : MonoBehaviour
	{
		public class Sala
		{
			public string ip;

			public int puerto;

			public string nombre;

			public int jugadores;

			public int bestias;

			public string plataforma;

			public bool versionDistinta;

			public float vista;
		}

		public const int PuertoDescubrimiento = 5998;

		private const string Firma = "GBSALA1";

		private const float Intervalo = 1f;

		private const float Caducidad = 4f;

		private static GBDescubrimientoLan _instancia;

		private readonly ConcurrentDictionary<string, Sala> _salas;

		private UdpClient _escucha;

		private Thread _hilo;

		private bool _escuchando;

		private UdpClient _envio;

		private float _proximoAnuncio;

		private List<IPAddress> _destinos;

		private float _destinosHasta;

		private AndroidJavaObject _bloqueoMulticast;

		private float _ahora;

		private float _ahoraHilo;

		public static GBDescubrimientoLan Instancia => null;

		public static bool Escuchando => false;

		public string ErrorEscucha { get; private set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReiniciarEstaticos()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		public void EmpezarEscucha()
		{
		}

		public void PararEscucha()
		{
		}

		private void CerrarEscucha()
		{
		}

		public List<Sala> Salas()
		{
			return null;
		}

		private void BucleEscucha()
		{
		}

		private static Sala Leer(byte[] datos, string ip)
		{
			return null;
		}

		private static double VersionRed()
		{
			return 0.0;
		}

		private void Update()
		{
		}

		private void Anunciar()
		{
		}

		private List<IPAddress> Destinos()
		{
			return null;
		}

		private void BloqueoMulticast(bool activar)
		{
		}

		private void OnApplicationPause(bool pausa)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
