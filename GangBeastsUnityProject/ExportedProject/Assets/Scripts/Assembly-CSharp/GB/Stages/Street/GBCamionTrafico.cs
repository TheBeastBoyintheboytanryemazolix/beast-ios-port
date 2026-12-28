using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Femur;
using UnityEngine;

namespace GB.Stages.Street
{
	[RequireComponent(typeof(Rigidbody))]
	public class GBCamionTrafico : MonoBehaviour, IVehiculoTrafico
	{
		[Min(0.1f)]
		[Tooltip("Aceleracion (m/s2).")]
		[Header("Marcha")]
		public float aceleracion;

		[Min(0.1f)]
		[Tooltip("Deceleracion al frenar (m/s2).")]
		public float deceleracion;

		[Min(0.1f)]
		[Tooltip("Que tan rapido gira hacia la direccion de la ruta.")]
		public float giro;

		[Min(0f)]
		[Tooltip("Distancia, desde el morro, a la que frena si hay algo delante (m). La pone GBStreetTrafico al arrancar.")]
		[Header("Frenar")]
		public float distanciaFrenado;

		[Tooltip("Ancho y alto de la zona que vigila delante (m).")]
		public Vector2 anchoAltoDeteccion;

		[Min(0f)]
		[Tooltip("Distancia del centro del camion a su morro (m).")]
		public float morro;

		[Min(0f)]
		[Tooltip("Segundos parado por una bestia antes de seguir igualmente (0 = nunca espera).")]
		public float paciencia;

		[Tooltip("Velocidad al seguir sin paciencia (m/s): aparta a la bestia empujandola.")]
		[Min(0f)]
		public float velocidadImpaciente;

		[Tooltip("Probabilidad por segundo de un frenazo sin motivo (atascos).")]
		[Range(0f, 0.2f)]
		public float probabilidadFrenazo;

		public Vector2 duracionFrenazo;

		[Header("Atropello")]
		[Tooltip("Velocidad minima (m/s) para que un golpe sea atropello (KO + empujon).")]
		[Min(0f)]
		public float velocidadAtropello;

		[Tooltip("Dano del atropello (1000 = KO seguro).")]
		[Min(0f)]
		public float danoAtropello;

		[Tooltip("Empujon del atropello: hacia delante (por m/s del camion) y hacia arriba (m/s).")]
		public Vector2 empujon;

		[Min(0.05f)]
		[Tooltip("Radio de las ruedas (m), para girarlas a la velocidad del camion.")]
		[Header("Ruedas")]
		public float radioRueda;

		public bool invertirGiroRuedas;

		[Header("Faros")]
		public bool encenderFaros;

		private Rigidbody _rb;

		private readonly List<Vector3> _ruta;

		private readonly List<float> _acumulado;

		private float _largo;

		private float _s;

		private float _velocidad;

		private float _crucero;

		private float _frenadoHasta;

		private float _bloqueadoPorBestia;

		private bool _enRuta;

		private TruckWheels[] _ruedas;

		private readonly Dictionary<Actor, float> _atropellados;

		private readonly Collider[] _hits;

		[NonSerialized]
		public int idRed;

		private bool _replica;

		private Vector3 _posicionRed;

		private Quaternion _rotacionRed;

		private float _tiempoRed;

		[CompilerGenerated]
		private Action<GBCamionTrafico> m_OnLlega;

		public bool EnRuta => false;

		public float Velocidad => 0f;

		public event Action<GBCamionTrafico> OnLlega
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

		public void AplicarRed(Vector3 posicion, Quaternion rotacion, float velocidad)
		{
		}

		private void FixedUpdateReplica()
		{
		}

		private void Awake()
		{
		}

		public void Arrancar(Vector3[] ruta, float velocidad)
		{
		}

		public void Frenar(float duracion)
		{
		}

		public void Reanudar()
		{
		}

		private void FixedUpdate()
		{
		}

		private void Update()
		{
		}

		private float VelocidadObjetivo(float dt)
		{
			return 0f;
		}

		private void Delante(out float distVehiculo, out bool bestia)
		{
			distVehiculo = default;
			bestia = default;
		}

		private void OnCollisionEnter(Collision collision)
		{
		}

		private Vector3 Punto(float s)
		{
			return default;
		}

		private Vector3 Direccion(float s)
		{
			return default;
		}

		private int Tramo(float s)
		{
			return 0;
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
