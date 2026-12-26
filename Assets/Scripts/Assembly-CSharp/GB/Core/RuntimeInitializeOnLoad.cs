using UnityEngine;

namespace GB.Core
{
	public class RuntimeInitializeOnLoad : MonoBehaviour
	{
		public const string GLOBAL_NAME = "Global";

		public const string GLOBAL_PATH = "Core/Global";

		private static GameObject _Global;
	}
}
