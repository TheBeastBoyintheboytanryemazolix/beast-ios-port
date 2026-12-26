using UnityEngine;

namespace GB.UI
{
	public class UtilityCalls : MonoBehaviour
	{
		private static bool _switchControllersChangeRequested;

		[SerializeField]
		private string _logoutWarning;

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
