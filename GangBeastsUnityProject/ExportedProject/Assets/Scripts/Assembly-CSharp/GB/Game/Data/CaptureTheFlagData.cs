using GB.Data.Loading;
using UnityEngine;
using UnityEngine.Networking;

namespace GB.Game.Data
{
	[CreateAssetMenu(fileName = "CaptureTheFlagData", menuName = "Gang Beasts/Data/Game/Capture The Flag Data", order = 1)]
	public class CaptureTheFlagData : ScriptableObject, IDataRegister
	{
		[SerializeField]
		private GameObject _flagObject;

		[SerializeField]
		private int _flagCount;

		public GameObject Flag => _flagObject;

		public int FlagCount => _flagCount;

		public void Register()
		{
			if (_flagObject != null) ClientScene.RegisterPrefab(_flagObject);
		}

		public void Unregister()
		{
			if (_flagObject != null) ClientScene.UnregisterPrefab(_flagObject);
		}
	}
}
