using UnityEngine;
using UnityEngine.InputSystem;

namespace GB.MobileControls
{
	[DisallowMultipleComponent]
	public class MobileControlsMouseSimulator : MonoBehaviour
	{
		[Tooltip("Usar el puntero del raton como un dedo sobre los controles tactiles (solo en el Editor).")]
		public bool simulateTouchWithMouse;

		[Tooltip("Escribir en la consola cada accion del juego disparada por el mando virtual (Jump, Kick, GrabLeft, Submit...).")]
		public bool logActions;

		private bool _simulating;

		private static bool IsActiveIn(MobileControlsMouseSimulator simulator)
		{
			return false;
		}

		public static bool ForcesControlsInEditor(MobileTouchControls controls)
		{
			return false;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void SetSimulating(bool value)
		{
		}

		private void OnActionChange(object obj, InputActionChange change)
		{
		}
	}
}
