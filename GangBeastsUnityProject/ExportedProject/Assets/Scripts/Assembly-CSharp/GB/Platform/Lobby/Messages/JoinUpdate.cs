using CS.CorePlatform;
using CS.CorePlatform.Utils.Data;
using Coatsink.Platform.Systems.User;
using GB.Platform.Lobby.Utils;

namespace GB.Platform.Lobby.Messages
{
	public class JoinUpdate : LobbyMessage
	{
		private ConnectionState _state;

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

		public void SetSize(int size)
		{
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
