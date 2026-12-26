using CoreNet.StateSync.Routers.Mappings;
using CoreNet.StateSync.Syncs;
using CoreNet.StateSync.Triggers;
using UnityEngine;

namespace CoreNet.StateSync.Routers
{
	public abstract class BaseSyncRouter : MonoBehaviour
	{
		public bool Lazy;

		public GameObject TargetChild;

		[Range(0f, 1f)]
		public float DeltaThreshold;

		private float time;

		private BaseSync _sync;

		private bool syncValid;

		protected BaseSyncTrigger[] _Triggers;

		private float _LastCheck;

		private bool _Lock;

		private bool _Syncing;

		[SerializeField]
		private bool _SyncImmediately;

		private bool _StartSync;

		protected BaseSync _Sync
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public BaseSync SyncTarget => null;

		public bool Syncing => false;

		public bool Network_Syncing
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected virtual void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void UpdateImpl()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		public void LoadLazySync()
		{
		}

		private void InitSync()
		{
		}

		private void LoadSync()
		{
		}

		protected virtual void OnStartSync()
		{
		}

		protected virtual void OnStopSync()
		{
		}

		protected abstract void InitMappings();

		protected abstract BaseSync GetSync();

		protected abstract void UpdateState();

		protected abstract void CalculateMappings();

		protected void TryCalculateMappings()
		{
		}

		protected short CalculateMapping(short syncVar, float current, ref float prev, SyncMapping mapping)
		{
			return 0;
		}

		protected BaseSync GetSyncOfType<T>() where T : BaseSync
		{
			return null;
		}

		private BaseSync GetLazySync<T>() where T : BaseSync
		{
			return null;
		}

		private BaseSync GetPredefinedSync<T>() where T : BaseSync
		{
			return null;
		}

		protected virtual void PostSyncSet(bool syncing)
		{
		}

		private void SetSyncing(bool syncing)
		{
		}

		private void Sync()
		{
		}

		private void SetupServerSync()
		{
		}

		protected virtual void LoadSyncTrigger()
		{
		}

		private bool TimeToCheck()
		{
			return false;
		}

		private bool DeltaOverThreshold(float current, float prev)
		{
			return false;
		}
	}
}
