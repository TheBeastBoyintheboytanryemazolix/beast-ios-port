using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Femur;
using GB.NetworkedInput;
using GB.Objetos;
using GB.Visual;
using UnityEngine;

namespace GB.DebugTools
{
	public class GBPruebaEscudo : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CToque_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaEscudo _003C_003E4__this;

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
			public _003CToque_003Ed__12(int _003C_003E1__state)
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
		private sealed class _003CMedir_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaEscudo _003C_003E4__this;

			public GBEscudoCapitan.Movimiento esperado;

			public Action antesDelGolpe;

			public float cargaEsperada;

			public Func<Vector3> direccionGolpe;

			public string nombre;

			private float _003Cinicio_003E5__2;

			private float _003CtCarga_003E5__3;

			private float _003CtGolpe_003E5__4;

			private float _003CmaxMano_003E5__5;

			private float _003CmaxBlanco_003E5__6;

			private float _003CsaludAntes_003E5__7;

			private float _003CsaludMin_003E5__8;

			private bool _003Cnoqueado_003E5__9;

			private float _003CminDistancia_003E5__10;

			private Vector3 _003CfueraAlGolpe_003E5__11;

			private string _003CestadoBlanco_003E5__12;

			private GBEscudoCapitan.Movimiento _003Cvisto_003E5__13;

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
			public _003CMedir_003Ed__15(int _003C_003E1__state)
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
		private sealed class _003CPrueba_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaEscudo _003C_003E4__this;

			private GBDebugMap _003Cdm_003E5__2;

			private float _003Cespera_003E5__3;

			private bool _003ClejosSinEquipar_003E5__4;

			private Vector3 _003CfrenteInicial_003E5__5;

			private float _003CesperaGolpe_003E5__6;

			private bool _003Cbloqueo_003E5__7;

			private float _003Cdelante_003E5__8;

			private float[] _003Ctemblor_003E5__9;

			private float[] _003Cgiro_003E5__10;

			private bool _003Csoltado_003E5__11;

			private bool _003CsigueSuelto_003E5__12;

			private Color _003CcolorAntes_003E5__13;

			private GBMaterialesEspeciales _003Cmat_003E5__14;

			private int _003CconSlime_003E5__15;

			private int _003Ctotal_003E5__16;

			private int _003Coculta_003E5__17;

			private int _003Cvisible_003E5__18;

			private int _003Cv_003E5__19;

			private Transform _003Cpj_003E5__20;

			private Collider _003Cce_003E5__21;

			private Vector3 _003Cmedia_003E5__22;

			private List<Vector3> _003Cmuestras_003E5__23;

			private float _003CsumaGiro_003E5__24;

			private float _003Cfin_003E5__25;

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
			public _003CPrueba_003Ed__16(int _003C_003E1__state)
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
		private sealed class _003CNuevoBlanco_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaEscudo _003C_003E4__this;

			private int _003Cantes_003E5__2;

			private float _003Cespera_003E5__3;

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
			public _003CNuevoBlanco_003Ed__19(int _003C_003E1__state)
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
		private sealed class _003CRecolocar_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBPruebaEscudo _003C_003E4__this;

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
			public _003CRecolocar_003Ed__22(int _003C_003E1__state)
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
		private sealed class _003CSeguirAncla_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Transform ancla;

			public Actor blanco;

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
			public _003CSeguirAncla_003Ed__23(int _003C_003E1__state)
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

		private Actor _jugador;

		private Actor _blanco;

		private InputState _entrada;

		private GBEscudoCapitan _escudo;

		private int _ok;

		private int _fallos;

		private readonly StringBuilder _resumen;

		private Vector3 _origen;

		private GBDebugMap _dm;

		private bool BlancoUtil => false;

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

		private void Soltar()
		{
		}

		[IteratorStateMachine(typeof(_003CToque_003Ed__12))]
		private IEnumerator Toque(string boton, float duracion = 0.1f)
		{
			return null;
		}

		private Vector3 Pecho(Actor a)
		{
			return default;
		}

		private void ColocarBlanco(Vector3 direccion, float distancia)
		{
		}

		[IteratorStateMachine(typeof(_003CMedir_003Ed__15))]
		private IEnumerator Medir(string nombre, GBEscudoCapitan.Movimiento esperado, float cargaEsperada, Func<Vector3> direccionGolpe, Action antesDelGolpe = null)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CPrueba_003Ed__16))]
		private IEnumerator Prueba()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CNuevoBlanco_003Ed__19))]
		private IEnumerator NuevoBlanco()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CRecolocar_003Ed__22))]
		private IEnumerator Recolocar()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSeguirAncla_003Ed__23))]
		private IEnumerator SeguirAncla(Transform ancla, Actor blanco)
		{
			return null;
		}

		private void Fin()
		{
		}
	}
}
