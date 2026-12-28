using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Unity.Services.Matchmaker.Models;

namespace Coatsink.UnityServices.Matchmaking
{
	public class MultiplayAllocationService : IDisposable
	{
		public enum AllocationState
		{
			None = 0,
			Starting = 1,
			Started = 2
		}

		[StructLayout((LayoutKind)3)]
		private struct _003CSubscribeAndAwaitMatchmakerAllocation_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MultiplayAllocationService _003C_003E4__this;

			private TaskAwaiter<string> _003C_003Eu__2;

			private TaskAwaiter<MatchmakingResults> _003C_003Eu__3;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct _003CAwaitAllocationID_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			public MultiplayAllocationService _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct _003CGetMatchmakerAllocationPayloadAsync_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<MatchmakingResults> _003C_003Et__builder;

			private TaskAwaiter<MatchmakingResults> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		private string allocationId;

		[CompilerGenerated]
		private Action<MatchmakingResults> m_OnMatchmakingResultsReceived;

		[CompilerGenerated]
		private Action m_OnMatchmakingResultsError;

		public AllocationState State { get; private set; }

		public event Action<MatchmakingResults> OnMatchmakingResultsReceived
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action OnMatchmakingResultsError
		{
			add
			{
			}
			remove
			{
			}
		}

		public void Dispose()
		{
		}

		public void StartMatchmakerPayloadQuery()
		{
		}

		[AsyncStateMachine(typeof(_003CSubscribeAndAwaitMatchmakerAllocation_003Ed__18))]
		private void SubscribeAndAwaitMatchmakerAllocation()
		{
		}

		[AsyncStateMachine(typeof(_003CAwaitAllocationID_003Ed__19))]
		private Task<string> AwaitAllocationID()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetMatchmakerAllocationPayloadAsync_003Ed__20))]
		private Task<MatchmakingResults> GetMatchmakerAllocationPayloadAsync()
		{
			return null;
		}
	}
}
