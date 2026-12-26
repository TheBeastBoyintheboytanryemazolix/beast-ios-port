using CoreNet.StateSync.Syncs;
using UnityEngine;

namespace CoreNet.StateSync.Routers
{
	public class InverseTransformSyncRouter : TransformSyncRouter
	{
		private string RelativeTransformName;

		public Transform _RelativeTransform;

		protected override BaseSync GetSync()
		{
			return null;
		}

		protected override void CalculatePositionMappings(Vector3 position)
		{
		}

		protected override Vector3 GetRecontructedPosition()
		{
			return default;
		}
	}
}
