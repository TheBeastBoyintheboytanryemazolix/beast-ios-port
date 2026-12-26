using System.Collections.Generic;
using CoreNet.StateSync;
using CoreNet.StateSync.Routers;
using UnityEngine;

namespace GB.Networking.Sync
{
	[RequireComponent(typeof(ActorCostume))]
	[RequireComponent(typeof(LazySyncModel))]
	public class CostumeSyncHack : MonoBehaviour
	{
		private List<RigidbodySyncRouter> _Routers;

		public void Awake()
		{
		}

		private void OnCostumeSet()
		{
		}
	}
}
