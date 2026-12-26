using UnityEngine.Networking;

namespace GB.Networking.Messaging.Messages
{
	public class NetSteamTicket : MessageBase
	{
		private byte[] _ticketData;

		public int TicketSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public byte[] ticket
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public NetSteamTicket()
		{
		}

		public NetSteamTicket(byte[] newTicket)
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
