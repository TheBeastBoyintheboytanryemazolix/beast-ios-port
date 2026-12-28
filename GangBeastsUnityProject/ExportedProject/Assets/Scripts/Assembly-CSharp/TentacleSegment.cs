using UnityEngine;

public class TentacleSegment : MonoBehaviour
{
	public Rigidbody thisRigidbody;

	public Collider thisCollider;

	[HideInInspector]
	public ConfigurableJoint joint;

	public bool hasGrip;

	public float stateTimer;

	public TentacleController controller;

	public bool rootSegment;

	public bool tipSegment;

	public bool showDebugLines;

	private Vector3 direction;

	private Vector3 newDirection;

	private float wiggleTimer;

	internal Vector3 rootTargetPos;

	internal float moveSpeedModifier;

	internal TentacleControllerState state;

	internal TentacleControllerState lastState;

	public float upForce;

	internal Vector3 boundsOffset;

	internal float currentForce;

	internal float currentVelocity;

	internal float smoothTime;

	private int tentacleLayer;

	private int railingLayer;

	private int actorLayer;

	internal Rigidbody grabbedRigidBody;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	public void OnStateChanged(TentacleControllerState newState)
	{
	}

	internal static void ApplyStateTarget(TentacleSegment segment, TentacleController owner, TentacleControllerState newState)
	{
	}

	public void FixedUpdateImpl(Vector3 rootMovement)
	{
	}

	public Vector3 GetRootSegmentMovement()
	{
		return default;
	}

	public float RootToTarget()
	{
		return 0f;
	}

	public void Shrug(Vector3 shrugDirection)
	{
	}

	private void SegmentUpdate(Vector3 rigidbodyPosition)
	{
	}

	private void Idle(Vector3 rigidBodyPosition)
	{
	}

	private void AttackTarget()
	{
	}

	private void AttackEnviroment()
	{
	}

	private void Flail()
	{
	}

	private void PushTowards(Vector3 target, float force, Color debugColor)
	{
	}

	private void Retreat()
	{
	}

	public void ReleaseGrip()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnCollisionEnter(Collision other)
	{
	}

	private void OnJointBreak()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}
}
