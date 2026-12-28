using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace GB.Stages.Summit
{
	public class TelefericosManager : MonoBehaviour
	{
		public enum Fuente
		{
			ModoOleadasDelJuego = 0,
			ContarEnemigos = 1,
			Manual = 2
		}

		public enum Estado
		{
			Estacionado = 0,
			Llegando = 1,
			Combate = 2,
			Partiendo = 3,
			Libre = 4
		}

		public enum Cabina
		{
			Roja = 0,
			Verde = 1
		}

		private struct Enemigo
		{
			public Actor actor;

			public Transform objetivoAnterior;

			public float despertarEn;

			public bool despierto;
		}

		[CompilerGenerated]
		private sealed class _003CEsperarCabinasParaOleada_003Ed__104 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TelefericosManager _003C_003E4__this;

			public int ronda;

			private float _003Climite_003E5__2;

			private float _003Caparicion_003E5__3;

			private float _003Cfin_003E5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CEsperarCabinasParaOleada_003Ed__104(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[Header("Cabinas")]
		public TelefericoController cabinaRoja;

		public TelefericoController cabinaVerde;

		[Header("Movimiento")]
		[Tooltip("Velocidad maxima a lo largo del cable (m/s).")]
		[Min(0.1f)]
		public float velocidadMaxima;

		[Min(0f)]
		[Tooltip("Segundos que dura la aceleracion al arrancar (y el frenado al llegar).")]
		public float duracionAceleracion;

		[Min(0f)]
		[Tooltip("Espera en la estacion antes de volver a salir hacia el encuentro.")]
		public float esperaEnEstacion;

		[Tooltip("Pausa entre que las cabinas se detienen y se suelta la oleada (solo sin aparicion anticipada).")]
		[Min(0f)]
		public float esperaTrasLlegar;

		[Tooltip("En la primera ronda las cabinas salen de sus estaciones. Si no, empiezan ya en el encuentro.")]
		public bool primeraRondaDesdeEstaciones;

		[Header("Oleadas")]
		public Fuente fuente;

		[Tooltip("ContarEnemigos: cuenta los actores IA vivos.")]
		public bool contarActoresIA;

		[Tooltip("ContarEnemigos: si no esta vacio, solo cuenta actores IA con este tag.")]
		public string tagEnemigos;

		[Tooltip("ContarEnemigos: objetos que cuentan como enemigos mientras esten activos.")]
		public List<GameObject> enemigosExtra;

		[Tooltip("ContarEnemigos: segundos de combate antes de empezar a comprobar (deja aparecer a los enemigos).")]
		[Min(0f)]
		public float esperaMinimaCombate;

		[Min(0f)]
		[Tooltip("ContarEnemigos: numero de oleadas (0 = sin fin).")]
		public int numeroDeOleadas;

		[Min(1f)]
		[Tooltip("Modo de oleadas: segundos maximos que se retiene una oleada esperando a las cabinas.")]
		public float esperaMaximaOleada;

		[Tooltip("Los enemigos aparecen al salir las cabinas, dentro de la cabina contraria a la del jugador, y duermen hasta el encuentro. Apagado = comportamiento anterior (aparecen al llegar, en los puntos normales).")]
		[Header("Aparicion anticipada de enemigos (modo de oleadas del juego)")]
		public bool aparicionAnticipada;

		[Tooltip("Cabina del jugador si no hay jugadores en ninguna o hay empate.")]
		public Cabina cabinaPorDefecto;

		[Tooltip("Segundos desde que las cabinas arrancan hasta que aparece el primer enemigo.")]
		[Min(0f)]
		public float retardoAparicion;

		[Min(0f)]
		[Tooltip("Segundos entre enemigo y enemigo (0 = todos a la vez). Se acorta solo si no da tiempo a que aparezcan todos antes de llegar al encuentro.")]
		public float intervaloEscalonado;

		[Tooltip("Al llegar, cada enemigo despierta tras un retardo aleatorio entre 0 y este valor (s).")]
		[Range(0f, 1f)]
		public float reaccionMaxima;

		[Header("Cuerpo a cuerpo / Bandas (movimiento libre)")]
		[Tooltip("En los modos que no son Oleadas, al empezar la ronda las cabinas encadenan tramos aleatorios: a la par (una al lado de la otra, en la misma direccion) o separandose (en direcciones opuestas) y volviendo a juntarse.")]
		public bool movimientoLibre;

		[Tooltip("Velocidad maxima en el movimiento libre (m/s).")]
		[Min(0.1f)]
		public float velocidadLibre;

		[Tooltip("Probabilidad de que un tramo separe las cabinas (si no, van a la par).")]
		[Range(0f, 1f)]
		public float probabilidadSeparar;

		[Tooltip("Distancia entre cabinas (a lo largo del cable) al separarse: minima y maxima.")]
		public Vector2 separacion;

		[Tooltip("Hasta donde se alejan del encuentro cuando van a la par (m).")]
		[Min(0f)]
		public float recorridoALaPar;

		[Tooltip("Pausa entre tramos (s): minima y maxima.")]
		public Vector2 pausaLibre;

		[Tooltip("En Cuerpo a cuerpo / Bandas los soportes de las cabinas se pueden romper a golpes (tumbar la cabina).")]
		[Header("Soportes rompibles")]
		public bool soportesRompibles;

		[Tooltip("Tambien en Oleadas.")]
		public bool soportesEnOleadas;

		[Header("Cristales")]
		[Tooltip("Muestra los cristales (rompibles) de las cabinas.")]
		public bool mostrarCristales;

		[Header("Volumen de muerte general")]
		[Tooltip("Se baja por debajo del punto mas bajo del recorrido para que las cabinas no lo atraviesen.")]
		public Transform volumenMuerteGeneral;

		[Min(0f)]
		public float margenVolumenMuerte;

		[Header("Eventos")]
		public UnityEvent OnCarsArrived;

		public UnityEvent OnCarsDeparted;

		public UnityEvent OnCarsDocked;

		[Header("Depuracion")]
		public bool teclasDepuracion;

		[Tooltip("Simula 'oleada limpiada'.")]
		public Key teclaOleadaLimpiada;

		[Tooltip("Inicia una ronda (las cabinas van al encuentro).")]
		public Key teclaIniciarRonda;

		[Tooltip("Activa / para el movimiento libre (para probar Cuerpo a cuerpo / Bandas en Ski Lift).")]
		public Key teclaMovimientoLibre;

		[Tooltip("Dana un soporte al azar (6 de vida; 4 pulsaciones lo rompen con la vida por defecto).")]
		public Key teclaDanarSoporte;

		private float _proximoTramo;

		private Estado _estado;

		private bool _enEstacionFinal;

		private bool _rondaPendiente;

		private bool _primeraRondaPreparada;

		private float _tiempoEstado;

		private float _proximaComprobacion;

		private float _proximosCristales;

		private int _rondasCompletadas;

		private bool _llegadaNotificada;

		private bool _salidaPendiente;

		private int _cabinaJugador;

		private int _jugadoresRoja;

		private int _jugadoresVerde;

		private bool _aparicionActiva;

		private readonly List<Enemigo> _enemigos;

		private readonly List<Vector3> _posicionesAparicion;

		public Estado EstadoActual => Estado.Estacionado;

		public int RondasCompletadas => 0;

		public string CabinaJugadorTexto => null;

		public TelefericoController CabinaEnemigos => null;

		public List<Vector3> PosicionesAparicion => null;

		public int EnemigosDormidos => 0;

		public int EnemigosDespiertos => 0;

		private bool HayCabinas => false;

		private static bool Replica => false;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private static void ColocarEnEncuentro(TelefericoController cabina)
		{
		}

		private void AlEmpezarRonda()
		{
		}

		private void ActivarSoportes(bool activos)
		{
		}

		public void IniciarMovimientoLibre()
		{
		}

		public void PararMovimientoLibre()
		{
		}

		private void SiguienteTramoLibre()
		{
		}

		private static Vector3 PosSuperior(TelefericoController c)
		{
			return default;
		}

		private static Vector3 PosInferior(TelefericoController c)
		{
			return default;
		}

		private static Vector3 PuntoEnCable(TelefericoController c, float s)
		{
			return default;
		}

		private void OnWavesInit()
		{
		}

		private void PrepararPrimeraRonda()
		{
		}

		public void StartRound()
		{
		}

		public void NotifyWaveCleared()
		{
		}

		private void IniciarLlegada()
		{
		}

		private void DetectarCabinaJugador()
		{
		}

		public static Cabina ElegirCabina(int jugadoresRoja, int jugadoresVerde, Cabina porDefecto)
		{
			return Cabina.Roja;
		}

		private float Viajar(Vector3 destinoRoja, Vector3 destinoVerde)
		{
			return 0f;
		}

		private float Viajar(Vector3 destinoRoja, Vector3 destinoVerde, float velocidad)
		{
			return 0f;
		}

		private void CambiarEstado(Estado estado)
		{
		}

		private void Update()
		{
		}

		private void AplicarCristales()
		{
		}

		private void LeerTeclasDepuracion()
		{
		}

		public void DanarSoporteAlAzar(float dano)
		{
		}

		public int ContarEnemigosVivos()
		{
			return 0;
		}

		[IteratorStateMachine(typeof(_003CEsperarCabinasParaOleada_003Ed__104))]
		private IEnumerator EsperarCabinasParaOleada(int ronda)
		{
			return null;
		}

		private bool ResolverAparicion(int indice, int total, int tipo, out Vector3 posicion, out Quaternion rotacion, out Transform ancla)
		{
			posicion = default;
			rotacion = default;
			ancla = null;
			return false;
		}

		private float IntervaloAparicion(int total)
		{
			return 0f;
		}

		private void AlAparecerEnemigo(Actor actor, Transform ancla)
		{
		}

		private void ProgramarDespertar()
		{
		}

		private void DespertarEnemigos()
		{
		}

		private static void Dormir(Actor actor, Transform ancla)
		{
		}

		private static void Despertar(Enemigo enemigo)
		{
		}

		private int ContarEnemigos(bool despiertos)
		{
			return 0;
		}

		private void OlvidarEnemigos()
		{
		}

		private void OnWaveEnded(int ronda, bool jugadoresVivos)
		{
		}

		private void BajarVolumenMuerteGeneral()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
