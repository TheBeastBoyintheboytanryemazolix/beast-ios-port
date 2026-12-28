using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.MobileControls
{
	[Serializable]
	public class TouchControlsLayout
	{
		[Serializable]
		public class Element
		{
			public string id;

			public Vector2 position;

			public float scale;

			public float opacity;

			public Color color;

			public Color colorXbox;

			public bool hidden;
		}

		public const string PrefsKey = "GB.MobileControls.Layout.v1";

		public const float MinScale = 0.4f;

		public const float MaxScale = 2.5f;

		public const float MinOpacity = 0.1f;

		public const float MinGlobalOpacity = 0.2f;

		public int version;

		public float globalOpacity;

		public bool useSafeArea;

		public bool triggerZones;

		public bool floatingStick;

		public int zoneFeedback;

		public int style;

		public bool slideButtonsOff;

		public bool simplified;

		public bool runByArea;

		public List<Element> elements;

		public Element Find(string id)
		{
			return null;
		}

		public TouchControlsLayout Clone()
		{
			return null;
		}

		public static TouchControlsLayout Load()
		{
			return null;
		}

		public void Save()
		{
		}

		public static void DeleteSaved()
		{
		}

		public static TouchControlsLayout Capture(MobileTouchControls controls)
		{
			return null;
		}

		public void ApplyTo(MobileTouchControls controls, bool showHidden)
		{
		}
	}
}
