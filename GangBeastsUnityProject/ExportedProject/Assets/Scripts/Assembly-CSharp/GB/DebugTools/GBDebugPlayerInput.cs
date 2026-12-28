using GB.Input;
using GB.NetworkedInput;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GB.DebugTools
{
	public class GBDebugPlayerInput : MonoBehaviour
	{
		private static readonly string[] Buttons;

		public GBDebugCamera viewCamera;

		private GangBeastsInputControls _controls;

		private InputState _state;

		private InputAction[] _actions;

		private bool[] _last;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}
	}
}
