using CoreNet.StateSync.Syncs;

namespace CoreNet.StateSync.Routers
{
	public class RigidbodySyncRouter : TransformSyncRouter
	{
		protected RigidbodySync _rigidSync;

		protected override BaseSync GetSync()
		{
			return null;
		}

		protected override void CalculateMappings()
		{
		}
	}
}
