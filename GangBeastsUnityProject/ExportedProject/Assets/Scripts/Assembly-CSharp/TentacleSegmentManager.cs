using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class TentacleSegmentManager : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct _003CEnableSegmentManager_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public TentacleSegmentManager _003C_003E4__this;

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

	private const int k_TentacleControllersPerAlloc = 10;

	public List<TentacleController> m_TentacleControllers;

	private bool m_segmentMaangerAllowUpdates;

	private bool oddPass;

	private const int k_TentacleSegmentPreAllocation = 170;

	private List<TentacleSegment> m_TentacleSegments;

	public static TentacleSegmentManager Instance { get; private set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void GameStarted()
	{
	}

	private void EnableSegmentManager()
	{
	}

	private void AllowUpdates()
	{
	}

	private void FixedUpdate()
	{
	}

	public void AddTentacleController(TentacleController controller)
	{
	}

	public void RemoveTentacleController(TentacleController controller)
	{
	}

	public void AddTentacleSegment(TentacleSegment tentacleSegment)
	{
	}

	public void RemoveTentacleSegment(TentacleSegment tentacleSegment)
	{
	}
}
