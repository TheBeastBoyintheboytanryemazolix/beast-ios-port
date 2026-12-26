using CS.CorePlatform;
using CS.CorePlatform.Utils.Data;
using CS.Platform.Systems.User;

namespace GB.Platform.Lobby.Messages
{
	public class JoinRequest : LobbyMessage
	{
		private BaseUserInfo _userInfo;

		private int _controllerID;

		private bool _allowed;

		private string _name;

		private string _info;

		private OnlineID _id;

		public BaseUserInfo UserInfo
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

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

		public bool Allowed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Info
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public OnlineID ID
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		protected override void Serialize(DataWriter writer)
		{
		}

		public override void DeserializeFromLobbyMessage(DataReader reader)
		{
		}
	}
}
