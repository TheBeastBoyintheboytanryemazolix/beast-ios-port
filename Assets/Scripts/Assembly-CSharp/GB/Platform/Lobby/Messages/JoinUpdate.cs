using CS.CorePlatform;
using CS.CorePlatform.Utils.Data;
using CS.Platform.Systems.User;

namespace GB.Platform.Lobby.Messages
{
	public class JoinUpdate : LobbyMessage
	{
		private BaseUserInfo _userInfo;

		private bool[] _allowed;

		private string[] _name;

		private OnlineID[] _id;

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

		public bool[] Allowed
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string[] Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public OnlineID[] ID
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void SetAllowed(int index, bool value)
		{
		}

		public void SetName(int index, string value)
		{
		}

		public void SetID(int index, OnlineID value)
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
