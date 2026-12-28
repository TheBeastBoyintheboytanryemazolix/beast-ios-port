using System;
using System.Runtime.CompilerServices;
using Costumes;
using Femur;
using GB.Platform.Lobby.Utils;
using GB.UI.Beasts;

namespace GB.Platform.Lobby
{
	public class OnlinePlayerInfomationCache
	{
		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache, BeastUtils.PlayerState> m_OnStateChange;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache, int> m_OnTeamChange;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache> m_OnCostumeChange;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache> m_OnColourChange;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache, Actor.Voice> m_OnVoiceChange;

		private BeastUtils.PlayerState _state;

		private int _playerID;

		private int _controllerID;

		private int _teamIndex;

		private int _colour;

		private Actor.Voice _voice;

		private CostumeSaveEntry _costumArray;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache, BeastUtils.PlayerState> m_OnStateChange;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache, int> m_OnTeamChange;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache> m_OnCostumeChange;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache> m_OnColourChange;

		[CompilerGenerated]
		private Action<OnlinePlayerInfomationCache, Actor.Voice> m_OnVoiceChange;

		public BeastUtils.PlayerState State => BeastUtils.PlayerState.InActive;

		public int PlayerID => 0;

		public int ControllerID => 0;

		public int TeamIndex => 0;

		public int Colour => 0;

		public Actor.Voice Voice => Actor.Voice.TUM;

		public CostumeSaveEntry CostumArray => null;

		public event Action<OnlinePlayerInfomationCache, BeastUtils.PlayerState> OnStateChange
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

		public event Action<OnlinePlayerInfomationCache, int> OnTeamChange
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

		public event Action<OnlinePlayerInfomationCache> OnCostumeChange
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

		public event Action<OnlinePlayerInfomationCache> OnColourChange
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

		public event Action<OnlinePlayerInfomationCache, Actor.Voice> OnVoiceChange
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

		public void Update(BeastInfo information)
		{
		}

		public void GBAplicarRed(BeastUtils.PlayerState estado, int colour, int team, Actor.Voice voz, CostumeSaveEntry traje, bool trajeCambiado)
		{
		}

		public void Destroy()
		{
		}

		public OnlinePlayerInfomationCache(int playerMaster, int controller)
		{
		}
	}
}
