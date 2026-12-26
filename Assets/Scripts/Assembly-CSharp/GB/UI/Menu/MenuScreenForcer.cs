using System.Collections.Generic;
using UnityEngine;

namespace GB.UI.Menu
{
	public class MenuScreenForcer : MonoBehaviour
	{
		[SerializeField]
		private MenuController _menuController;

		[Tooltip("Screen shown when entitlement fails")]
		[SerializeField]
		private BaseMenuScreen _failedEntitlement;

		[Tooltip("Startup splash/ loading screen")]
		[SerializeField]
		private BaseMenuScreen _startupScreen;

		[Tooltip("Screen with the main settings")]
		[SerializeField]
		private BaseMenuScreen _mainScreen;

		[Tooltip("Screen with the online menu controller on")]
		[SerializeField]
		private BaseMenuScreen _lobbyScreen;

		[SerializeField]
		[Tooltip("The online menu controller")]
		private OnlineMenuController _lobbyMenu;

		[SerializeField]
		[Tooltip("Screen with the wireless menu controller on")]
		private BaseMenuScreen _wirelessLobbyScreen;

		[Tooltip("The wireless menu controller")]
		[SerializeField]
		private WirelessMenuController _wirelessLobbyMenu;

		[SerializeField]
		[Tooltip("Screen for chekcing has online needs")]
		private BaseMenuScreen _onlineChecking;

		[SerializeField]
		[Tooltip("Screen for creating an online lobby")]
		private BaseMenuScreen _onlineCreate;

		[SerializeField]
		[Tooltip("Screen for joining an online lobby")]
		private BaseMenuScreen _onlineJoining;

		[SerializeField]
		[Tooltip("Screen for leaving an online lobby")]
		private BaseMenuScreen _onlineLeaving;

		[SerializeField]
		[Tooltip("Screen for demo game")]
		private BaseMenuScreen _demo;

		[Tooltip("Menu stack for local play returning")]
		[SerializeField]
		private List<BaseMenuScreen> _localReturn;

		[Tooltip("Menu stack for demo local play returning")]
		[SerializeField]
		private List<BaseMenuScreen> _demoReturn;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private bool IsWirelessGame()
		{
			return false;
		}

		private void OnOnlineCheckStarted(int obj)
		{
		}

		private void OnLobbyCreatingEvent()
		{
		}

		private void OnLobbyJoining()
		{
		}

		private void OnJoined()
		{
		}

		private void OnLobbyLeaving()
		{
		}

		private void OnLobbyLeft()
		{
		}

		private void OnEntitlementChangedEvent(bool effect)
		{
		}

		private void Start()
		{
		}
	}
}
