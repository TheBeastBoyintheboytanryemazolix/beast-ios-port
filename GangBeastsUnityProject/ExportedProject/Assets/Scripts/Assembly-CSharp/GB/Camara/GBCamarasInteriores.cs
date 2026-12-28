using System.Collections.Generic;
using Cinemachine;
using Femur;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Camara
{
	public class GBCamarasInteriores : MonoBehaviour
	{
		public class Interior
		{
			public string nombre;

			public Transform marcador;

			public GBAjustesInterior ajustes;

			public BoxCollider zonaEscena;

			public CinemachineVirtualCamera vcam;

			public CinemachineComposer compositor;

			public CinemachineRecomposer recompositor;

			public LineRenderer linea;

			public float apagarEn;

			public Vector3 PosicionCamara => default;
		}

		private struct Originales
		{
			public float distancia;

			public float encuadre;

			public float fovMaximo;
		}

		public const string NombreRaiz = "CamarasInteriores";

		private const float ExtraPrioridad = 100f;

		private const float TiempoEntrar = 0.15f;

		private const float TiempoSalir = 0.35f;

		private readonly List<Interior> _interiores;

		private readonly Dictionary<GangBeastsGroupComposer, Originales> _originales;

		private readonly List<CMVcamTargeter> _camarasJuego;

		private readonly List<CinemachineRecomposer> _recompositoresJuego;

		private readonly List<Transform> _objetivos;

		private bool _libre;

		private float _siguienteModo;

		private float _siguienteBusqueda;

		private Interior _activo;

		private Interior _candidato;

		private float _candidatoDesde;

		private float _fueraDesde;

		private CinemachineBrain _cerebro;

		private CinemachineBlendDefinition _mezclaOriginal;

		private bool _mezclaGuardada;

		private GBEditorCamara _editor;

		private Material _materialLinea;

		public static GBCamarasInteriores Instancia { get; private set; }

		public Interior Previsualizar { get; set; }

		public Interior MostrarZona { get; set; }

		public IReadOnlyList<Interior> Interiores => null;

		public Interior Activo => null;

		public Interior Dentro => null;

		public bool ModoLibre => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Iniciar()
		{
		}

		private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
		{
		}

		private static void Enganchar(Scene escena)
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public static bool EsModoLibre()
		{
			return false;
		}

		private void Activar()
		{
		}

		private void Desactivar()
		{
		}

		private void Update()
		{
		}

		private void BuscarCamarasJuego()
		{
		}

		private void AplicarCamaraNormal()
		{
		}

		private static Vector3 AjustarDesplazamiento(Vector3 v)
		{
			return default;
		}

		private void ObjetivosLocales()
		{
		}

		private void Anadir(List<Actor> lista)
		{
		}

		public void Zona(Interior it, out Vector3 centro, out Quaternion rotacion, out Vector3 tamano)
		{
			centro = default;
			rotacion = default;
			tamano = default;
		}

		public void AsegurarZona(Interior it)
		{
		}

		public static void EstimarZona(Vector3 camara, out Vector3 centro, out Vector3 tamano)
		{
			centro = default;
			tamano = default;
		}

		private static bool Rayo(Vector3 origen, Vector3 direccion, float distancia, out float d)
		{
			d = default;
			return false;
		}

		private bool PuntoEnZona(Interior it, Vector3 p, out float volumen)
		{
			volumen = default;
			return false;
		}

		private void Detectar()
		{
		}

		private float PrioridadBase()
		{
			return 0f;
		}

		private void ActualizarCamarasInteriores()
		{
		}

		private void CrearCamara(Interior it)
		{
		}

		private void ColocarCamara(Interior it, Transform jugador)
		{
		}

		private static CinemachineRecomposer NuevoRecompositor(GameObject go)
		{
			return null;
		}

		private void DibujarZonas()
		{
		}

		private LineRenderer CrearLinea(string nombre)
		{
			return null;
		}
	}
}
