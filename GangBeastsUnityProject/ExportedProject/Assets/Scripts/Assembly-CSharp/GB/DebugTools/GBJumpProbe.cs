using System.Text;
using Femur;
using UnityEngine;

namespace GB.DebugTools
{
	[DefaultExecutionOrder(-2000)]
	public class GBJumpProbe : MonoBehaviour
	{
		public bool forward;

		public int walkSteps;

		public int holdSteps;

		public int recordSteps;

		private Actor _actor;

		private int _step;

		private int _jumpStep;

		private Vector3 _startHips;

		private Vector3 _startCom;

		private Vector3 _takeoffCom;

		private float _walkSpeed;

		private float _maxRise;

		private float _maxComRise;

		private float _maxUpVel;

		private float _maxHorizVel;

		private readonly StringBuilder _states;

		private Actor.ActorState _lastState;

		private int _landStep;

		private void Start()
		{
		}

		private Vector3 CenterOfMass()
		{
			return default;
		}

		private void FixedUpdate()
		{
		}
	}
}
