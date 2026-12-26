using CoreNet.Pooling;
using UnityEngine;

public class BoulderTracker : PooledSyncItem
{
	public float despawnHeight;

	public float despawnDistance;

	public float scale;

	private Rigidbody thisRigidbody;

	private ConstantForce thisConstantForce;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void SetBoulderSize(float scale)
	{
	}

	private void Rpc_SetBoulderSize(float scale, Vector3 localScale)
	{
	}

	public override void OnSpawn()
	{
	}

	public void RepoolNow()
	{
	}
}
