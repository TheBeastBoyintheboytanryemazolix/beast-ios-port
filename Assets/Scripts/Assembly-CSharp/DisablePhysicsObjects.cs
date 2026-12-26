using System.Collections.Generic;
using UnityEngine;

public class DisablePhysicsObjects : MonoBehaviour, ISerializationCallbackReceiver
{
	private Dictionary<GameObject, short> _idsByGameobject;

	private Dictionary<short, GameObject> _gameobjectsById;

	[SerializeField]
	private List<short> _serialisedIds;

	[SerializeField]
	private List<GameObject> _serialisedGameobjects;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void RpcKillPhysicsObject(short id)
	{
	}

	[ContextMenu("Gather Ids")]
	private void GatherIds()
	{
	}
}
