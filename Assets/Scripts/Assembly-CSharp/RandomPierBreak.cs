using System.Collections.Generic;
using CoreNet.StateSync.Triggers;
using UnityEngine;

[SingularComponent]
public class RandomPierBreak : BaseSyncTrigger
{
	public delegate void OnBreak(RandomPierBreak brokenPier);

	public OnBreak _OnBreak;

	private static HashSet<Rigidbody> excludedWheelParts;

	private bool broken;

	[SerializeField]
	private bool setup;

	private Joint[] thisJoint;

	private Rigidbody thisRigidbody;

	[SerializeField]
	private List<RandomPierBreak> neighbours;

	[SerializeField]
	private List<PierBreakInfluence> influences;

	public bool _beAffectedByBeastsStanding;

	public bool _beAffectedByInfluences;

	public bool _beAffectedByDurationOfMatch;

	public float _baseBreakPotentialMin;

	public float _baseBreakPotentialMax;

	public float timeUntilFullBreakPotential;

	public float timePotentialBreakModifer;

	public float distancePotenrialBreakModifer;

	public float _dwellTimeUntilFullBreakPotentialMin;

	public float _dwellTimeUntilFullBreakPotentialMax;

	public float _dwellTimeLossPerSecond;

	public float _dwellTimeBreakModifer;

	public AudioClip[] _pierCreakAudioClips;

	public float _pierCreakAudioStartThreshold;

	public float _pierCreakAudioResetThreshold;

	public float _pierCreakAudioPitchMin;

	public float _pierCreakAudioPitchMax;

	public float _pierCreakAudioVolume;

	public AudioClip[] _pierBreakAudioClips;

	public float _pierBreakAudioPitchMin;

	public float _pierBreakAudioPitchMax;

	public float _pierBreakAudioVolume;

	public float _pierBreakDelay;

	private bool _pierCreakAudioPlayed;

	[SerializeField]
	private float _maxDwellTime;

	[SerializeField]
	private float _currentDwellTime;

	[SerializeField]
	private float _currentBasePotential;

	private bool _isBeingStoodOn;

	private float _checkPeriodInSeconds;

	private float _lastCheckTime;

	private int _beastsStoodOn;

	private int _fallenNeighbours;

	private Vector3 averageLocalPosition;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void CheckAudio(float potential)
	{
	}

	private void LateUpdate()
	{
	}

	private void OnNeighbourFallen(RandomPierBreak neighbour)
	{
	}

	private void TryBreak(float chance)
	{
	}

	[ContextMenu("Break")]
	private void Break()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}

	private void OnCollisionExit(Collision collision)
	{
	}

	private bool StoodOn(Collision collision)
	{
		return false;
	}

	[ContextMenu("Gather Neighbours")]
	private void GatherNeighbours()
	{
	}

	private Vector3 GatherAveragePosition()
	{
		return default;
	}

	public float CalculateInfluence(bool isPlaying = true)
	{
		return 0f;
	}
}
