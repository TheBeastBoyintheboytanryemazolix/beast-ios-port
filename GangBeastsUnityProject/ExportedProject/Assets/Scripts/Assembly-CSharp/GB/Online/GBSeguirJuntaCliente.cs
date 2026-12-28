using System.Collections.Generic;
using CoreNet.StateSync.Syncs;
using UnityEngine;

namespace GB.Online
{
	public class GBSeguirJuntaCliente : MonoBehaviour
	{
		private class Seguidor
		{
			public RigidbodySync sync;

			public Rigidbody cuerpo;

			public Transform transform;

			public Rigidbody objetivo;

			public Vector3 posicion;

			public Quaternion rotacion;

			public int orden;
		}

		private static readonly List<Seguidor> _seguidores;

		private static readonly Dictionary<Rigidbody, Seguidor> _porCuerpo;

		private static GBSeguirJuntaCliente _instancia;

		private static bool _ordenado;

		public static int Siguiendo { get; private set; }

		public static int Registrados => 0;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		public static void Registrar(RigidbodySync sync)
		{
		}

		private static void Ordenar()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
