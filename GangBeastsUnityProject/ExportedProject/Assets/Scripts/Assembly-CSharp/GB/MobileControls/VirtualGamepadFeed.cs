using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GB.MobileControls
{
	public static class VirtualGamepadFeed
	{
		public const string DeviceName = "MobileVirtualGamepad";

		private static Gamepad _device;

		private static GamepadState _state;

		private static bool _dirty;

		public static Gamepad Device => null;

		public static bool IsReady => false;

		public static bool EnsureDevice()
		{
			return false;
		}

		public static void RemoveDevice()
		{
		}

		public static void SetStick(Vector2 value)
		{
		}

		public static void SetButton(GamepadButton button, bool pressed)
		{
		}

		public static void Flush()
		{
		}

		public static void ReleaseAll()
		{
		}
	}
}
