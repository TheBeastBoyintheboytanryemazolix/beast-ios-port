using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GB.Game.Data;
using UnityEngine;
using UnityEngine.AI;

namespace GB.Game
{
	public class GBVentsOleadas : MonoBehaviour
	{
		private class Tablon
		{
			public Rigidbody rb;

			public BoxCollider caja;

			public Vector3 posInicial;

			public bool Presente => false;
		}

		[CompilerGenerated]
		private sealed class _003CAbrirPuertasRonda_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBVentsOleadas _003C_003E4__this;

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
			public _003CAbrirPuertasRonda_003Ed__41(int _003C_003E1__state)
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

		public const string Escena = "Vents";

		private const float SueloPlataforma = -5.78f;

		private static readonly string[] Trajes;

		private readonly List<Tablon> _tablones;

		private readonly List<Bounds> _fijos;

		private NavMeshData _datos;

		private NavMeshDataInstance _malla;

		private int _estado;

		private float _proxima;

		private int _siguiente;

		private readonly List<OnTriggerStayApplyForce> _puertas;

		private readonly HashSet<Joint> _reforzadas;

		public const float ResistenciaPuente = 25000f;

		private List<Transform> _marcadores;

		private float _proximaPuerta;

		private readonly List<Collider> _bloqueos;

		private static readonly int[][] Oleadas;

		public static GBVentsOleadas Instancia { get; private set; }

		public int TablonesPresentes => 0;

		public int TablonesTotales => 0;

		public static void Preparar()
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void BuscarTablones()
		{
		}

		private static void Caja(List<NavMeshBuildSource> fuentes, float x0, float x1, float z0, float z1, float yTop)
		{
		}

		private void Reconstruir()
		{
		}

		private int Firma()
		{
			return 0;
		}

		private void Update()
		{
		}

		private void CrearPuntosLanzamiento()
		{
		}

		private static void Punto(Transform padre, Vector3 pos)
		{
		}

		private bool AparecerEnPlataforma(int indice, int total, int tipo, out Vector3 posicion, out Quaternion rotacion, out Transform ancla)
		{
			posicion = default;
			rotacion = default;
			ancla = null;
			return false;
		}

		private void BuscarBloqueos()
		{
		}

		private bool LadoAbierto(float lado)
		{
			return false;
		}

		private void ActualizarColisionPuertas()
		{
		}

		private void BuscarPuertas()
		{
		}

		public void AbrirPuertas(float lado, float segundos)
		{
		}

		[IteratorStateMachine(typeof(_003CAbrirPuertasRonda_003Ed__41))]
		private IEnumerator AbrirPuertasRonda(int ronda)
		{
			return null;
		}

		private void ReforzarPuente()
		{
		}

		private static int[] TiposDeRonda(int ronda)
		{
			return null;
		}

		private static Wave Composicion(int ronda, Wave oleada)
		{
			return null;
		}
	}
}
