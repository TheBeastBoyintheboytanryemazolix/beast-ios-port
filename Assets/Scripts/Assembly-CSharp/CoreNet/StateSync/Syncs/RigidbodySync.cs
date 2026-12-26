using UnityEngine;

namespace CoreNet.StateSync.Syncs
{
	public class RigidbodySync : TransformSync
	{
		protected bool _sync;

		private Rigidbody _rigidbody;

		[SerializeField]
		private bool _ignoreKinematicChanges;

		private bool testedForRB;

		public bool Syncing => false;

		public Rigidbody RigidbodyTest => null;

		public Vector3 GetScale()
		{
			return default;
		}

		public override void SetSyncing(bool syncing, bool isServer)
		{
		}

		private void ConfigureRigidbody(bool isKinematic)
		{
		}

		protected override void SetPosition(Vector3 position, bool teleport = false)
		{
		}

		protected override void SetRotation(Quaternion rotation, bool teleport = false)
		{
		}
	}
}
