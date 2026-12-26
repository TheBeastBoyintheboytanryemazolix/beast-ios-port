using System.Runtime.CompilerServices;

namespace CS.CorePlatform.Utils
{
	public static class Requests
	{
		public delegate bool PlatromVoiceConnectionDel(BaseUserInfo userInfo);

		public delegate string PlatromLocaliseDel(string key, string[] parameters);

		[CompilerGenerated]
		private static PlatromVoiceConnectionDel m_VoiceConnectionAttempt;

		[CompilerGenerated]
		private static PlatromLocaliseDel m_TextLocalise;

		public static event PlatromVoiceConnectionDel VoiceConnectionAttempt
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

		public static event PlatromLocaliseDel TextLocalise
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

		public static bool GetVoiceConnectionAttemptResult(BaseUserInfo userInfo)
		{
			return false;
		}

		public static string GetTextLocalise(string key, string[] parameters)
		{
			return null;
		}
	}
}
