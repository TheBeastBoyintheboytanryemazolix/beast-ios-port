using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace GB.Data.Localisation
{
	public static class GBExtraStrings
	{
		private static readonly string[] Locales;

		private static readonly Dictionary<string, string[]> Texts;

		private static readonly Dictionary<string, string> Keys;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Init()
		{
		}

		private static void OnLocaleChanged(Locale locale)
		{
		}

		private static void InjectInto(Locale locale)
		{
		}

		public static void Inject(StringTable table)
		{
		}

		public static string Get(string key, Locale locale)
		{
			return null;
		}

		private static int LocaleIndex(string code)
		{
			return 0;
		}
	}
}
