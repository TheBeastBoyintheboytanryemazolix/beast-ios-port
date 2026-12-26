using UnityEngine;

namespace GB.View.Controllers
{
	public class GlobalViewController : ViewController
	{
		private float platformForwardOffset;

		public override Vector3 GetForward()
		{
			return default;
		}

		public override Vector3 GetUIPosition(float forwardOffset = 1.2f)
		{
			return default;
		}

		public override Quaternion GetUIRotation()
		{
			return default;
		}

		protected override void AddEffects()
		{
		}

		protected override void AddGraphicalElement()
		{
		}

		protected override void SetGraphicsLimiters()
		{
		}
	}
}
