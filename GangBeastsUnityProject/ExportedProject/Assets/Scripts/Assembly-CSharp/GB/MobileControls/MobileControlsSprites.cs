using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GB.MobileControls
{
	public static class MobileControlsSprites
	{
		private static Texture2D _circleTexture;

		private static Texture2D _ringTexture;

		private static Texture2D _roundedTexture;

		private static Sprite _circle;

		private static Sprite _ring;

		private static Sprite _rounded;

		public const int RoundedCorner = 24;

		private const int CircleRingResolution = 256;

		private static readonly Dictionary<int, Sprite> _circleRings;

		private static readonly Dictionary<int, Sprite> _roundedRings;

		public static Texture2D CircleTexture => null;

		public static Texture2D RingTexture => null;

		public static Texture2D RoundedTexture => null;

		public static Sprite Circle => null;

		public static Sprite Ring => null;

		public static Sprite Rounded => null;

		public static Sprite CircleRing(float width, float diameter)
		{
			return null;
		}

		public static Sprite RoundedRing(float width)
		{
			return null;
		}

		public static Image EnsureChildImage(Transform parent, string name, int siblingIndex)
		{
			return null;
		}

		private static Texture2D BuildTexture(int size, Func<float, float, float, float> alphaAt)
		{
			return null;
		}
	}
}
