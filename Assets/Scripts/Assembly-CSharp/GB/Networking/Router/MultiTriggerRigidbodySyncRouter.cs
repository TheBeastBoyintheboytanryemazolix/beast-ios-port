using CoreNet.StateSync.Routers;

namespace GB.Networking.Router
{
	public class MultiTriggerRigidbodySyncRouter : RigidbodySyncRouter
	{
		private ushort _triggerSyncs;

		public ushort Network_triggerSyncs
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool GetState(int index)
		{
			return false;
		}

		private void SetTriggerSync(ushort syncing)
		{
		}

		private void UpdateTriggerSync(int i, bool value)
		{
		}

		protected override void Awake()
		{
		}

		protected override void LoadSyncTrigger()
		{
		}

		protected override void OnStartSync()
		{
		}

		protected override void OnStopSync()
		{
		}
	}
}
