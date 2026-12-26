using System.Collections.Generic;
using CoreNet.Pooling;
using UnityEngine;

public class MeatPaste : PooledSyncItem
{
	private struct MeatPasteCached
	{
		public Rigidbody rb;

		public PhysicAudioEmitter audioEmitter;

		public Vector3 rbStartPos;

		public GrabEvent grabEvents;
	}

	private MeatPasteCached[] cachedRigidbodies;

	private List<Joint> _joints;

	private void Awake()
	{
	}

	public override void OnSpawn()
	{
	}

	public void RepoolNow()
	{
	}
}
