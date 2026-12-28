using UnityEngine;

namespace Femur
{
	public static class GBMovementTuning
	{
		private static GBMovementTuningAsset _asset;

		private static bool _searched;

		public static GBMovementTuningAsset Asset => null;

		public static float JumpImpulse => 0f;

		public static float JumpAirControl => 0f;

		public static float GrabReachForce => 0f;

		public static float GrabReachSmoothing => 0f;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
		}
	}
}
