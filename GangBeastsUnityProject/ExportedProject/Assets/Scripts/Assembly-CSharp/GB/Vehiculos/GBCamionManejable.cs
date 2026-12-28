using System;
using System.Collections.Generic;
using Femur;
using UnityEngine;

namespace GB.Vehiculos
{
	public class GBCamionManejable : MonoBehaviour, IControlHandeler_DriveTarget
	{
		[Header("Piezas (las pone la herramienta)")]
		public Transform asiento;

		public Transform volante;

		public Transform agarreIzquierdo;

		public Transform agarreDerecho;

		public Transform salida;

		public Transform[] ejes;

		public Transform ejeDelantero;

		public Transform ejeTrasero;

		public Transform[] ruedas;

		public float radioRueda;

		public Rigidbody remolque;

		public Vector3 centroMasaLocal;

		public Vector3 centroMasaRemolqueLocal;

		public bool usarCentrosDeMasa;

		[Header("Pesos (0 = no cambiar)")]
		public float masaTractor;

		public float masaRemolque;

		[Tooltip("Potencia del motor (W). 160 kW ~ camion ligero cargado.")]
		[Header("Motor y caja (realista)")]
		public float potencia;

		[Tooltip("Fuerza maxima de traccion (N) a baja velocidad (par motor * relacion / radio).")]
		public float fuerzaTraccionMax;

		public float velocidadMax;

		public float velocidadAtrasMax;

		[Tooltip("Freno motor al soltar el acelerador (N).")]
		public float frenoMotor;

		[Tooltip("Segundos parado con el freno pisado antes de meter reversa (o primera).")]
		public float esperaCambioSentido;

		[Header("Frenos y resistencias")]
		[Tooltip("Fraccion del agarre que usan los frenos a fondo (ABS ~0.85).")]
		public float frenoMax;

		public float resistenciaRodadura;

		[Tooltip("Cd * area frontal (m2) para la resistencia del aire.")]
		public float cdArea;

		[Header("Neumaticos")]
		[Tooltip("Coeficiente de agarre (asfalto seco ~0.9).")]
		public float agarre;

		[Tooltip("Rigidez de deriva (B de Pacejka simplificado): mas alto = el neumatico responde antes.")]
		public float rigidezDeriva;

		[Tooltip("Forma de la curva (C): pico de agarre alrededor de 6-9 grados de deriva.")]
		public float formaDeriva;

		[Header("Direccion")]
		public float giroRuedaMax;

		[Tooltip("Angulo maximo de las ruedas a velocidad maxima (los conductores giran menos a alta velocidad).")]
		public float giroRuedaAltaVelocidad;

		[Tooltip("Volante: fraccion del giro maximo por segundo.")]
		public float rapidezVolante;

		public float rapidezVolanteRetorno;

		public float fuerzaRomperCadera;

		[Header("Suspension (un muelle por rueda)")]
		public float recorridoSuspension;

		public float compresionEstatica;

		public float amortiguacion;

		[Tooltip("Barra estabilizadora: fraccion de la rigidez del muelle que se opone al balanceo.")]
		public float barraEstabilizadora;

		[Header("Ayudas arcade (mezcla con la fisica realista)")]
		[Tooltip("0 = solo neumaticos; 1 = el camion sigue exactamente el giro del volante (bicicleta cinematica).")]
		public float asistenciaGiro;

		[Tooltip("Agarre extra de los ejes traseros (estabilidad: el remolque carga atras; sin esto, trompea).")]
		public float agarreTraseroExtra;

		[Tooltip("En el aire: nivelacion hacia arriba (1/s).")]
		public float estabilizacionAire;

		[Tooltip("En el aire: amortigua los giros de cabeceo/balanceo (1/s).")]
		public float amortiguacionAire;

		[Tooltip("En el suelo: ayuda contra el vuelco a partir de 15 grados de inclinacion.")]
		public float antivuelco;

		[Header("Prueba sin conductor (editor)")]
		public float pruebaAcelerador;

		public float pruebaGiro;

		[NonSerialized]
		public Vector3 pruebaStick;

		[NonSerialized]
		public float[] telCarga;

		[NonSerialized]
		public float[] telDeriva;

		[NonSerialized]
		public bool[] telSatura;

		[NonSerialized]
		public float telAcelerador;

		[NonSerialized]
		public float telGiro;

		[NonSerialized]
		public float telAnguloRuedas;

		public Actor conductor;

		[NonSerialized]
		public int depPasos;

		[NonSerialized]
		public int depSuelo;

		[NonSerialized]
		public float depAcel;

		private Rigidbody _rb;

		private float _masaTotal;

		private Collider[] _colisionesCamion;

		private Vector3 _frenteLocal;

		private ConfigurableJoint _cadera;

		private ConfigurableJoint _manoIzq;

		private ConfigurableJoint _manoDer;

		private HingeJoint _bisagraVolante;

		private readonly List<Collider> _colisionesConductor;

		private Rigidbody[] _partes;

		private float _desde;

		private float _bloqueoHasta;

		private Actor _ultimo;

		private float _giroActual;

		private float _anguloRuedas;

		private float[] _rodado;

		private bool _listo;

		private int[] _ejeDeRueda;

		private Quaternion[] _rotRel;

		private Vector3[] _centroRel;

		private Vector3[] _offRel;

		private Vector3 _ejeGiroLocal;

		private Vector3 _arribaLocal;

		private int[] _ladoRueda;

		private float[] _mediaVia;

		private float[] _ext;

		private float _k;

		private float _c;

		private float _escalaG;

		private float _batalla;

		private bool _reversa;

		private float _tiempoCambio;

		public float Velocidad { get; private set; }

		public Vector3 Frente => default;

		private static bool Autoridad => false;

		public bool EnReversa => false;

		private void Awake()
		{
		}

		public void Preparar()
		{
		}

		private void FixedUpdate()
		{
		}

		private void LateUpdate()
		{
		}

		public void Paso(float dt)
		{
		}

		private bool ConductorSigue()
		{
			return false;
		}

		private void PegarConductor()
		{
		}

		private void Mando(out float acelerador, out float giro)
		{
			acelerador = default;
			giro = default;
		}

		public void MandoDesde(Vector3 stick, out float acelerador, out float giro)
		{
			acelerador = default;
			giro = default;
		}

		public void ReiniciarCaja()
		{
		}

		private void Conducir(float pedal, float giro, float dt)
		{
		}

		private float Muelle(Vector3 montaje, Vector3 arriba, int indice, float dt, out float comp)
		{
			comp = default;
			return 0f;
		}

		private bool Rayo(Vector3 desde, Vector3 dir, float largo, out float distancia)
		{
			distancia = default;
			return false;
		}

		private void ActualizarRuedas()
		{
		}

		private void Postura()
		{
		}

		public bool PuedeSubir(Actor a)
		{
			return false;
		}

		public void Subir(Actor a)
		{
		}

		private void Endurecer()
		{
		}

		public void ReleaseDriveTarget()
		{
		}

		public void Expulsar()
		{
		}

		private void OnDisable()
		{
		}

		private static void Mover(Rigidbody[] partes, Vector3 origen, Vector3 destino, Quaternion giro, Vector3 velocidad)
		{
		}

		private void Ignorar(bool ignorar)
		{
		}

		private static void Bloquear(ConfigurableJoint j)
		{
		}

		private static ConfigurableJoint Mano(Transform agarre, BodyPart mano)
		{
			return null;
		}

		private static void Quitar(ref ConfigurableJoint j)
		{
		}
	}
}
