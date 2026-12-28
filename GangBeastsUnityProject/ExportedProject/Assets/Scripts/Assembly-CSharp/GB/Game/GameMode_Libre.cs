using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CoreNet.Utils;
using Femur;
using GB.Networking.Objects;

namespace GB.Game
{
	public class GameMode_Libre : GameMode
	{
		[CompilerGenerated]
		private sealed class _003CPreGameCountdown_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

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
			public _003CPreGameCountdown_003Ed__18(int _003C_003E1__state)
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

		public const string ID = "libre";

		private const float TiempoReaparicion = 3f;

		private const float Reintento = 6f;

		private readonly GameModeUtils.RespawnManager _reapariciones;

		private readonly Dictionary<NetBeast, float> _pedidas;

		private float _siguienteRevision;

		public override bool ReloadBetweenRounds => false;

		public override string GetID()
		{
			return null;
		}

		public override bool UseGameTimer()
		{
			return false;
		}

		public override bool IsTimerExpired()
		{
			return false;
		}

		public override bool IsGameValid()
		{
			return false;
		}

		public override bool IsRoundOver()
		{
			return false;
		}

		public override bool IsGameOver()
		{
			return false;
		}

		public override void EndRound()
		{
		}

		public override void Cleanup()
		{
		}

		public override void StartRound()
		{
		}

		[IteratorStateMachine(typeof(_003CPreGameCountdown_003Ed__18))]
		public override IEnumerator PreGameCountdown()
		{
			return null;
		}

		public override List<NetGang> GetRoundWinners()
		{
			return null;
		}

		protected override bool GameWinnerFilter(NetGang gang)
		{
			return false;
		}

		public override void HandleScore()
		{
		}

		public override void SendRoundOverMessage(bool mapComplete)
		{
		}

		public override void OnBeastDeath(NetBeast beast, Actor actor)
		{
		}

		public override void GameModeUpdate()
		{
		}

		private void Pedir(NetBeast beast, float espera)
		{
		}

		private SpawnParams ParametrosReaparicion(NetBeast beast)
		{
			return null;
		}
	}
}
