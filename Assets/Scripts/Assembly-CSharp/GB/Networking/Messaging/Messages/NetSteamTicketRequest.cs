using UnityEngine.Networking;

namespace GB.Networking.Messaging.Messages
{
	public class NetSteamTicketRequest : MessageBase
	{
		private ulong _serverID;

		private uint _serverIP;

		private ushort _serverPort;

		private bool _serverSecure;

		public ulong serverID
		{
			get
			{
				return 0uL;
			}
			set
			{
			}
		}

		public uint serverIP
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public ushort serverPort
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool serverSecure
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public NetSteamTicketRequest()
		{
		}

		public NetSteamTicketRequest(ulong ID, uint IP, ushort Port)
		{
		}

		private void SetIP(string IP)
		{
		}

		public override void Serialize(NetworkWriter writer)
		{
		}

		public override void Deserialize(NetworkReader reader)
		{
		}
	}
}
