using System.Collections.Generic;
using UnityEngine;

namespace GB.MobileControls
{
	public class TouchControlElement
	{
		public readonly VirtualStick Stick;

		public readonly TouchActionPad Pad;

		public readonly TouchActionButton Button;

		public readonly FloatingStickZone StickZone;

		public readonly RectTransform Rect;

		public bool IsZone => false;

		public string Id => null;

		public GameObject GameObject => null;

		public string DisplayName => null;

		public float Scale
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Opacity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color Color
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Color ColorXbox
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		private TouchControlElement(Component component)
		{
		}

		public static List<TouchControlElement> Collect(MobileTouchControls controls)
		{
			return null;
		}

		public void ApplyStyle()
		{
		}

		public List<RectTransform> GroupedRects()
		{
			return null;
		}

		private static Color WithAlpha(Color color, float alpha)
		{
			return default;
		}
	}
}
