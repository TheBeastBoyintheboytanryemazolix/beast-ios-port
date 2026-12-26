using CoreNet.StateSync.Syncs;
using UnityEngine;

namespace CoreNet.StateSync.Routers
{
	public class ParentedRigidbodySyncRouter : RigidbodySyncRouter
	{
		public Transform parent;

		protected override BaseSync GetSync()
		{
			return null;
		}

		protected override void CalculateMappings()
		{
		}

		protected override void UpdateState()
		{
		}
	}
}
