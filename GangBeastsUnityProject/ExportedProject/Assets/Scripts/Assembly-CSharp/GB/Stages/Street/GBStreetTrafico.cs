using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using GB.Online;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GB.Stages.Street
{
	public class GBStreetTrafico : MonoBehaviour, IGBSincronizable
	{
		[Tooltip("Apagado: no sale ningun vehiculo.")]
		public bool activo;

		[Header("Ruta (en orden)")]
		public List<Transform> ruta;

		[Header("Vehiculos")]
		[Tooltip("Prefab del vehiculo (con un componente IVehiculoTrafico).")]
		public GameObject prefabVehiculo;

		[Tooltip("Segundos entre vehiculos: minimo y maximo.")]
		public Vector2 intervalo;

		[Tooltip("Segundos hasta el primer vehiculo.")]
		[Min(0f)]
		public float primerVehiculo;

		[Tooltip("Probabilidad de que salga un convoy (2-3 vehiculos seguidos) en vez de uno.")]
		[Range(0f, 1f)]
		public float probabilidadConvoy;

		[Tooltip("Velocidad de crucero (m/s): minimo y maximo (cada vehiculo la suya).")]
		public Vector2 velocidad;

		[Tooltip("Vehiculos a la vez como maximo.")]
		[Min(1f)]
		public int maximoVehiculos;

		[Tooltip("Distancia a la que un vehiculo frena si tiene algo delante (m).")]
		[Min(0f)]
		public float distanciaFrenado;

		[Header("Depuracion")]
		public bool teclasDepuracion;

		[Tooltip("Saca un vehiculo ya.")]
		public Key teclaVehiculo;

		[CompilerGenerated]
		private Action<GameObject> m_OnVehiculoSale;

		[CompilerGenerated]
		private Action<GameObject> m_OnVehiculoLlega;

		private readonly List<GameObject> _vehiculos;

		private float _siguiente;

		private int _convoyPendiente;

		private int _claveRed;

		private int _siguienteId;

		private readonly Dictionary<int, GBCamionTrafico> _replicas;

		private readonly Dictionary<int, float> _vistoRed;

		private readonly List<int> _borrar;

		public int VehiculosEnRuta => 0;

		public event Action<GameObject> OnVehiculoSale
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

		public event Action<GameObject> OnVehiculoLlega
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

		public Vector3[] PuntosRuta()
		{
			return null;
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

		private void Start()
		{
		}

		private void Update()
		{
		}

		[ContextMenu("Sacar vehiculo")]
		public GameObject SacarVehiculo()
		{
			return null;
		}

		private bool SalidaLibre()
		{
			return false;
		}

		private void OnDrawGizmos()
		{
		}
	}
}
