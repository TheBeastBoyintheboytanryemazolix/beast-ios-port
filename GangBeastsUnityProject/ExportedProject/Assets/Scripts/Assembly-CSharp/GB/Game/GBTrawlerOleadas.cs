using System.Collections.Generic;
using GB.Game.Data;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace GB.Game
{
	public class GBTrawlerOleadas : MonoBehaviour
	{
		private struct EnlaceLocal
		{
			public Vector3 A;

			public Vector3 B;

			public EnlaceLocal(Vector3 a, Vector3 b)
			{
				A = default;
				B = default;
			}
		}

		public const string Escena = "Trawler";

		public const float ProbabilidadEmbestida = 0.3f;

		private static readonly string[] Trajes;

		private Rigidbody _casco;

		private NavMeshData _datos;

		private NavMeshDataInstance _malla;

		private Vector3 _posMalla;

		private Quaternion _rotMalla;

		private float _proximaRevision;

		private readonly List<HingeJoint> _puertas;

		private readonly List<Collider> _volumenesApagados;

		private Trawler_Mechanics _mecanica;

		private int _siguientePuerta;

		private static readonly EnlaceLocal[] EnlacesLocales;

		private readonly List<NavMeshLinkInstance> _enlaces;

		private const float FueraBorda = 4.9f;

		private const float AlturaPunto = 0.9f;

		private static readonly Vector3[] PuntosCamarote;

		private static readonly Vector3[] PuntosCabinaArriba;

		private int _siguienteArriba;

		private static readonly int[][] Oleadas;

		public static GBTrawlerOleadas Instancia { get; private set; }

		public Vector3 CentroBarco => default;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void RegistrarCliente()
		{
		}

		private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
		{
		}

		public static void Preparar()
		{
		}

		private void Montar()
		{
		}

		private void OnDestroy()
		{
		}

		private static void Caja(List<NavMeshBuildSource> fuentes, float x0, float x1, float z0, float z1, float y)
		{
		}

		private static void Rampa(List<NavMeshBuildSource> fuentes, float x0, float x1, float z0, float y0, float z1, float y1)
		{
		}

		private void ConstruirMalla()
		{
		}

		private void ColocarMalla()
		{
		}

		private void RecrearEnlaces()
		{
		}

		private void CrearPuntosLanzamiento()
		{
		}

		private static void Punto(Transform padre, Vector3 local)
		{
		}

		private void BuscarPuertas()
		{
		}

		private bool AparecerEnCamarote(int indice, int total, int tipo, out Vector3 posicion, out Quaternion rotacion, out Transform ancla)
		{
			posicion = default;
			rotacion = default;
			ancla = null;
			return false;
		}

		private static int[] TiposDeRonda(int ronda)
		{
			return null;
		}

		private static Wave TrajesDeMarinero(int ronda, Wave oleada)
		{
			return null;
		}

		private void Update()
		{
		}
	}
}
