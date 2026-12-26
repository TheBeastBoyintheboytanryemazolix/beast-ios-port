using System.Runtime.CompilerServices;
using Coatsink.Multiplay.Client;
using CoreNet;
using CoreNet.Model;
using CoreNet.Threading;
using Costumes;
using GB.Core.Loading;
using GB.Core.UI;
using GB.Input;
using GB.Menu;
using GB.Platform;
using GB.Platform.UI;
using GB.Setup;
using GB.UI;
using GB.UI.CoinScreen;
using GB.View.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GB.Core
{
	public class Global : MonoSingleton<Global>, IDeferredActivator
	{
		public delegate void Handler();

		public delegate void SceneHandler(string name);

		public static bool Initialised;

		public static readonly string MENU_SCENE_NAME;

		public static readonly string RESOURCE_PATH;

		public static readonly string RESOURCE_NAME;

		private NetModel _Model;

		private UIDirector _UIDirector;

		private NetworkManager _UNetManager;

		[Tooltip("Ensure these objects are spawnable from the network manager")]
		public GameObject[] SpawnableObjects;

		public GameObject NetworkObjectPrefab;

		private GameObject NetworkObjRef;

		public Text ServerBetaPanel;

		public GraphicsManager Graphics;

		public UIManager UIManager;

		public BoundUIController BoundUIParent;

		public CostumePool Costumes;

		public UnityThreadHandler ThreadHandler;

		public EntitlementMenu EntitlementMenuOverlay;

		public LoadScreenSystem LevelLoadSystem;

		public ActorDeathAudio ActorDeathAudioHandler;

		public CameraTrackingHandler cameraTrackingHandler;

		public CoinScreenHandler CoinScreenHandler;

		public Camera uiCamera;

		public GBUIInputHandler UIinputHandler;

		public PersistantButtonController buttonController;

		public MatchmakingClientMonobehaviour Matchmaking;

		private InputUserDataStorage _inputStorage;

		private GlobalCamera _GlobalCam;

		private PlatformManager _Platform;

		private DebugHandler _Debug;

		[CompilerGenerated]
		private Handler m_OnResetNetworkManager;

		[CompilerGenerated]
		private Handler m_OnResetScene;

		[CompilerGenerated]
		private SceneHandler m_OnChangeScene;

		public NetModel Model => null;

		public UIDirector UIDirector => null;

		public NetworkManager UNetManager => null;

		public static float TimeSinceStartup { get; private set; }

		public InputUserDataStorage InputStorage => null;

		public GlobalCamera GlobalCam => null;

		public PlatformManager Platform => null;

		public DebugHandler Debug => null;

		public event Handler OnResetNetworkManager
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

		public event Handler OnResetScene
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

		public event SceneHandler OnChangeScene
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

		public void Awake()
		{
		}

		public void BeginDeferredActivation()
		{
		}

		public bool HasFinishedDeferredActivation()
		{
			return false;
		}

		private void SceneManager_activeSceneChanged(Scene arg0, Scene arg1)
		{
		}

		private void Update()
		{
		}

		public void ResetScene()
		{
		}

		public void ChangeScene(string name)
		{
		}

		public void SelfDestruct()
		{
		}

		private void FlushAllSubEvents()
		{
		}
	}
}
