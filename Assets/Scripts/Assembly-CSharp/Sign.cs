using CoreNet.Pooling;
using UnityEngine;

public class Sign : PooledSyncItem
{
	public Vector3 StartPos;

	public Vector3 EndPos;

	public float Speed;

	public GameObject[] Boards;

	private Rigidbody _CachedRigidbody;

	private void Start()
	{
	}

	private void OnLevelReset()
	{
	}

	public override void OnSpawn()
	{
	}

	private void FixedUpdate()
	{
	}

	private void RandomizeBoards()
	{
	}

	private void SetActiveBoards(int index)
	{
	}

	private void Rpc_SetActiveBoards(int index)
	{
	}
}
