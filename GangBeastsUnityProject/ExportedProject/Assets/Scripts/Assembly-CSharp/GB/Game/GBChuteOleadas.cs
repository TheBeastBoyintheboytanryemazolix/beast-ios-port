using System.Collections.Generic;
using GB.Networking.Utils.Spawn;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AI;

namespace GB.Game
{
	public class GBChuteOleadas : MonoBehaviour
	{
		private class Trampilla
		{
			public HingeJoint bisagra;

			public NavMeshObstacle hueco;

			public float foso;

			public float abiertaHasta;
		}

		private const float AlturaViga = 1.5f;

		private const float AlturaTrampilla = 1.3f;

		private const float AlturaPasarela = 2.5f;

		private static readonly float[] Fosos;

		private const float MitadFoso = 1.9f;

		private const float FosoZMin = 0.1f;

		private const float FosoZMax = 7.4f;

		private static readonly float[] EnlacesX;

		private NavMeshDataInstance _malla;

		private readonly List<NavMeshLinkInstance> _enlaces;

		private readonly List<Trampilla> _trampillas;

		private float _siguienteRevision;

		public const int AreaTrampilla = 3;

		public const float CosteTrampilla = 6f;

		private const float AlturaPunto = 0.7f;

		private const float EntradaPunto = 1f;

		private const float EsperaCarne = 1.5f;

		private const float FuerzaMuelle = 40000f;

		private const float TiempoAbierta = 3f;

		private GBSpawnPoint[] _puertas;

		private int _siguientePuerta;

		private static readonly ProfilerMarker MarcaUpdate;

		public static GBChuteOleadas Instancia { get; private set; }

		public static void Preparar()
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private static void Caja(List<NavMeshBuildSource> fuentes, float x0, float x1, float z0, float z1, float y, int area = 0)
		{
		}

		private void ConstruirMalla()
		{
		}

		private void CrearEnlaces()
		{
		}

		private void CrearPuntosLanzamiento()
		{
		}

		private static void ReducirCarne()
		{
		}

		private static void Punto(Transform padre, Vector3 pos)
		{
		}

		private void BuscarTrampillas()
		{
		}

		private void AbrirFoso(float foso)
		{
		}

		private bool AparecerTrasPuerta(int indice, int total, int tipo, out Vector3 posicion, out Quaternion rotacion, out Transform ancla)
		{
			posicion = default;
			rotacion = default;
			ancla = null;
			return false;
		}

		private void Update()
		{
		}

		public static void AvisarLanzamiento(Vector3 punto)
		{
		}

		public static Vector3 DestinoLanzamiento(Vector3 desde)
		{
			return default;
		}
	}
}
