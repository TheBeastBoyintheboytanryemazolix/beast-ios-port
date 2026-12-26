using UnityEngine;

public class WheelAmbientAudio : MonoBehaviour
{
	private float _lastUpdate;

	private float _currentWheelSpeed;

	private float _targetWheelSpeed;

	[SerializeField]
	private AudioClip _wheelAxelAmbientAudioClip;

	[SerializeField]
	private float _wheelAxelAmbientAudioMaxPitchMaxSpeed;

	[SerializeField]
	private AnimationCurve _wheelPitchCurve;

	[SerializeField]
	private ParticleSystem[] _particles;

	[SerializeField]
	private WheelRotator _wheelRotator;

	private AudioSource _playingAudioSource;

	public float WheelSpeed
	{
		get
		{
			return 0f;
		}
		private set
		{
		}
	}

	public float Network_targetWheelSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private float GetWheelSpeed()
	{
		return 0f;
	}

	private void OnEsclation()
	{
	}

	private void RpcOnEsclation()
	{
	}
}
