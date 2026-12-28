using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GB.Stages.Dam
{
	public class GBIgnorarSolapesIniciales : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CRestaurar_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float espera;

			public GBIgnorarSolapesIniciales _003C_003E4__this;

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
			public _003CRestaurar_003Ed__5(int _003C_003E1__state)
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

		public bool esPieza;

		private readonly List<KeyValuePair<Collider, Collider>> _ignorados;

		private void Awake()
		{
		}

		private void Ignorar(Rigidbody rb)
		{
		}

		private void OnJointBreak(float fuerza)
		{
		}

		[IteratorStateMachine(typeof(_003CRestaurar_003Ed__5))]
		private IEnumerator Restaurar(float espera)
		{
			return null;
		}
	}
}
