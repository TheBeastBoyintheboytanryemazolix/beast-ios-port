using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Femur;
using GB.Networking.Utils.Spawn;
using GB.Online;
using UnityEngine;

namespace GB.Stages.Summit
{
	[DisallowMultipleComponent]
	public class TelefericoController : MonoBehaviour, IGBSincronizable
	{
		[Tooltip("Estacion superior del cable.")]
		[Header("Recorrido (Transforms vacios, se pueden mover en el editor)")]
		public Transform puntoSuperior;

		[Tooltip("Estacion inferior del cable.")]
		public Transform puntoInferior;

		[Tooltip("Donde se detiene la cabina para la oleada (junto a la otra cabina).")]
		public Transform puntoDeEncuentro;

		[Tooltip("En la primera ronda la cabina sale de la estacion superior (roja: baja) o de la inferior (verde: sube).")]
		public bool empiezaEnSuperior;

		[Header("Enemigos")]
		[Tooltip("Puntos del interior de la cabina donde aparecen los enemigos cuando esta es la cabina contraria a la del jugador. Vacio = los puntos de aparicion de la cabina que estan por debajo de su pivote (el suelo, no el techo).")]
		public List<GBSpawnPoint> puntosEnemigos;

		[Tooltip("Interpola las piezas entre pasos de fisica (movimiento mas suave en camara).")]
		[Header("Fisica")]
		public bool interpolar;

		[Tooltip("Marca las piezas como plataforma movil para el actor (InteractableObject.movingPlatform).")]
		public bool marcarComoPlataformaMovil;

		[Header("Pasajeros")]
		[Tooltip("Transmite la aceleracion de la cabina a los personajes que van encima o dentro (los ragdolls solo con friccion se quedan atras al arrancar y frenar, sobre todo en el techo).")]
		public bool arrastrarPasajeros;

		[Tooltip("Cuanto se amplia la caja de colliders de la cabina para detectar pasajeros (en Y, solo hacia arriba).")]
		public Vector3 margenPasajeros;

		[Tooltip("Agarre de los pasajeros mientras la cabina se mueve (1/s): rapidez con la que su velocidad a lo largo del cable se iguala a la de la cabina. 0 = solo friccion. Valores altos frenan tambien al andar en ese eje.")]
		[Min(0f)]
		public float agarre;

		[Header("Gizmos")]
		public Color colorGizmo;

		[NonSerialized]
		public string etiquetaDepuracion;

		private Rigidbody[] _partes;

		private Vector3[] _desfases;

		private Vector3 _posicion;

		private Vector3 _origen;

		private Vector3 _direccion;

		private Vector3 _direccionHorizontal;

		private float _distancia;

		private float _duracion;

		private float _aceleracion;

		private float _velocidad;

		private float _tiempo;

		private bool _enMovimiento;

		private bool _iniciado;

		private Vector3 _velocidadAnterior;

		private Bounds _caja;

		private readonly Dictionary<Actor, Rigidbody[]> _cuerpos;

		private readonly List<GBSpawnPoint> _puntosEnemigos;

		private readonly List<GameObject> _cristales;

		private readonly HashSet<GameObject> _cristalesOcultados;

		private bool _cristalesActivadosAlInicio;

		private Quaternion[] _rotacionesIniciales;

		private bool[] _sueltas;

		private Quaternion _rotacion;

		private Quaternion _rotacionObjetivo;

		private Vector3 _pivoteGiro;

		private float _tiempoGiro;

		private bool _caida;

		private float _tiempoCaida;

		private readonly List<TelefericoSoporte> _soportes;

		[CompilerGenerated]
		private Action<TelefericoController> m_AlCaer;

		[NonSerialized]
		public bool soportesActivos;

		[Header("Caida")]
		[Tooltip("Inclinacion maxima (grados) al quedar colgada de un solo soporte.")]
		[Range(0f, 45f)]
		public float inclinacionMaxima;

		[Tooltip("Segundos tras la caida en los que las piezas se desactivan (ya estan fuera del mapa).")]
		[Min(1f)]
		public float limpiarTrasCaida;

		private const int EventoGolpeSoporte = 1;

		private int _claveRed;

		private bool _replica;

		private bool _hayEstadoRed;

		private Vector3 _posicionRed;

		private Vector3 _velocidadRed;

		private Quaternion _rotacionRed;

		private float _tiempoRed;

		private bool _cristalesMostrados;

		private readonly List<Actor> _actoresBorrar;

		public bool Caida => false;

		public List<TelefericoSoporte> Soportes => null;

		public int SoportesRotos => 0;

		public bool EnMovimiento => false;

		public Vector3 Posicion => default;

		public float VelocidadActual { get; private set; }

		public Vector3 VelocidadVector => default;

		public float TiempoRestante => 0f;

		public Vector3 EstacionInicial => default;

		public Vector3 EstacionFinal => default;

		public Vector3 Encuentro => default;

		public List<GBSpawnPoint> PuntosEnemigos => null;

		public List<GameObject> Cristales => null;

		public int NumeroPiezas => 0;

		public event Action<TelefericoController> AlCaer
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public bool EsPieza(Rigidbody rb)
		{
			return false;
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void EscribirEstado(BinaryWriter w)
		{
		}

		public void LeerEstado(BinaryReader r)
		{
		}

		public void RecibirEvento(int codigo, int a, float b)
		{
		}

		public void NotificarGolpeRed(TelefericoSoporte soporte, float dano)
		{
		}

		private void FixedUpdateReplica()
		{
		}

		public void Iniciar()
		{
		}

		private bool TieneRigidbodyEntre(Transform desde, Transform hasta)
		{
			return false;
		}

		private void CrearSoportesDeCristales()
		{
		}

		private void CalcularCaja()
		{
		}

		private void RecogerPuntosEnemigos()
		{
		}

		private void RecogerCristales()
		{
		}

		public void AplicarCristales(bool mostrar)
		{
		}

		public int CristalesVisibles()
		{
			return 0;
		}

		public void Teletransportar(Vector3 destino)
		{
		}

		private Vector3 PosicionPieza(int i)
		{
			return default;
		}

		public static float DuracionViaje(float distancia, float velocidadMaxima, float duracionAceleracion)
		{
			return 0f;
		}

		public void ViajarA(Vector3 destino, float duracion, float duracionAceleracion)
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		public void RomperSoporte(TelefericoSoporte soporte)
		{
		}

		private void Soltar(Rigidbody rb, Vector3 puntoImpulso)
		{
		}

		private static void PrepararParaCaer(Rigidbody rb, float masaMinima)
		{
		}

		private void Inclinar(Vector3 soporteMundo)
		{
		}

		private bool AnimarInclinacion()
		{
			return false;
		}

		public void Caer()
		{
		}

		public bool Contiene(Vector3 p)
		{
			return false;
		}

		public int ContarJugadoresVivos()
		{
			return 0;
		}

		public bool ObtenerAparicionEnemigo(int indice, int total, out Vector3 posicion, out Quaternion rotacion, out Transform ancla)
		{
			posicion = default;
			rotacion = default;
			ancla = null;
			return false;
		}

		private void ArrastrarPasajeros(Vector3 cambioVelocidad, Vector3 velocidadCabina)
		{
		}

		public void AplicarCambioVelocidad(Actor actor, Vector3 cambio)
		{
		}

		public void LimpiarCacheActores()
		{
		}

		private float DistanciaRecorrida(float t)
		{
			return 0f;
		}

		private float VelocidadEn(float t)
		{
			return 0f;
		}

		private static float SmoothStep(float u)
		{
			return 0f;
		}

		private static float IntegralSmoothStep(float u)
		{
			return 0f;
		}

		private Vector3 Pos(Transform t)
		{
			return default;
		}

		private void OnDrawGizmos()
		{
		}
	}
}
