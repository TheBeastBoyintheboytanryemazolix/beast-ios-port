using Femur;
using GB.Networking.Utils.Spawn;
using UnityEngine;
using UnityEngine.Serialization;

public class Football : MonoBehaviour
{
	private Transform targetTransform;

	private Transform thisTransform;

	private Rigidbody thisRigidbody;

	private MeshRenderer thisRenderer;

	private Vector3 cachedScale;

	public Collider thisCollider;

	private Actor actor;

	[FormerlySerializedAs("particleSystem")]
	public ParticleSystem ballParticleSystem;

	public AudioClip[] popClip;

	public AudioClip[] raspClip;

	private bool popped;

	private InteractableObject interactableObject;

	private GBSpawnPoint spawnPoint;

	private bool kick;

	private bool head;

	private float power;

	private float resetDelay;

	private Vector3 lastDirection;

	private float verticalForceDamperTimer;

	public CMTargetObject CameraHelperTarget;

	private Vector3 _CamResetVelocity;

	private bool _ResetCamera;

	public bool HasPopped => false;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	public void SetSpawnPoint(GBSpawnPoint spawn)
	{
	}

	private void OnTriggerStay(Collider collider)
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	public void PopBall()
	{
	}

	public void FocusOnResetPosition()
	{
	}

	public void InitCameraTracking()
	{
	}

	public void DisableCameraTracking()
	{
	}

	public void EnableCameraTracking()
	{
	}

	public void ResetBall(bool overtime)
	{
	}

	private void RpcSetBallColor(bool overtime)
	{
	}

	private void RpcOnBallPopped()
	{
	}

	private void RpcOnResetBall()
	{
	}
}
