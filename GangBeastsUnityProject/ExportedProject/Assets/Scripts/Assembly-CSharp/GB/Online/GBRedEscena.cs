using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace GB.Online
{
	public class GBRedEscena : MonoBehaviour
	{
		public const short MensajeEstado = 2650;

		public const short MensajeEvento = 2651;

		private const float Intervalo = 1f / 15f;

		private static readonly Dictionary<int, IGBSincronizable> _elementos;

		private static readonly Dictionary<int, Object> _duenos;

		private static GBRedEscena _instancia;

		private static NetworkClient _clienteRegistrado;

		private float _proximoEnvio;

		private readonly MemoryStream _buffer;

		private readonly MemoryStream _bufferElemento;

		public static bool EsClienteRemoto => false;

		public static bool HayClientesRemotos => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReiniciarEstaticos()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		public static int Clave(Component c, string sufijo = "")
		{
			return 0;
		}

		public static void Registrar(int clave, IGBSincronizable elemento, Object dueno)
		{
		}

		public static void Quitar(int clave, IGBSincronizable elemento)
		{
		}

		public static void EnviarEvento(int clave, int codigo, int a = 0, float b = 0f)
		{
		}

		private static void RegistrarManejadoresCliente()
		{
		}

		private void Update()
		{
		}

		private static void AlRecibirEstado(GBMensajeEscena mensaje, NetworkConnection conn)
		{
		}

		private static void AlRecibirEvento(GBMensajeEscena mensaje, NetworkConnection conn)
		{
		}

		public static void Escribir(BinaryWriter w, Vector3 v)
		{
		}

		public static Vector3 LeerVector(BinaryReader r)
		{
			return default;
		}

		public static void Escribir(BinaryWriter w, Quaternion q)
		{
		}

		public static Quaternion LeerRotacion(BinaryReader r)
		{
			return default;
		}
	}
}
