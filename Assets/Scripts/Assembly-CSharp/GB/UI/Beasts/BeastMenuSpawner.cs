using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using UnityEngine;

namespace GB.UI.Beasts
{
	public class BeastMenuSpawner : MonoBehaviour
	{
		private class ActorHolder
		{
			public Actor beast;

			public bool locked;
		}

		[CompilerGenerated]
		private sealed class _003CEnsureAtSpawn_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Actor actor;

			public Transform spawn;

			private int _003Ci_003E5__2;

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
			public _003CEnsureAtSpawn_003Ed__12(int _003C_003E1__state)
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

		public Action<int, Actor> OnBeastGenerated;

		[SerializeField]
		private Transform[] _spawnPoint;

		[SerializeField]
		private Transform _beastParent;

		private bool _isReady;

		private ActorHolder[] _actorHolders;

		private const float MaxSpawnDrift = 2f;

		public int TotalPoints => 0;

		private void Awake()
		{
		}

		private void Init()
		{
		}

		private Actor GenBeastFor(int point)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CEnsureAtSpawn_003Ed__12))]
		private IEnumerator EnsureAtSpawn(Actor actor, Transform spawn)
		{
			return null;
		}

		public Actor GetActor(int point)
		{
			return null;
		}

		public bool GetLock(int point)
		{
			return false;
		}

		public void SetLock(int point, bool locked)
		{
		}

		public int SetPointFor(Actor point)
		{
			return 0;
		}

		public int GetFirstFreePoint()
		{
			return 0;
		}
	}
}
