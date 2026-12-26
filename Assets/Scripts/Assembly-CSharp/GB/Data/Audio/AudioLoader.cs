using System;
using System.Runtime.CompilerServices;

namespace GB.Data.Audio
{
	public static class AudioLoader
	{
		private static AudioDatabase _cachedAudioDatabaseBase;

		private static string AUDIO_DATABASE_FILE;

		[CompilerGenerated]
		private static Action m_OnAudioLoaded;

		public static event Action OnAudioLoaded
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

		public static void Initialise()
		{
		}

		public static AudioDatabaseItem LoadAudio(string key)
		{
			return null;
		}
	}
}
