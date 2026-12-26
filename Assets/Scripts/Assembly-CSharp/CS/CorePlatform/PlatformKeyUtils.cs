using CS.Platform.Systems;

namespace CS.CorePlatform
{
	public static class PlatformKeyUtils
	{
		public static PlatformKeys ConvertPlatformIndexToKey(int platformIndex)
		{
			return PlatformKeys.None;
		}

		public static PlatformKeys GetKey(PlatformID platform)
		{
			return PlatformKeys.None;
		}

		public static PlatformID GetID(PlatformKeys platform)
		{
			return PlatformID.UNKNOWN;
		}
	}
}
