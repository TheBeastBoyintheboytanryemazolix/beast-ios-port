using Bootstrap;
using CS.CorePlatform;

namespace GB.Core.Bootstrappers
{
	public class PlatformBootstrapper : Bootstrapper
	{
		private static BasePlatformManager newplatform;

		public static void ForceStart(bool disable)
		{
		}

		protected override void Bootstrap()
		{
		}

		private static void OnOnlineConnectionLost()
		{
		}

		private static void PS4OnLanguageChanged()
		{
		}

		private static void XboxOnLanguageChanged()
		{
		}

		public static void PauseGame(bool on)
		{
		}

		public static void OnSystemAwaken()
		{
		}
	}
}
