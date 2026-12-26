using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace GB.Data
{
	public static class StringLoader
	{
		private static JSONObject CoreJsonFile;

		private static string _cachedLangauge;

		private const int _maxArgs = 10;

		private static string[] _args;

		private static StringBuilder ms_PlatformStringBuilder;

		private const string SwitchConventionalPostfix = "_SWITCH";

		[CompilerGenerated]
		private static Action m_OnLanguageLoaded;

		public static event Action OnLanguageLoaded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static void Initialise(string languageKey)
		{
		}

		public static string LoadString(string key)
		{
			return null;
		}

		public static string LoadRawString(string key)
		{
			return null;
		}

		private static bool TryLoadStringByPlatform(ref string pulledString, string key)
		{
			return false;
		}
	}
}
