using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using GB.Networking.Objects;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-32000)]
public class DebugSceneBootstrapper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CBootstrapRoutine_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugSceneBootstrapper _003C_003E4__this;

		public Scene scene;

		private float _003Cwaited_003E5__2;

		private NetBeast _003Cbeast_003E5__3;

		private Actor _003Cbound_003E5__4;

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
		public _003CBootstrapRoutine_003Ed__3(int _003C_003E1__state)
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

	private const float WAIT_TIMEOUT = 30f;

	private readonly List<GameObject> _suspendedRoots;

	private void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CBootstrapRoutine_003Ed__3))]
	private IEnumerator BootstrapRoutine(Scene scene)
	{
		return null;
	}

	private static void EnsurePlayArea(Scene scene, Actor bound)
	{
	}

	private static bool GlobalsReady()
	{
		return false;
	}

	private static NetBeast RegisterLocalBeast()
	{
		return null;
	}

	private static void RegisterLocalPlatform(int connectionId)
	{
	}

	private Actor BindSceneActor(Scene scene, NetBeast beast)
	{
		return null;
	}

	private void ResumeScene()
	{
	}
}
