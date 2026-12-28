using GB.Data.Loading;
using UnityEngine;
using UnityEngine.Networking;

namespace GB.Game.Data
{
	[CreateAssetMenu(fileName = "FootballData", menuName = "Gang Beasts/Data/Game/Football Data", order = 1)]
	public class FootballData : ScriptableObject, IDataRegister
	{
		[SerializeField]
		private GameObject _footballObject;

		public GameObject Football => _footballObject;

		public void Register()
		{
			if (_footballObject != null) ClientScene.RegisterPrefab(_footballObject);
		}

		public void Unregister()
		{
			if (_footballObject != null) ClientScene.UnregisterPrefab(_footballObject);
		}
	}
}
