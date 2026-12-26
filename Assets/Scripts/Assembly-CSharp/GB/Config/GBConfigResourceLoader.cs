using UnityEngine;

namespace GB.Config
{
	public class GBConfigResourceLoader : MonoBehaviour
	{
		public static GBConfigData _configData;

		public static GBConfigData ConfigData => null;

		public void Awake()
		{
		}

		private static void LoadData()
		{
		}

		public static string GetVersion()
		{
			return null;
		}
	}
}
