using GB.Data.Loading;
using UnityEngine;

namespace GB.Game.Data
{
	[CreateAssetMenu(fileName = "KingOfTheHillData", menuName = "Gang Beasts/Data/Game/King of the Hill Data", order = 1)]
	public class KingOfTheHillData : ScriptableObject, IDataRegister
	{
		[SerializeField]
		private GameObject _hillObject;

		public GameObject Hill => _hillObject;

		public void Register()
		{
			if (_hillObject != null) NetObjectRegistery.Register(_hillObject);
		}

		public void Unregister()
		{
			if (_hillObject != null) NetObjectRegistery.Unregister(_hillObject);
		}
	}
}
