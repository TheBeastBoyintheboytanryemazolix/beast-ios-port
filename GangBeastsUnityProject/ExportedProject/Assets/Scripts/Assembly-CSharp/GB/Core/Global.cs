using System.Runtime.CompilerServices;
using CoreNet;
using CoreNet.Model;
using CoreNet.Threading;
using Costumes;
using GB.Core.Loading;
using GB.Core.UI;
using GB.Data.Loading;
using GB.Input;
using GB.Menu;
using GB.Platform;
using GB.Platform.UI;
using GB.Setup;
using GB.UI;
using GB.UI.CoinScreen;
using GB.UnityServices.Matchmaking;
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

		public static bool StartupSequenceComplete;

		public static bool Initialised;

		public static readonly string MENU_SCENE_NAME;

		public static ushort NetworkMaxPlayers;

		private NetModel _Model;

		private UIDirector _UIDirector;

		[SerializeField]
		private LocalizationLoader _localizationLoader;

		[SerializeField]
		private SceneLoader _sceneLoader;

		[SerializeField]
		private ResourceLoader _resourceLoader;

		private NetworkManager _UNetManager;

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

		[CompilerGenerated]
		private Handler m_OnResetNetworkManager;

		[CompilerGenerated]
		private Handler m_OnResetScene;

		[CompilerGenerated]
		private SceneHandler m_OnChangeScene;

		public static readonly string RESOURCE_PATH;

		public static readonly string RESOURCE_NAME;

		[Tooltip("Ensure these objects are spawnable from the network manager")]
		public GameObject[] SpawnableObjects;

		public NetModel Model => _Model;

		public UIDirector UIDirector => _UIDirector;

		public LocalizationLoader LocalizationLoader => _localizationLoader;

		public SceneLoader SceneLoader => _sceneLoader;

		public ResourceLoader Resources => _resourceLoader;

		public NetworkManager UNetManager => _UNetManager;

		public static float TimeSinceStartup { get; private set; }

		public InputUserDataStorage InputStorage => _inputStorage;

		public GlobalCamera GlobalCam => _GlobalCam;

		public PlatformManager Platform
		{
			get
			{
				if (_Platform == null) _Platform = new PlatformManager();
				return _Platform;
			}
		}

		public DebugHandler Debug => _Debug;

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

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			Initialised = false;
			StartupSequenceComplete = false;
			TimeSinceStartup = 0f;
		}

		private T FindGlobalComponent<T>(T current) where T : Component
		{
			if (current != null) return current;
			return GetComponentInChildren<T>(true);
		}

		public void Awake()
		{
			if (Initialised) return;

			// The native Global prefab creates its persistent networking object
			// during Awake; several global services live on child objects.
			if (NetworkObjRef == null && NetworkObjectPrefab != null)
			{
				NetworkObjRef = Instantiate(NetworkObjectPrefab, transform, false);
				NetworkObjRef.name = NetworkObjectPrefab.name;
			}

			_Model = FindGlobalComponent(_Model);
			_UIDirector = FindGlobalComponent(_UIDirector);
			_UNetManager = FindGlobalComponent(_UNetManager);
			_inputStorage = FindGlobalComponent(_inputStorage);
			_GlobalCam = FindGlobalComponent(_GlobalCam);
			_Debug = FindGlobalComponent(_Debug);

			Graphics = FindGlobalComponent(Graphics);
			Costumes = FindGlobalComponent(Costumes);
			ThreadHandler = FindGlobalComponent(ThreadHandler);
			EntitlementMenuOverlay = FindGlobalComponent(EntitlementMenuOverlay);
			BoundUIParent = FindGlobalComponent(BoundUIParent);
			UIManager = FindGlobalComponent(UIManager);
			LevelLoadSystem = FindGlobalComponent(LevelLoadSystem);
			ActorDeathAudioHandler = FindGlobalComponent(ActorDeathAudioHandler);
			cameraTrackingHandler = FindGlobalComponent(cameraTrackingHandler);
			CoinScreenHandler = FindGlobalComponent(CoinScreenHandler);
			UIinputHandler = FindGlobalComponent(UIinputHandler);
			buttonController = FindGlobalComponent(buttonController);
			_localizationLoader = FindGlobalComponent(_localizationLoader);
			_sceneLoader = FindGlobalComponent(_sceneLoader);
			_resourceLoader = FindGlobalComponent(_resourceLoader);

			if (NetworkObjRef != null)
			{
				if (_Model == null) _Model = NetworkObjRef.GetComponentInChildren<NetModel>(true);
				if (_UNetManager == null) _UNetManager = NetworkObjRef.GetComponentInChildren<NetworkManager>(true);
				DontDestroyOnLoad(NetworkObjRef);
			}

			if (uiCamera == null)
			{
				Transform uiCameraTransform = transform.Find("UIAdditionalCamera");
				if (uiCameraTransform != null) uiCamera = uiCameraTransform.GetComponent<Camera>();
				if (uiCamera == null) uiCamera = GetComponentInChildren<Camera>(true);
			}

			DontDestroyOnLoad(gameObject);
			SceneManager.activeSceneChanged -= SceneManager_activeSceneChanged;
			SceneManager.activeSceneChanged += SceneManager_activeSceneChanged;
			AudioLoader.Initialise();
			GlobalSceneLoader.RegisterDeferredActivator(this);
			Initialised = true;
		}

		private void OnDestroy()
		{
			SceneManager.activeSceneChanged -= SceneManager_activeSceneChanged;
			GlobalSceneLoader.UnregisterDeferredActivator(this);
		}

		public void BeginDeferredActivation()
		{
		}

		public bool HasFinishedDeferredActivation()
		{
			// Native Global.HasFinishedDeferredActivation returns true; Global
			// has no additional deferred work after the prefab is instantiated.
			return true;
		}

		private void SceneManager_activeSceneChanged(Scene previousScene, Scene nextScene)
		{
			AudioResourceLoader audioLoader = GetComponentInChildren<AudioResourceLoader>(true);
			if (audioLoader != null)
			{
				audioLoader.LevelChanged(previousScene, nextScene);
			}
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
