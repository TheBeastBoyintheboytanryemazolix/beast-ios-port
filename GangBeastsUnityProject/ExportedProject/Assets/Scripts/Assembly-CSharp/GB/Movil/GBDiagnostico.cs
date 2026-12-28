using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine.Rendering.Universal;

namespace GB.Movil
{
	public static class GBDiagnostico
	{
		[CompilerGenerated]
		private sealed class _003CDatosRenderer_003Ed__0 : IEnumerable<ScriptableRendererData>, IEnumerable, IEnumerator<ScriptableRendererData>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ScriptableRendererData _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private UniversalRenderPipelineAsset urp;

			public UniversalRenderPipelineAsset _003C_003E3__urp;

			private ScriptableRendererData[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			ScriptableRendererData IEnumerator<ScriptableRendererData>.Current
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
			public _003CDatosRenderer_003Ed__0(int _003C_003E1__state)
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

			[DebuggerHidden]
			IEnumerator<ScriptableRendererData> IEnumerable<ScriptableRendererData>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[IteratorStateMachine(typeof(_003CDatosRenderer_003Ed__0))]
		internal static IEnumerable<ScriptableRendererData> DatosRenderer(UniversalRenderPipelineAsset urp)
		{
			return null;
		}

		internal static FieldInfo CampoIntermedia(ScriptableRendererData datos)
		{
			return null;
		}

		internal static void Invalidar(ScriptableRendererData datos)
		{
		}
	}
}
