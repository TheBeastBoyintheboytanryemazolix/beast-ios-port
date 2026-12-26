using CoreNet.Components;
using CoreNet.Messaging.Messages;
using GB.Networking.Messaging.Messages;
using UnityEngine.Networking;

namespace GB.Networking.Components.Client
{
	internal class GBClientSteam : NetComponent
	{
		private new void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnTicketRequest(NetSteamTicketRequest message, NetworkConnection conn)
		{
		}

		private void OnExit(NetNullMessage message, NetworkConnection conn)
		{
		}
	}
}
