using System;
using System.Runtime.CompilerServices;
using GB.Data.Images;
using UnityEngine;

namespace GB.Data
{
	public static class ImageLoader
	{
		private static ImageDatabase _cachedImageDatabaseBase;

		private static ImageDatabase _cachedImageDatabaseLang;

		private static int _cachedPlatform;

		private static string _cachedLangauge;

		private static string IMAGE_DATABASE_FILE;

		[CompilerGenerated]
		private static Action m_OnImageLoaded;

		public static event Action OnImageLoaded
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

		public static Texture LoadImage(string key)
		{
			return null;
		}
	}
}
