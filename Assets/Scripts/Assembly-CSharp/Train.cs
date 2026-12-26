using CoreNet.Pooling;
using UnityEngine;

public class Train : PooledSyncItem
{
	private bool _wasPooled;

	private Rigidbody _CachedRigidbody;

	public Vector3 moveAmount;

	private AudioSource trainLoop;

	private void Awake()
	{
	}

	public override void OnSpawn()
	{
	}

	public void Update()
	{
	}

	public void FixedUpdate()
	{
	}

	public void RepoolNow()
	{
	}
}
