using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using UnityEngine;
using UnityEngine.UI;

namespace GB.Zombis
{
	public class GBZombiPrueba : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBZombiPrueba _003C_003E4__this;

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
			public _003CStart_003Ed__20(int _003C_003E1__state)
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
		private sealed class _003CQuitar_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBZombiPrueba _003C_003E4__this;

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
			public _003CQuitar_003Ed__24(int _003C_003E1__state)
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

		public static readonly Color Piel;

		public static readonly Color Ropa;

		public float fuerzaDesmembrar;

		private Actor _actor;

		private Transform _ancla;

		private RectTransform _barra;

		private RectTransform _relleno;

		private Image _imgRelleno;

		private bool _listo;

		private bool _muerto;

		public bool Listo => false;

		public bool Muerto => false;

		public float Vida => 0f;

		public float VidaMaxima => 0f;

		public RectTransform Barra => null;

		[IteratorStateMachine(typeof(_003CStart_003Ed__20))]
		private IEnumerator Start()
		{
			return null;
		}

		private void CrearBarra()
		{
		}

		private void LateUpdate()
		{
		}

		private void Morir()
		{
		}

		[IteratorStateMachine(typeof(_003CQuitar_003Ed__24))]
		private IEnumerator Quitar()
		{
			return null;
		}
	}
}
