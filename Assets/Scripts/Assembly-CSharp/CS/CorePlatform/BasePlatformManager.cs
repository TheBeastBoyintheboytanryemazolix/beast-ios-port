using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CS.CorePlatform.Server;
using CS.CorePlatform.Utils.Data;
using CS.Platform.Systems.Online;
using CS.Platform.Systems.User;
using UnityEngine;

namespace CS.CorePlatform
{
	public abstract class BasePlatformManager : MonoBehaviour
	{
		protected object _lockSend;

		protected static BasePlatformManager _Instance;

		private static bool _Initialized;

		protected static bool _InitializedPlatformAPI;

		private static bool _gameSetup;

		private static bool _running2D;

		private List<string> _blockers;

		private Action _blockerFreeCall;

		protected static object _entitlementLock;

		protected static bool _entitlementChecked;

		protected static bool _userIsEntitled;

		[CompilerGenerated]
		private Action m__CallNextUpdate;

		[CompilerGenerated]
		private Action m__CallThisUpdate;

		[CompilerGenerated]
		private Action m_OnPreGameStart;

		public PlatformKeys Key => PlatformKeys.None;

		public static BasePlatformManager Instance { get { return _Instance; } protected set { _Instance = value; } }

		public static bool Initialized { get { return _Initialized; } protected set { _Initialized = value; } }

		public static bool GameSetup => _gameSetup;

		public static bool IsRunning2D { get { return _running2D; } set { _running2D = value; } }

		public bool IsLoadBlocked => _blockers != null && _blockers.Count > 0;

		public virtual int MainUserID => 0;

		public static bool EntitlementChecked => _entitlementChecked;

		public static bool HasEntitlement => _userIsEntitled;

		public virtual bool StorageDisabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public virtual bool IsLocalSaving => false;

		public virtual bool IsLocalLoading => false;

		public virtual OnlineID GetUserID => default;

		public virtual bool DynamicUsers => false;

		public virtual ILobbyID CurrentLobbyID => null;

		public virtual bool IsInLobby => false;

		public virtual bool IsLobbyHost => false;

		public virtual bool IsJoiningLobby => false;

		public virtual int TotalInLobby => 0;

		public virtual bool HasLobbyInvite => false;

		public virtual string LobbyInviteHostName => null;

		public virtual bool VoiceEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public virtual float DefaultVoiceVolume
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual bool DefaultVoiceMute
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public virtual bool MainUserSignedIn => false;

		public virtual int MaxLocalPlayers => 0;

		public virtual bool GUIActive => false;

		public virtual bool IsOnlineAllowed => false;

		public virtual int MainController => 0;

		public virtual BaseUserInfo[] FriendsList => null;

		private event Action _CallNextUpdate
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

		private event Action _CallThisUpdate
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

		public event Action OnPreGameStart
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

		public void AddToNextUpdate(Action doThisNextUpdate) { if (doThisNextUpdate != null) m__CallNextUpdate += doThisNextUpdate; }

		public static void StartGame() { _gameSetup = true; if (_Instance != null) _Instance.m_OnPreGameStart?.Invoke(); }

		public static void StopGame() { _gameSetup = false; }

		public void AddBlocker(string key) { if (string.IsNullOrEmpty(key)) return; if (_blockers == null) _blockers = new List<string>(); if (!_blockers.Contains(key)) _blockers.Add(key); }

		public void RemoveBlocker(string key) { if (_blockers == null || string.IsNullOrEmpty(key)) return; _blockers.Remove(key); if (_blockers.Count == 0) RecheckBlockComplete(); }

		private void RecheckBlockComplete() { if (_blockers == null || _blockers.Count == 0) { Action callback = _blockerFreeCall; _blockerFreeCall = null; callback?.Invoke(); } }

		public abstract PlatformKeys GetKey();

		public abstract BaseUserInfo GetUserBaseInfo();

		public BasePlatformManager() { _lockSend = new object(); _entitlementLock = new object(); _blockers = new List<string>(); }

		public virtual void Shutdown()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnDestroy() { if (_Instance == this) _Instance = null; _Initialized = false; }

		public virtual void PlatformUpdate()
		{
		}

		public void Update()
		{
		}

		public void FailEntitlement() { lock (_entitlementLock ?? (_entitlementLock = new object())) { _entitlementChecked = true; _userIsEntitled = false; } }

		public void PassEntitlement() { lock (_entitlementLock ?? (_entitlementLock = new object())) { _entitlementChecked = true; _userIsEntitled = true; } }

		public virtual string[] Loaded()
		{
			return null;
		}

		public virtual int Loaded(string file)
		{
			return 0;
		}

		public virtual int Load(string file, ref byte[] data, bool copy = false, bool safe = true)
		{
			return 0;
		}

		public virtual int Load(string file, ref string data, bool safe = true)
		{
			return 0;
		}

		public virtual bool Save(string file, byte[] data, int size, bool copy = false, bool safe = true)
		{
			return false;
		}

		public virtual bool Save(string file, string data, bool safe = true)
		{
			return false;
		}

		public virtual void SendSavedData()
		{
		}

		public virtual void LoadSavedData(string[] files)
		{
		}

		public virtual void ForgetFile(string file)
		{
		}

		public virtual bool HasDLC(string dlcKey)
		{
			return false;
		}

		public bool HasDLC(string[] dlcKeys)
		{
			return false;
		}

		public bool HasDLC(List<string> dlcKeys)
		{
			return false;
		}

		public virtual void ShowDLCStore(string dlcKey)
		{
		}

		public virtual string GetUserName()
		{
			return null;
		}

		public virtual string GetUserName(int controller)
		{
			return null;
		}

		public virtual OnlineID GetUserOnlineID(int controller)
		{
			return default;
		}

		public virtual void OpenUserProfile(BaseUserInfo userInfo)
		{
		}

		public virtual bool UserJoined(int controller)
		{
			return false;
		}

		public virtual void UserLeave(int controller)
		{
		}

		public virtual void ClearMainUser()
		{
		}

		public virtual void SetRichPresenceDetails(string presenceKey = null, string[] parameter = null)
		{
		}

		public virtual void SetRichPresenceStatus(string statusKey = null)
		{
		}

		public virtual void SetRichPresenceLargeImage(string imageKey = null)
		{
		}

		public virtual void SetRichPresenceSmallImage(string imageKey = null)
		{
		}

		public void ClearPresence()
		{
		}

		public virtual void SendRichPresence()
		{
		}

		public virtual void UnlockAchievement(string achievementName)
		{
		}

		public virtual bool IsAchievementUnlocked(string achievementName)
		{
			return false;
		}

		public bool IsAchievementUnlocked(string[] achievementNames)
		{
			return false;
		}

		public bool IsAchievementUnlocked(List<string> achievementNames)
		{
			return false;
		}

		public virtual void IncrementStatistic(string statisticName, float amount)
		{
		}

		public virtual void SetStatistic(string statisticName, float value)
		{
		}

		public virtual float GetStatistic(string statisticName)
		{
			return 0f;
		}

		public virtual void ShowWebsite(string address)
		{
		}

		public virtual void ShowGameStore()
		{
		}

		public virtual void ShowGameForum()
		{
		}

		public virtual void ShowGameSupport()
		{
		}

		public virtual void CreateLobby(LOBBY_TYPE lobbyType, uint maxSlots)
		{
		}

		public virtual void LeaveLobby()
		{
		}

		public virtual void JoinLobby(ILobbyID id)
		{
		}

		public virtual void GatherLobbies(ref List<LobbyInformation> info)
		{
		}

		public virtual bool GetLobbyData(string dataKey, out string dataOut)
		{
			dataOut = null;
			return false;
		}

		public virtual bool SetLobbyData(string dataKey, string dataIn)
		{
			return false;
		}

		public virtual void SendLobbyData()
		{
		}

		public virtual BaseUserInfo LobbyHost()
		{
			return default;
		}

		public virtual bool GetLobbyInfo(ref LobbyInformation lobbyInfo)
		{
			return false;
		}

		public virtual bool GetLobbyUser(int index, ref BaseUserInfo userData)
		{
			return false;
		}

		public virtual bool GetLobbyUser(OnlineID userID, ref BaseUserInfo userData)
		{
			return false;
		}

		public virtual bool LobbyKickUser(BaseUserInfo info)
		{
			return false;
		}

		public virtual bool JoinInviteLobby()
		{
			return false;
		}

		public virtual bool ShowPlatformLobbyMenu()
		{
			return false;
		}

		public virtual bool SendLobbyMessage(BaseUserInfo userInfo, PlatformMessageBase message)
		{
			return false;
		}

		public virtual bool SendLobbyMessage(PlatformMessageBase message)
		{
			return false;
		}

		public virtual bool UserIsInLobby(BaseUserInfo user)
		{
			return false;
		}

		public virtual bool UserIsLobbyHost(BaseUserInfo user)
		{
			return false;
		}

		public virtual void GuestJoin(int localID)
		{
		}

		public virtual void GuestLeave(int localID)
		{
		}

		public virtual bool InviteUserToLobby(BaseUserInfo user)
		{
			return false;
		}

		public virtual void AddVoiceConnection(BaseUserInfo userInfo)
		{
		}

		public virtual void RemoveVoiceConnection(BaseUserInfo userInfo)
		{
		}

		public virtual void ClearVoiceConectionsClear()
		{
		}

		public virtual bool MicPresent(int controller)
		{
			return false;
		}

		public virtual bool VoiceActive(int controller)
		{
			return false;
		}

		public virtual void StartVoice(int controller)
		{
		}

		public virtual void StopVoice(int controller)
		{
		}

		public virtual void SetVoiceMuted(BaseUserInfo userInfo, bool mute)
		{
		}

		public virtual bool GetVoiceMuted(BaseUserInfo userInfo)
		{
			return false;
		}

		public virtual void SetVoiceMutes(bool mute)
		{
		}

		public virtual void SetVoiceVolumes(float volume)
		{
		}

		public virtual float GetVoiceVolume(BaseUserInfo userInfo)
		{
			return 0f;
		}

		public virtual void SetVoiceVolume(BaseUserInfo userInfo, float volume)
		{
		}

		public virtual bool SetToLocalUserImage(int localID, ref Texture2D terxtureSetting)
		{
			return false;
		}

		public virtual bool SetToUserImage(BaseUserInfo userInfo, ref Texture2D terxtureSetting)
		{
			return false;
		}

		public virtual void JoinGameServer(ServerInfo info)
		{
		}

		public virtual void UpdateGameServer(ServerInfo info)
		{
		}

		public virtual void SetPlayedWith(BaseUserInfo userInfo)
		{
		}

		public virtual void LeftGameServer()
		{
		}

		public virtual bool SendMessage(BaseUserInfo userInfo, PlatformMessageBase message, bool reliable)
		{
			return false;
		}

		public virtual bool MessageConnectionReady(BaseUserInfo userInfo)
		{
			return false;
		}

		public virtual void MessageStartConnecting(BaseUserInfo userInfo)
		{
		}

		public virtual void MessageDiconnect(BaseUserInfo userInfo)
		{
		}

		public virtual void MessageDiconnectAll()
		{
		}

		public virtual bool SetControllerColour(int controllerID, Color colour)
		{
			return false;
		}

		public virtual int UserLocalID(int controlller)
		{
			return 0;
		}

		public virtual bool ShowSystemMessageYESNO(string body, Action yesAction, Action noAction)
		{
			return false;
		}

		public virtual bool ShowSystemMessageOK(string body, Action action)
		{
			return false;
		}

		public virtual void UpdateOnlinePermistion(int controller = -1)
		{
		}

		public virtual TryOnlineResult TryToGoOnline(bool showMessage)
		{
			return TryOnlineResult.PASS;
		}

		public virtual TryOnlineResult TryToGoOnline(int controller, bool showMessage)
		{
			return TryOnlineResult.PASS;
		}

		public virtual bool ShowOnlineFailReason(int controller)
		{
			return false;
		}

		public virtual void OnlineUpdate()
		{
		}

		public virtual bool UserActive(int controlller)
		{
			return false;
		}

		public virtual void SetOnlineState(int controller, bool active)
		{
		}

		public virtual bool RequestNetwork()
		{
			return false;
		}

		public virtual bool IsNetworkRequestInProgress()
		{
			return false;
		}

		public virtual bool IsNetworkAvailable()
		{
			return false;
		}

		public virtual bool IsLocalWirelessNetworkAvailable()
		{
			return false;
		}

		public virtual void ResetNetworkSettings(Action f)
		{
		}

		public virtual void ShutdownNetwork()
		{
		}

		public virtual bool UpdateFriendsList()
		{
			return false;
		}
	}
}
