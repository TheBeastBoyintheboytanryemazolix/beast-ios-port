using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using GB.Game.Data;
using UnityEngine;

namespace GB.Stages.Dam
{
	public class DamOleadasManager : MonoBehaviour
	{
		[Serializable]
		public class Entrada
		{
			public string nombre;

			public GBPuertaBatiente puerta;

			[Tooltip("Puntos detras de la puerta donde aparecen los enemigos (se van alternando).")]
			public List<Transform> apariciones;
		}

		[CompilerGenerated]
		private sealed class _003CPrepararRonda_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DamOleadasManager _003C_003E4__this;

			public int ronda;

			private float _003Cfin_003E5__2;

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
			public _003CPrepararRonda_003Ed__12(int _003C_003E1__state)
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

		public List<Entrada> entradas;

		[Tooltip("Segundos entre enemigo y enemigo (alternando puertas).")]
		[Min(0.2f)]
		public float intervaloAparicion;

		[Tooltip("Segundos que se esperan con las puertas abiertas antes del primer enemigo.")]
		[Min(0f)]
		public float esperaTrasAbrir;

		[Min(0.5f)]
		[Tooltip("Segundos tras el ultimo enemigo para cerrar las puertas.")]
		public float cerrarTras;

		public bool trajesDistintos;

		private readonly List<string> _mazoTrajes;

		private readonly int[] _siguientePunto;

		private float _ultimaAparicion;

		private bool _rondaEnCurso;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		[IteratorStateMachine(typeof(_003CPrepararRonda_003Ed__12))]
		private IEnumerator PrepararRonda(int ronda)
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

		private void AlTerminarRonda(int ronda, bool jugadoresVivos)
		{
		}

		private void Update()
		{
		}

		[ContextMenu("Abrir puertas")]
		public void AbrirPuertas()
		{
		}

		[ContextMenu("Cerrar puertas")]
		public void CerrarPuertas()
		{
		}

		private Wave ComponerOleada(int ronda, Wave original)
		{
			return null;
		}

		private string SiguienteTraje()
		{
			return null;
		}

		private void OnDrawGizmos()
		{
		}
	}
}
