using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using GB.NetworkedInput;
using GB.Visual;
using UnityEngine;

namespace GB.DebugTools
{
	public class GBPruebaEsqueleto : MonoBehaviour
	{
		private struct Medida
		{
			public Vector3 pos;

			public Vector3 escala;

			public Quaternion giro;
		}

		[CompilerGenerated]
		private sealed class _003CRecolocar_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaEsqueleto _003C_003E4__this;

			public List<string> filas;

			public string postura;

			public Dictionary<string, Medida> inicial;

			public float[] peor;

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
			public _003CRecolocar_003Ed__10(int _003C_003E1__state)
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
		private sealed class _003CMedirProporciones_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaEsqueleto _003C_003E4__this;

			public Actor a;

			public InputState entrada;

			private List<string> _003Cfilas_003E5__2;

			private float[] _003Cpeor_003E5__3;

			private Dictionary<string, Medida> _003Cinicial_003E5__4;

			private bool _003Cinv_003E5__5;

			private float _003Ct0_003E5__6;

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
			public _003CMedirProporciones_003Ed__11(int _003C_003E1__state)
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
		private sealed class _003CPrueba_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaEsqueleto _003C_003E4__this;

			private float _003Cespera_003E5__2;

			private Actor _003Ca_003E5__3;

			private InputState _003Centrada_003E5__4;

			private Color _003Cantes_003E5__5;

			private ActorCostume _003Cropa_003E5__6;

			private BodyHandeler _003Cb_003E5__7;

			private int _003Cvistos_003E5__8;

			private GBEsqueletoAjustes _003Caj_003E5__9;

			private (string nombre, string[] prendas)[] _003C_003E7__wrap9;

			private int _003C_003E7__wrap10;

			private string _003CnombreConjunto_003E5__12;

			private string _003Cpuestas_003E5__13;

			private GBEsqueletoAjustes.Pieza _003CpPecho_003E5__14;

			private GBEsqueletoAjustes.Pieza _003CpCraneo_003E5__15;

			private GBEsqueletoAjustes.Pieza _003CpPelvis_003E5__16;

			private bool _003CprobarAntes_003E5__17;

			private float _003CtamPecho_003E5__18;

			private Vector3 _003CdespCraneo_003E5__19;

			private float _003CescalaAntes_003E5__20;

			private Vector3 _003CcraneoLocalAntes_003E5__21;

			private float _003CescalaDespues_003E5__22;

			private float _003Csubida_003E5__23;

			private bool _003CpelvisOculta_003E5__24;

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
			public _003CPrueba_003Ed__12(int _003C_003E1__state)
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

		private int _ok;

		private int _fallos;

		private Actor _medido;

		public static void Lanzar()
		{
		}

		private void Start()
		{
		}

		private void Resultado(string nombre, bool bien, string detalle)
		{
		}

		private static Vector3 Inicio(BodyPart p)
		{
			return default;
		}

		private static void Capturas(Actor a, string prefijo)
		{
		}

		private static Dictionary<string, Medida> Medir(Actor a)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CRecolocar_003Ed__10))]
		private IEnumerator Recolocar(string postura, Dictionary<string, Medida> inicial, List<string> filas, float[] peor)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CMedirProporciones_003Ed__11))]
		private IEnumerator MedirProporciones(Actor a, InputState entrada)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CPrueba_003Ed__12))]
		private IEnumerator Prueba()
		{
			return null;
		}
	}
}
