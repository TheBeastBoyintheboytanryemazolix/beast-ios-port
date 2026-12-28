using GB.Game.Critters;

namespace GB.FSM.Bird
{
	public class BirdFSMState : BaseState
	{
		protected BirdFSM birdMachine;

		private BirdFSM.BirdStateID stateID;

		public BirdFSM.BirdStateID GetID()
		{
			return BirdFSM.BirdStateID.Sleeping;
		}

		public BirdFSMState(string name, BirdFSM stateMachine, BirdFSM.BirdStateID thisStateID)
			: base(null, null)
		{
		}

		public override void EnterServer()
		{
		}

		protected static MovementNode CurrentNode(BirdActor actor)
		{
			return null;
		}

		protected void AddTime()
		{
		}
	}
}
