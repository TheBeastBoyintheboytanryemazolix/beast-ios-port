using UnityEngine;

public class Truck : MonoBehaviour
{
	private Transform thisTransform;

	private Rigidbody thisRigidbody;

	public float force;

	public Vector3 min;

	public Vector3 max;

	public bool outOfBounds;

	private Vector3 direction;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	public void NewDirection()
	{
	}

	public void AlignToVector(Rigidbody part, Vector3 alignmentVector, Vector3 targetVector, float stability, float speed)
	{
	}
}
