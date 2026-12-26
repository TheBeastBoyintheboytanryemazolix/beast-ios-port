using UnityEngine;

namespace GB.Networking.Router
{
	public class EventByteByteRouter : MonoBehaviour
	{
		private EventLogic<byte, byte> _logic;

		public EventLogic<byte, byte> Logic => null;

		public void Trigger(int key, byte value1, byte value2)
		{
		}

		private void Rpc_Trigger(int key, byte value1, byte value2)
		{
		}
	}
}
