using UnityEngine;

namespace GB.Networking.Router
{
	public class ColourEventRouter : MonoBehaviour
	{
		private EventLogic<Color> _logic;

		public EventLogic<Color> Logic => null;

		public void Trigger(int key, Color value)
		{
		}

		private void Rpc_Trigger(int key, Color value)
		{
		}
	}
}
