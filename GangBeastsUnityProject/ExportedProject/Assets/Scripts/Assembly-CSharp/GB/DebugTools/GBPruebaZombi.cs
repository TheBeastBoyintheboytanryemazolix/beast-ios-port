using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using GB.NetworkedInput;
using GB.Zombis;
using UnityEngine;

namespace GB.DebugTools
{
	public class GBPruebaZombi : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CToque_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaZombi _003C_003E4__this;

			public string boton;

			public float duracion;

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
			public _003CToque_003Ed__10(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CNuevoZombi_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBDebugMap dm;

			public Action<Actor, GBZombiPrueba> listo;

			private Actor _003Cz_003E5__2;

			private GBZombiPrueba _003Czp_003E5__3;

			private float _003Ct_003E5__4;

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
			public _003CNuevoZombi_003Ed__12(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass13_0
		{
			public Actor zombi;

			public GBZombiPrueba zp;

			public Actor z2;

			public GBZombiPrueba zp2;

			internal void _003CPrueba_003Eb__0(Actor a, GBZombiPrueba c)
			{
			}

			internal void _003CPrueba_003Eb__1(Actor a, GBZombiPrueba c)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CPrueba_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaZombi _003C_003E4__this;

			private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

			private GBDebugMap _003Cdm_003E5__2;

			private float _003Cespera_003E5__3;

			private Vector3 _003CposInicial_003E5__4;

			private Vector3 _003Cf_003E5__5;

			private float _003CvidaAntes_003E5__6;

			private bool _003Cko_003E5__7;

			private int _003CtrozosAntes_003E5__8;

			private int _003CrellenoAntes_003E5__9;

			private Vector3 _003CcentroMuerte_003E5__10;

			private int _003Ccreados_003E5__11;

			private int _003Creutilizados_003E5__12;

			private int _003Ci_003E5__13;

			private float _003Ct_003E5__14;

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
			public _003CPrueba_003Ed__13(int _003C_003E1__state)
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

		public static string CarpetaCapturas;

		private Actor _jugador;

		private InputState _entrada;

		private int _ok;

		private int _fallos;

		public static void Lanzar()
		{
		}

		private void Start()
		{
		}

		private void Resultado(string nombre, bool bien, string detalle)
		{
		}

		private static void Mover(Actor a, Vector3 delta)
		{
		}

		private static Vector3 Pecho(Actor a)
		{
			return default;
		}

		[IteratorStateMachine(typeof(_003CToque_003Ed__10))]
		private IEnumerator Toque(string boton, float duracion = 0.1f)
		{
			return null;
		}

		public static void Captura(string nombre, Vector3 mirar, Vector3 desde)
		{
		}

		[IteratorStateMachine(typeof(_003CNuevoZombi_003Ed__12))]
		private IEnumerator NuevoZombi(GBDebugMap dm, Action<Actor, GBZombiPrueba> listo)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CPrueba_003Ed__13))]
		private IEnumerator Prueba()
		{
			return null;
		}

		private void Fin()
		{
		}
	}
}
