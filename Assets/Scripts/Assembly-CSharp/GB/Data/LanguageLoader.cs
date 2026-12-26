using System;
using System.Runtime.CompilerServices;
using GB.Data.Language;

namespace GB.Data
{
	public static class LanguageLoader
	{
		private static LanguageDatabase dataBase;

		private static int _activeLanguage;

		[CompilerGenerated]
		private static Action m_OnLanguageChanged;

		public static int ActiveLanguage
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private static string ActiveKey => null;

		public static int LanguageCount => 0;

		public static event Action OnLanguageChanged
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

		static LanguageLoader()
		{
		}

		public static void Initialise(string languageKeys = "Language")
		{
		}

		private static void LoadLanguage()
		{
		}

		public static string GetLanguageKey(int index)
		{
			return null;
		}

		public static int GetSystemLanguage()
		{
			return 0;
		}
	}
}
