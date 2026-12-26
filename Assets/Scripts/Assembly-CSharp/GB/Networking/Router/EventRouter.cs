using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.Networking.Router
{
	public class EventRouter : MonoBehaviour
	{
		private Dictionary<int, Action> OnTriggerServer;

		private Dictionary<int, Action> OnTriggerClient;

		public void AddServerTrigger(int key, Action action)
		{
		}

		public void AddClientTrigger(int key, Action action)
		{
		}

		public void RemoveServerTrigger(int key, Action action)
		{
		}

		public void RemoveClientTrigger(int key, Action action)
		{
		}

		public void Trigger(int key)
		{
		}

		private void Rpc_Trigger(int key)
		{
		}
	}
}
