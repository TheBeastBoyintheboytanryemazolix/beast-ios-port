using System.Collections.Generic;
using UnityEngine;

public class AutoJointV2 : MonoBehaviour
{
	public float searchRadius;

	private bool goodState;

	private static Color _greenColor;

	private static Color _redColor;

	private static List<GameObject> _collidersRigidbody;

	public List<GameObject> FindRigidbodyNear()
	{
		return null;
	}

	private void OnValidate()
	{
	}

	private void OnDrawGizmos()
	{
	}
}
