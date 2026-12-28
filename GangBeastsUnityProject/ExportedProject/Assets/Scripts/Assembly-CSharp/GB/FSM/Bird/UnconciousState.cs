using GB.Game.Critters;

namespace GB.FSM.Bird
{
	public class UnconciousState : BirdFSMState
	{
		private BirdActor actorRef;

		public UnconciousState(BirdFSM stateMachine)
			: base(null, null, BirdFSM.BirdStateID.Sleeping)
		{
		}

		public override void EnterServer()
		{
		}

		public override void FixedUpdateLogicServer()
		{
		}

		public override void ExitServer()
		{
		}

		public override void FixedUpdateLogicClient()
		{
		}
	}
}
