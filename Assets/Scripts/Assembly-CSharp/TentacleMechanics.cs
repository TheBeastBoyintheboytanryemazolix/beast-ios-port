using UnityEngine;

public class TentacleMechanics : MonoBehaviour
{
	public TentacleController[] tentacles;

	public float minStartDelay;

	public float maxStartDelay;

	public float roundTime;

	public Vector3 disabledPosition;

	public Vector3 idlePosition;

	public Vector3 attackPosition;

	public Vector3 retretePosition;

	public float startingIdleTime;

	public float startingAttackTime;

	[Range(0f, 100f)]
	public float startingTargetedAttackChance;

	public float startingMaxVelocity;

	public float maxVelocityStep;

	public float startingMaxAngularVelocity;

	public float maxAngularVelocityStep;

	[HideInInspector]
	public int maxActiveTentacles;

	[HideInInspector]
	public float aggressionScale;

	private float stageTimer;

	private float[] tentacleTimes;

	private bool[] tentacleTriggers;

	private float step;

	private TentacleController tmpTentacle;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
