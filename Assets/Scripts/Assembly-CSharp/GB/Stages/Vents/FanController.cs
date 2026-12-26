using Audio;
using UnityEngine;

namespace GB.Stages.Vents
{
	[RequireComponent(typeof(Animator))]
	public class FanController : MonoBehaviour
	{
		private enum FanState
		{
			NotSpinning = 0,
			Clockwise = 1,
			Anticlockwise = 2
		}

		private const string FAN_START_TRIGGER = "StartSpinning";

		private const string FAN_STOP_TRIGGER = "StopSpinning";

		[SerializeField]
		private Transform audioSourcePlayTransform;

		[SerializeField]
		private AudioClip[] _fanActiveSounds;

		[SerializeField]
		private float _fanActiveVolume;

		[SerializeField]
		private AudioClip[] _fanChangeSounds;

		[SerializeField]
		private float _fanChangeVolume;

		[SerializeField]
		private AudioClip _fanOnOneShot;

		[SerializeField]
		private float _fanOnOneShotVolume;

		[SerializeField]
		private AudioClip _fanOffOneShot;

		[SerializeField]
		private float _fanOffOneShotVolume;

		private AudioController.PooledAudioSource _fanLoopSource;

		[SerializeField]
		private float _gravityMultiplayer;

		[Tooltip("Reference to the effector field tied to the fan animation - affects beasts only")]
		[SerializeField]
		private PushVolume _beastEffectorVolume;

		[SerializeField]
		[Tooltip("The magnitude of force to be applied by the effector field - affects beasts only")]
		private float _beastVolumeThrustMagnitude;

		[Tooltip("Reference to the effector field tied to the fan animation - affects everything but beasts")]
		[SerializeField]
		private PushVolume _nonBeastEffectorVolume;

		[Tooltip("The magnitude of force to be applied by the effector field - affects everything but beasts")]
		[SerializeField]
		private float _nonBeastVolumeThrustMagnitude;

		private Animator _animatorRef;

		private bool _nextSpinClockwise;

		private bool _shouldTriggerFanMove;

		private bool _localTriggeredFanMove;

		private bool _shouldTriggerFanStop;

		private bool _localTriggeredFanStop;

		private float _animationSpeed;

		[SerializeField]
		private float FanSpinTime;

		[SerializeField]
		private float FanWindupTime;

		[SerializeField]
		private float FanDisabledTime;

		[SerializeField]
		private float FanSpinSpeed;

		[SerializeField]
		[Tooltip("How fast the fan should spin while turned off, expressed as a decimal percentage of the main spin speed")]
		private float FanOffLazySpinPercent;

		[SerializeField]
		[Tooltip("At what percentage speed should the force effectors switch off?")]
		private float FanSpeedPercentCutoff;

		private float _animationActiveTimer;

		private FanState _currentFanState;

		private bool _nextSpinCW;

		private bool _needsInitialFlip;

		private bool _stoppedForces;

		private float _flipSoundDelayCounter;

		private bool wasPaused;

		private float FanSpeedTValue;

		public bool Network_shouldTriggerFanMove
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Network_shouldTriggerFanStop
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float Network_animationSpeed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float NetworkFanSpeedTValue
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void OnTriggerMoveSync(bool value)
		{
		}

		private void OnTriggerStopSync(bool value)
		{
		}

		private void OnAnimationSpeedChange(float value)
		{
		}

		private void OnSpeedChanged(float value)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void FixedUpdate()
		{
		}

		public void Rpc_TriggerCWFlip()
		{
		}

		private void CWFlip()
		{
		}

		public void Rpc_TriggerACFlip()
		{
		}

		private void ACFlip()
		{
		}

		public void Rpc_NotifyFanStarted()
		{
		}

		public void Rpc_NotifyFanStopped()
		{
		}

		private void CheckAnimTriggers()
		{
		}

		private void TriggerNextAnimationSegment()
		{
		}

		private void TriggerNextAnimStop()
		{
		}

		private void StartClockwiseAnimation()
		{
		}

		private void StartAnticlockwiseAnimation()
		{
		}

		private void StopAnimation()
		{
		}

		public void ReceiveRotationStopped()
		{
		}

		public void ReceiveRotationStarted()
		{
		}
	}
}
