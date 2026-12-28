using UnityEngine;

namespace Coatsink.Common
{
	public static class OctDirX
	{
		public static float AngleCW(this OctDir to, OctDir from = OctDir.Up, float circumference = 360f)
		{
			return 0f;
		}

		public static OctDir ToSimpleDir(this float angle, float up = 0f, float circumference = 360f)
		{
			return OctDir.Up;
		}

		public static Vector3 ToV3XZ(this OctDir dir)
		{
			return default;
		}

		public static v2i ToV2i(this OctDir dir)
		{
			return default;
		}

		public static OctDir ToSimpleDirXZ(this Vector3 vect)
		{
			return OctDir.Up;
		}

		public static OctDir Negative(this OctDir dir)
		{
			return OctDir.Up;
		}
	}
}
