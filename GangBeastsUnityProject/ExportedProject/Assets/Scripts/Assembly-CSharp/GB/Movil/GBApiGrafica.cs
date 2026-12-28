using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GB.Movil
{
	public class GBApiGrafica : MonoBehaviour
	{
		public enum Api
		{
			Automatico = 0,
			OpenGL = 1,
			Vulkan = 2
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBApiGrafica _003C_003E4__this;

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
			public _003CStart_003Ed__18(int _003C_003E1__state)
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

		private const float SegundosConfirmar = 30f;

		private const int Vulkan11 = 4198400;

		private const string ClaveEditor = "GB_API_GRAFICA";

		private static Api? _seleccion;

		public static bool EnVulkan => false;

		public static string NombreActiva => null;

		public static Api Seleccion
		{
			get
			{
				return Api.Automatico;
			}
			set
			{
			}
		}

		public static bool TieneVulkan => false;

		public static bool VulkanFallo => false;

		public static bool RecomendarVulkan(string gpu)
		{
			return false;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Iniciar()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__18))]
		private IEnumerator Start()
		{
			return null;
		}

		private static AndroidJavaObject Actividad()
		{
			return null;
		}

		private static AndroidJavaObject Preferencias()
		{
			return null;
		}

		private static int LeerEntero(string clave, int porDefecto)
		{
			return 0;
		}

		private static void Editar(Action<AndroidJavaObject> cambios)
		{
		}
	}
}
