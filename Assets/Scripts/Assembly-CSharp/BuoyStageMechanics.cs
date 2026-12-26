using CoreNet.StateSync.Syncs;
using UnityEngine;

public class BuoyStageMechanics : MonoBehaviour
{
	[SerializeField]
	private BuoyStageMechanics physicsIce;

	[SerializeField]
	private float centripicalForce;

	[SerializeField]
	private float maxCentripicalSpeed;

	[SerializeField]
	private Transform centerTarget;

	[SerializeField]
	private Transform shark;

	[SerializeField]
	private bool canBreak;

	[SerializeField]
	private float health;

	[SerializeField]
	private GeneralAudioData breakAudioData;

	private Transform thisTransform;

	private Rigidbody thisRigidbody;

	private RigidbodySync sync;

	[HideInInspector]
	public bool hasBroken;

	[HideInInspector]
	public bool sink;

	public ParticleSystem bubbles;

	private const float IceMaxDepenetrationVelocity = 0.5f;

	private const float IceVerticalDamping = 4f;

	private void Start()
	{
	}

	public void Init()
	{
	}

	private void FixedUpdate()
	{
	}

	public void BreakIce()
	{
	}

	public void PlayBreakIceAudio()
	{
	}

	public bool CanBreak()
	{
		return false;
	}

	public bool HasBroken()
	{
		return false;
	}

	public void SetSink(bool isSinking)
	{
	}

	public void SetHasBroken(bool hasBroken)
	{
	}

	private void ResetTag()
	{
	}

	private void OnDisable()
	{
	}
}
