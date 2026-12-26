using CS.CorePlatform;
using Coatsink.Matchmaker.Client.Data;
using GB.Config;
using GB.Gamemodes;
using GB.UI.Beasts;
using GB.UI.Lobby;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.UI;

namespace GB.UI
{
	public class MenuHandlerGamemodes : Selectable, ISubmitHandler, IEventSystemHandler, IPointerClickHandler
	{
		public enum MenuType
		{
			Local = 0,
			Online = 1,
			LocalWireless = 2
		}

		private class MenuSettings
		{
			private const string LOCAL_SAVE_FILE = "Local";

			private const string ONLINE_SAVE_FILE = "Online";

			private string _saveTag;

			public GameModeEnum currentGameMode;

			public bool privateGame;

			public int currentScoreIndex;

			public int currentMapIndex;

			internal MenuSettings()
			{
			}

			internal MenuSettings(MenuType type)
			{
			}

			public void Load()
			{
			}

			public void Save()
			{
			}
		}

		private MenuSettings activeCache;

		private static MenuSettings[] settingcaches;

		public MenuType type;

		public GameObject ourContentHolder;

		public TextMeshProUGUI currentGamemodeText;

		public MenuHandlerWins winsSetup;

		public MenuHandlerMaps mapSetup;

		public Button inviteButton;

		public Button startBtn;

		private bool _privateGame;

		public GameObject loadingIcon;

		public BeastMenuManager beastMenuManager;

		public StartGameCountdown localCountdown;

		public LobbyCountdown onlineCountdown;

		[SerializeField]
		private GameModeSetupConfiguration tracker;

		private bool sentMMRequest;

		private Coroutine _connectionChecker;

		private const float PING_PULSE_TIME = 6f;

		private GameModeEnum _currentGamemode;

		private RotationConfig selectedConfig;

		private bool _showingOnline;

		public bool TeamForced => false;

		public bool PrivateGame
		{
			get
			{
				return false;
			}
			protected set
			{
			}
		}

		public GameModeEnum CurrentGamemode
		{
			get
			{
				return (GameModeEnum)0;
			}
			protected set
			{
			}
		}

		public void SetCurrentGameMode(GameModeEnum value, bool setTeamSize = true)
		{
		}

		protected override void Awake()
		{
		}

		protected override void Start()
		{
		}

		private void SetPrivateGame(bool set)
		{
		}

		private void Update()
		{
		}

		private void UpdateOnline()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEnable()
		{
		}

		private void PlatformEvents_OnMainUserStateEvent(bool effect)
		{
		}

		private void OnControllerDisconnected(in InputUser user, in InputDevice device, int userIndex)
		{
		}

		protected override void OnDisable()
		{
		}

		public override void OnMove(AxisEventData eventData)
		{
		}

		public void ChangeValue(bool forward)
		{
		}

		public void ChangeValue(bool forward, GameModeEnum current)
		{
		}

		public void SetTeamSize()
		{
		}

		public void OnPlayerJoined(BaseUserInfo info, int id)
		{
		}

		public void OnPlayerLeft(BaseUserInfo info)
		{
		}

		public void OnUnReady()
		{
		}

		public void OnReady()
		{
		}

		private void GenerateUI()
		{
		}

		private void SetCachedData()
		{
		}

		private void SaveCachedData()
		{
		}

		private void PopulateVisibleButtons(bool matchmakingActive = false)
		{
		}

		public void OnCountdownComplete()
		{
		}

		private void OnMatchmakingComplete(MatchmakingClientResult clientResult)
		{
		}

		public void OnStartGame()
		{
		}

		private void StartGameLogic()
		{
		}

		private void ValidateMatchmakingRequest(out string error)
		{
			error = null;
		}

		public void CancelMatchmaking()
		{
		}

		private void SetupLoadScreen()
		{
		}

		private void SetConfigOnGameManager()
		{
		}

		private void SetupNetMemberContext()
		{
		}

		private void OnMatchmakingStateChanged(MatchmakingClientResult.MatchmakingState state)
		{
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnSubmit(BaseEventData eventData)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}
	}
}
