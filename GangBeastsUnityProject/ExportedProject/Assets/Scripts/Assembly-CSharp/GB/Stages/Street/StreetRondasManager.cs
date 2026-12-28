using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using GB.Game.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GB.Stages.Street
{
	public class StreetRondasManager : MonoBehaviour
	{
		public enum Estado
		{
			Esperando = 0,
			Armada = 1,
			Activa = 2
		}

		private struct Enemigo
		{
			public Actor actor;

			public Transform objetivoAnterior;

			public float despertarEn;

			public bool despierto;
		}

		[CompilerGenerated]
		private sealed class _003CPrepararRonda_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public StreetRondasManager _003C_003E4__this;

			public int ronda;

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
			public _003CPrepararRonda_003Ed__34(int _003C_003E1__state)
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

		[Header("Zonas")]
		public List<StreetZona> zonas;

		[Tooltip("Zona (indice en 'zonas') de cada ronda: ronda 1 = primer elemento... Si hay mas rondas, se repite la ultima.")]
		public List<int> zonaPorRonda;

		[Header("Enemigos")]
		[Tooltip("Al activarse la zona, cada enemigo despierta tras un retardo aleatorio entre 0 y este valor (s).")]
		[Range(0f, 2f)]
		public float reaccionMaxima;

		[Tooltip("Segundos entre enemigo y enemigo al aparecer (0 = todos a la vez).")]
		[Min(0f)]
		public float intervaloAparicion;

		[Header("Bestias grandes")]
		[Tooltip("Tipos (indices de WavesData.beastTypePref) que son bestias grandes y aparecen en el garaje.")]
		public List<int> tiposBestiaGrande;

		[Tooltip("Ademas, cuenta como grande cualquier tipo cuyo prefab contenga alguna de estas palabras.")]
		public List<string> nombresBestiaGrande;

		[Min(0f)]
		[Tooltip("Separacion entre bestias grandes que aparecen en el mismo punto (m).")]
		public float separacionGrandes;

		[Header("Trajes")]
		[Tooltip("Cada enemigo lleva un traje distinto (de los presets de trajes del juego; no se repite hasta agotarlos).")]
		public bool trajesDistintos;

		[Header("Depuracion")]
		public bool teclasDepuracion;

		[Tooltip("Activa la zona armada sin entrar en ella.")]
		public Key teclaActivarZona;

		private Estado _estado;

		private int _ronda;

		private StreetZona _zona;

		private int _grandesEnRonda;

		private float _proximaComprobacion;

		private bool _composicionMostrada;

		private readonly List<Enemigo> _enemigos;

		private readonly List<string> _mazoTrajes;

		public Estado EstadoActual => Estado.Esperando;

		public int Ronda => 0;

		public StreetZona ZonaActual => null;

		public int EnemigosDormidos => 0;

		public int EnemigosDespiertos => 0;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private void AlIniciarOleadas()
		{
		}

		[IteratorStateMachine(typeof(_003CPrepararRonda_003Ed__34))]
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

		[ContextMenu("Activar zona armada")]
		public void ActivarZona()
		{
		}

		private StreetZona ZonaDeRonda(int ronda)
		{
			return null;
		}

		private static void Dormir(Actor actor, Transform ancla)
		{
		}

		private static void Despertar(Enemigo enemigo)
		{
		}

		private void DespertarEnemigos()
		{
		}

		private void OlvidarEnemigos()
		{
		}

		private int Contar(bool despiertos)
		{
			return 0;
		}

		private Wave ComponerOleada(int ronda, Wave original)
		{
			return null;
		}

		private string SiguienteTraje()
		{
			return null;
		}

		private bool EsBestiaGrande(int tipo)
		{
			return false;
		}

		private void MostrarComposicion()
		{
		}
	}
}
