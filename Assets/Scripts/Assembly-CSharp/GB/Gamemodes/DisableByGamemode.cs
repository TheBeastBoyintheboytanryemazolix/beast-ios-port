using UnityEngine;

namespace GB.Gamemodes
{
	public class DisableByGamemode : MonoBehaviour
	{
		[SerializeField]
		public GameModeEnum ActiveModes;

		private bool _activeState;

		public void Start()
		{
		}

		private void OnEnable()
		{
		}
	}
}
