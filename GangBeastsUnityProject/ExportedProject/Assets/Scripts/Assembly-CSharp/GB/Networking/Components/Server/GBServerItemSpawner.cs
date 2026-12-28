using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CoreNet.Components;
using Femur;
using GB.Data.Loading;
using GB.Networking.Messages;
using GB.Networking.Objects;
using UnityEngine.Networking;

namespace GB.Networking.Components.Server
{
	public class GBServerItemSpawner : NetComponent
	{
		[CompilerGenerated]
		private sealed class _003CVestirBot_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Actor actor;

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
			public _003CVestirBot_003Ed__7(int _003C_003E1__state)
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

		private static readonly ulong[] DEVELOPER_IDS;

		private static int AI_CONTROLLER_STARTIDEX;

		private List<NetBeast> _aiNetPlayers;

		public static SpawnList.SpawnInfo[] Invocables => null;

		private new void Awake()
		{
		}

		private bool SpawnDesdeLista(NetSpawnObjectMessage msg, NetworkConnection conn)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CVestirBot_003Ed__7))]
		private static IEnumerator VestirBot(Actor actor)
		{
			return null;
		}

		private void ReceiveSpawnRequest(NetSpawnObjectMessage msg, NetworkConnection conn)
		{
		}

		private void ReceiveSpawnActorRequest(NetSpawnObjectMessage msg, NetworkConnection conn)
		{
		}

		public void CleanupSpawnedAI()
		{
		}

		private bool AuthenticateRequest(NetworkConnection conn)
		{
			return false;
		}
	}
}
