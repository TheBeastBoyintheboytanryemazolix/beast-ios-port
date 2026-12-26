using CoreNet.StateSync.Routers;
using CoreNet.StateSync.Syncs;

namespace GB.Stages.Train
{
	public class TrackSyncRouter : RigidbodySyncRouter
	{
		private TrackSync _syncTrack;

		private byte _targetSync;

		private TrackSyncState xformStageStorage;

		public byte TargetSync
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public byte Network_targetSync
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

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
