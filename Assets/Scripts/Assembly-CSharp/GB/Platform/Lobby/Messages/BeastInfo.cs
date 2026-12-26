using CS.CorePlatform.Utils.Data;
using Costumes;
using Femur;
using GB.UI.Beasts;

namespace GB.Platform.Lobby.Messages
{
	public class BeastInfo : LobbyMessage
	{
		private int _controller;

		private BeastUtils.PlayerState _state;

		private int _team;

		private int _colour;

		private Actor.Voice _voice;

		private CostumeSaveEntry _costume;

		public int ControllerID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public BeastUtils.PlayerState State
		{
			get
			{
				return BeastUtils.PlayerState.InActive;
			}
			set
			{
			}
		}

		public int Team
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Colour
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Actor.Voice Voice
		{
			get
			{
				return Actor.Voice.TUM;
			}
			set
			{
			}
		}

		public CostumeSaveEntry Costume
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public BeastInfo()
		{
		}

		public BeastInfo(BeastInfo copy)
		{
		}

		public void Copy(BeastInfo copy)
		{
		}

		protected override void Serialize(DataWriter writer)
		{
		}

		public override void DeserializeFromLobbyMessage(DataReader reader)
		{
		}
	}
}
