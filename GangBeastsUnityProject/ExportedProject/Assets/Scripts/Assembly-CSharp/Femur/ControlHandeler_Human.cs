using UnityEngine;

namespace Femur
{
	public class ControlHandeler_Human : ControlHandeler
	{
		private enum Arm
		{
			Left = 0,
			Right = 1
		}

		private IControlHandeler_DriveTarget driveTarget;

		private float driveReleaseDelay;

		private bool prepForRelease;

		private const string BODY_HARMFUL_TAG = "Body (Harmful)";

		private const string BODY_HIGH_PRIORITY = "Body (High Priority)";

		private const string VOICEBOX_NAME = "helper_voiceBox";

		private const string UNTAGGED_TAG = "Untagged";

		private float duckTimer;

		private float headbuttDelay;

		private bool validInput;

		private Transform[] _cachedHeadSubObjects;

		private Transform[] _cachedVoiceBoxHeadSubObjects;

		private const float SIT_DELAY = 0.5f;

		private float idleTimeMod;

		private float sitDelay;

		private float legActionDelay;

		private float legActionTimer;

		private Collider leftKickTarget;

		private Collider rightKickTarget;

		private float leftKickTimer;

		private float rightKickTimer;

		private float armActionDelay;

		private float actionDelay;

		private float armActionTimer;

		private float leftArmActionTimer;

		private float rightArmActionTimer;

		private bool grab;

		private bool punch;

		private ConfigurableJoint grabJoint;

		private Rigidbody grabRigidbody;

		private Transform grabTransform;

		private MovementHandeler.Side side;

		private float punchTimer;

		private float leftPunchTimer;

		private float rightPunchTimer;

		private int time;

		private const float TreparBuffer = 0.35f;

		private const float TreparVentana = 0.7f;

		private const float TreparSubidaMaxima = 0.5f;

		private const float TreparVelocidadCima = 0.8f;

		private const float TreparAsentar = 0.12f;

		private const float TreparAguanteMinimo = 5f;

		private const int TreparSaltosMaximos = 5;

		private const float TreparMasaApoyo = 150f;

		private bool _treparPrevio;

		private float _treparPedido;

		private float _treparVuelo;

		private float _treparEspera;

		private bool _treparLift;

		private int _treparSaltos;

		private Transform[] CachedHeadSubObjects => null;

		private Transform[] CachedVoiceBoxHeadSubObjects => null;

		public override void TreparCheck()
		{
		}

		private void TreparIntentar()
		{
		}

		private bool TreparSaltoNormal()
		{
			return false;
		}

		private void TreparSoltar()
		{
		}

		private void TreparEmpezarVuelo()
		{
		}

		private void TreparEnVuelo(float dt)
		{
		}

		private static bool TreparEsApoyo(Rigidbody rb)
		{
			return false;
		}

		private static bool TreparEsBestia(Rigidbody rb)
		{
			return false;
		}

		public override void ClimbCheck()
		{
		}

		public override void DirectionCheck()
		{
		}

		public override void DriveCheck()
		{
		}

		public override void SetDriveTarget(IControlHandeler_DriveTarget target)
		{
		}

		public override void DuckCheck()
		{
		}

		public override void FallCheck()
		{
		}

		public override void GroundCheck()
		{
		}

		public override void IdleCheck()
		{
		}

		public override void IdleCheckClient()
		{
		}

		public override void JumpRunCheck()
		{
		}

		public override void KickStompCheck()
		{
		}

		public override void LiftCheck()
		{
		}

		public override void PunchGrabCheck()
		{
		}

		private void PunchGrab(Arm arm)
		{
		}

		private bool IsThisArmHeldDown(Arm arm)
		{
			return false;
		}

		private bool IsThisArmJustUp(Arm arm)
		{
			return false;
		}

		private bool IsThisArmJustDown(Arm arm)
		{
			return false;
		}

		public override void ResetVariables()
		{
		}

		public override void ReviveCheck()
		{
		}

		public override void RunCheck()
		{
		}

		public override void SwimCheck()
		{
		}
	}
}
