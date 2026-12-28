using System.Collections.Generic;
using Femur;
using UnityEngine;

namespace GB.Objetos
{
	public class GBEscudoCapitan : MonoBehaviour
	{
		public enum Fase
		{
			Nada = 0,
			Carga = 1,
			Golpe = 2,
			Recuperar = 3,
			Bloqueo = 4
		}

		public enum Movimiento
		{
			Barrido = 0,
			Embestida = 1,
			Gancho = 2,
			Picado = 3
		}

		public const string RutaRecurso = "GBObjetos/GBEscudoCapitan";

		public Vector3 posicionEnBrazo;

		public Quaternion rotacionEnBrazo;

		public float masa;

		public float radioRecoger;

		public float tiempoCarga;

		public float tiempoCargaAire;

		public float tiempoGolpe;

		public float tiempoRecuperar;

		public float empujeGolpe;

		public float danoGolpe;

		public static bool Registro;

		public static bool GuardiaAntiguaPrueba;

		private static readonly Dictionary<Actor, GBEscudoCapitan> _portados;

		private static readonly Dictionary<Actor, float> _esperaRecoger;

		private static readonly List<GBEscudoCapitan> _sueltos;

		private Collider _collider;

		private Rigidbody _cuerpo;

		private Actor _portador;

		private readonly List<Collider> _ignorados;

		private Fase _fase;

		private Movimiento _movimiento;

		private float _tiempoFase;

		private bool _pulsando;

		private float _tiempoPulsado;

		private float _ultimaY;

		private float _esperaAtaque;

		private bool _modificadoresPuestos;

		private float _empujeOriginal;

		private float _danoOriginal;

		private Vector3 _direccionEmbestida;

		private Vector3 _frenteAtaque;

		private const float GiroApuntado = 6f;

		private readonly HashSet<Actor> _golpeados;

		private readonly Collider[] _solapes;

		private float _masaBrazo;

		private float _masaAntebrazo;

		private float _masaMano;

		private float DuracionGolpe => 0f;

		private float DuracionRecuperar => 0f;

		public Vector3 FrenteAtaque => default;

		public Vector3 UltimoLanzamiento { get; private set; }

		public Actor Portador => null;

		public Fase FaseActual => Fase.Nada;

		public Movimiento MovimientoActual => Movimiento.Barrido;

		public float TiempoFase => 0f;

		public bool Golpeando => false;

		public bool UsaBrazo => false;

		public static IReadOnlyList<GBEscudoCapitan> Sueltos => null;

		private static bool Autoridad => false;

		private Transform Pecho => null;

		private bool EjesMundo => false;

		private Vector3 Derecha => default;

		private Vector3 Delante => default;

		private Vector3 Arriba => default;

		private Vector3 Frente => default;

		private Vector3 DelantePlano => default;

		private void SujetarTorso(float velocidad, float giro = 0f)
		{
		}

		private void ApuntarDuranteCarga(ControlHandeler control, float dt)
		{
		}

		private void Inclinar(float k, float velocidad)
		{
		}

		private void LanzarRivales()
		{
		}

		private Vector3 DireccionLanzamiento(Actor rival)
		{
			return default;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		public static bool Lleva(Actor actor, out GBEscudoCapitan escudo)
		{
			escudo = null;
			return false;
		}

		public static GBEscudoCapitan Crear(Vector3 posicion, Quaternion rotacion)
		{
			return null;
		}

		private static void Log(string texto)
		{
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

		private void OnDestroy()
		{
		}

		private void FixedUpdate()
		{
		}

		private void BuscarPortador()
		{
		}

		private void BuscarEn(List<Actor> lista, Vector3 p)
		{
		}

		public void Equipar(Actor actor)
		{
		}

		public void Soltar(string motivo)
		{
		}

		public void TickBrazo(ControlHandeler control)
		{
		}

		private void EmpezarAtaque(ControlHandeler control)
		{
		}

		private void Cambiar(Fase fase)
		{
		}

		private void Orientar(Vector3 brazo, Vector3 antebrazo, float velocidad, float estabilidad = 0.01f)
		{
		}

		private void FrenarBrazo(float conservar)
		{
		}

		private static void Frenar(Rigidbody rb, Vector3 giroPecho, Vector3 velPecho, float conservar)
		{
		}

		private void PoseBloqueo()
		{
		}

		private void PoseCarga()
		{
		}

		private void ImpulsoGolpe()
		{
		}

		private void PoseGolpe()
		{
		}

		private void PoseRecuperar()
		{
		}

		private void PonerModificadores()
		{
		}

		private void QuitarModificadores()
		{
		}

		private void RestablecerBrazo(Actor a)
		{
		}
	}
}
