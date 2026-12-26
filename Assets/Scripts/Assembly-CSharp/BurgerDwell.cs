using Audio;
using UnityEngine;

public class BurgerDwell : MonoBehaviour
{
	[SerializeField]
	private float _dwellTimeUntilCollapseMin;

	[SerializeField]
	private float _dwellTimeUntilCollapseMax;

	[SerializeField]
	private Joint[] _joints;

	[SerializeField]
	private AudioClip[] _creakingAudioClips;

	[SerializeField]
	private float _percentageBerforeStartCreaking;

	[SerializeField]
	private AnimationCurve _creakingCurve;

	[SerializeField]
	private AudioClip _snapAudioClip;

	private int m_beastsInside;

	private bool _broken;

	private float _percentage;

	private float _currentDwellTime;

	private float _maxDwellTime;

	private int _lastClipIndex;

	private AudioController.PooledAudioSource _creakingAudioSource;

	private const string _actorTag = "Actor";

	private int _beastsInside
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Networkm_beastsInside
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool Network_broken
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float Network_percentage
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}

	private void Break()
	{
	}

	private AudioClip GetClip()
	{
		return null;
	}

	private void Update()
	{
	}

	private void OnCreakingFinished()
	{
	}
}
