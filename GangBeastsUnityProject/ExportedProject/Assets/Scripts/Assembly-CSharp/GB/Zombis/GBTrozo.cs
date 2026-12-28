using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GB.Zombis
{
	public class GBTrozo : MonoBehaviour
	{
		private class Pieza
		{
			public GameObject go;

			public MeshFilter filtro;

			public MeshRenderer render;

			public Mesh propia;

			public MaterialPropertyBlock bloqueTemporal;
		}

		private const int Maximo = 60;

		private static readonly List<GBTrozo> _todos;

		private static readonly Queue<GBTrozo> _libres;

		private static Transform _raiz;

		private readonly List<Pieza> _piezas;

		private int _usadas;

		private Rigidbody _rb;

		private BoxCollider _caja;

		private Bounds _limites;

		private bool _hayLimites;

		private float _fin;

		private float _encoger;

		public static int Creados { get; private set; }

		public static int Reutilizados { get; private set; }

		public static int Activos => 0;

		public static IReadOnlyList<GBTrozo> Todos => null;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		public static GBTrozo Obtener(string nombre, Vector3 posicion, Quaternion rotacion)
		{
			return null;
		}

		private Pieza SiguientePieza()
		{
			return null;
		}

		private void Abarcar(Bounds local)
		{
		}

		public void AnadirPiel(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<List<int>> submallas, Material[] materiales, MaterialPropertyBlock bloque, ShadowCastingMode sombras)
		{
		}

		public void AnadirFija(Mesh malla, MeshRenderer origen)
		{
		}

		public void Lanzar(float masa, Vector3 velocidad, Vector3 giro, float vida)
		{
		}

		private void Update()
		{
		}
	}
}
