using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CS.CorePlatform;
using Femur;
using GB.Platform.Lobby.Messages;
using GB.UI.Beasts;

namespace GB.Platform.Lobby
{
	public class OnlineBeastSetupTracker : LobbyPart
	{
		private List<OnlinePlayerInfomationCache> _activeBeasts;

		private LobbyMessage _costumeRequest;

		private Dictionary<BaseUserInfo, OnlinePlayerInfomationCache[]> _lobbyBeasts;

		[CompilerGenerated]
		private static Action<OnlinePlayerInfomationCache, BeastUtils.PlayerState> m_OnStateChange;

		[CompilerGenerated]
		private static Action<OnlinePlayerInfomationCache, int> m_OnTeamChange;

		[CompilerGenerated]
		private static Action<OnlinePlayerInfomationCache> m_OnCostumeChange;

		[CompilerGenerated]
		private static Action<OnlinePlayerInfomationCache> m_OnColourChange;

		[CompilerGenerated]
		private static Action<OnlinePlayerInfomationCache, Actor.Voice> m_OnVoiceChange;

		public int TotalActiveBeasts => 0;

		public static event Action<OnlinePlayerInfomationCache, BeastUtils.PlayerState> OnStateChange
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<OnlinePlayerInfomationCache, int> OnTeamChange
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<OnlinePlayerInfomationCache> OnCostumeChange
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<OnlinePlayerInfomationCache> OnColourChange
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<OnlinePlayerInfomationCache, Actor.Voice> OnVoiceChange
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public OnlinePlayerInfomationCache GetActiveBeast(int index)
		{
			return null;
		}

		public OnlinePlayerInfomationCache GetPlayerInfo(int playerID)
		{
			return null;
		}

		public OnlinePlayerInfomationCache GetPlayerInfo(BaseUserInfo userInfo, int controllerID)
		{
			return null;
		}

		public BaseUserInfo GetPlatformUserInfo(int playerID)
		{
			return default;
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public override void ClearData()
		{
		}

		private void OnPlayerJoined(BaseUserInfo user, int playerID)
		{
		}

		private void OnPlayerLeft(BaseUserInfo user)
		{
		}

		private void OnBeastCostumeRecieved(BaseUserInfo user, BeastInfo message)
		{
		}

		private void OnlineBeastSetupTracker_OnVoiceChange(OnlinePlayerInfomationCache arg1, Actor.Voice arg2)
		{
		}

		private void OnlineBeastSetupTracker_OnTeamChange(OnlinePlayerInfomationCache arg1, int arg2)
		{
		}

		private void OnlineBeastSetupTracker_OnStateChange(OnlinePlayerInfomationCache arg1, BeastUtils.PlayerState arg2)
		{
		}

		private void OnlineBeastSetupTracker_OnCostumeChange(OnlinePlayerInfomationCache obj)
		{
		}

		private void OnlineBeastSetupTracker_OnColourChange(OnlinePlayerInfomationCache obj)
		{
		}

		public override void DrawInspector()
		{
		}
	}
}
