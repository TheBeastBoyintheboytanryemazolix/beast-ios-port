using UnityEngine;

namespace GB.Misc
{
	public class DontDestroyOnLoad : MonoBehaviour
	{
		private void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}
}
