using UnityEngine;

namespace GB.UI
{
	public class UtilityCalls : MonoBehaviour
	{
		[SerializeField]
		private string _logoutWarning;

		private static bool _switchControllersChangeRequested;

		public static bool WasSwitchControllersChangeRequested => false;

		public void Quit()
		{
		}

		public void PlatformInputOverlay()
		{
		}

		public void LogMainOut(bool warn)
		{
		}

		public void SwitchChangeControllers()
		{
		}
	}
}
