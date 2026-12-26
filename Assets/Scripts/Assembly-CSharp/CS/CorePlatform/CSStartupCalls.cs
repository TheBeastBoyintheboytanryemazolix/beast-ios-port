using System.Collections.Generic;
using System.IO;
using CS.Platform;
using CS.Platform.Systems;
using CS.Platform.Utils;

namespace CS.CorePlatform
{
	public static class CSStartupCalls
	{
		private static IPlatformCore _core;

		public static Debug.Level DebugLevel;

		public static string[] ConnectionChannels;

		private static Dictionary<string, int> connectionPorts;

		private static Dictionary<string, bool> connectionTypes;

		private static StreamWriter _debugstringFile;

		public static TaskResult<bool> Initialize()
		{
			return null;
		}

		private static IPlatformCore SetupNone(out TaskResult<bool> task)
		{
			task = null;
			return null;
		}

		private static void CheckError(Debug.Level arg1, string arg2)
		{
		}

		public static void Destroy()
		{
		}
	}
}
