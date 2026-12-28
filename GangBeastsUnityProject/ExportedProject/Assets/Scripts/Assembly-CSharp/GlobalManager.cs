using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.Runtime.CompilerServices;
using Femur;
using GB.Game;
using GB.UI.Menu;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalManager : MonoBehaviour
{
	private sealed class _003CLoadAudioLevelsRoutine_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float fadeTime;

		public float masterVal;

		public float musicVal;

		public float ambienceVal;

		public float sfxVal;

		public float vocalVal;

		public float interfaceVal;

		public GlobalManager _003C_003E4__this;

		public float initialFadeValueOverride;

		private float _003CinitialMaster_003E5__2;

		private float _003CinitialMusic_003E5__3;

		private float _003CinitialAmbience_003E5__4;

		private float _003CinitialSFX_003E5__5;

		private float _003CinitialVocal_003E5__6;

		private float _003CinitialInterface_003E5__7;

		private float _003Cseconds_003E5__8;

		private float _003Ctime_003E5__9;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CLoadAudioLevelsRoutine_003Ed__27(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private sealed class _003CActionWrapper_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action a;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CActionWrapper_003Ed__33(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAudioLevelsRoutine_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float fadeTime;

		public float masterVal;

		public float musicVal;

		public float ambienceVal;

		public float sfxVal;

		public float vocalVal;

		public float interfaceVal;

		public GlobalManager _003C_003E4__this;

		public float initialFadeValueOverride;

		private float _003CinitialMaster_003E5__2;

		private float _003CinitialMusic_003E5__3;

		private float _003CinitialAmbience_003E5__4;

		private float _003CinitialSFX_003E5__5;

		private float _003CinitialVocal_003E5__6;

		private float _003CinitialInterface_003E5__7;

		private float _003Cseconds_003E5__8;

		private float _003Ctime_003E5__9;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CLoadAudioLevelsRoutine_003Ed__29(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CActionWrapper_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action a;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CActionWrapper_003Ed__35(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private static GlobalManager _instance;

	private static object _lock;

	private static Queue<Action> _executionQueue;

	private bool _canTimeForce;

	[SerializeField]
	private TimeManager _timeManager;

	public DebugManager DebugManager;

	public PauseManager PauseManager;

	public CursorManagement cursorManager;

	public List<Actor> Actors;

	public string DefaultGamemodeID;

	public bool disableActors;

	public bool GameInProgress;

	public bool paused;

	private PlayerPool playerPool;

	public bool statusBars;

	public bool hideUI;

	public AnimationCurve audioFadeInCurve;

	private Coroutine loadAudioLevels;

	public float audioLoadFadeInDuration;

	private bool firstLoad;

	public float TimeScale;

	[HideInInspector]
	public float targetTimeScale;

	public static GlobalManager I => _instance;

	public TimeManager TimeManager => _timeManager;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		_instance = null;
		_lock = new object();
		_executionQueue = new Queue<Action>();
	}

	public void Awake()
	{
		if (_lock == null) _lock = new object();
		lock (_lock)
		{
			if (_instance != null && _instance != this)
			{
				Destroy(gameObject);
				return;
			}
			_instance = this;
		}

		if (_executionQueue == null) _executionQueue = new Queue<Action>();
		if (Actors == null) Actors = new List<Actor>();
		if (_timeManager == null) _timeManager = GetComponent<TimeManager>();
		if (playerPool == null) playerPool = GetComponent<PlayerPool>() ?? FindObjectOfType<PlayerPool>();
		DontDestroyOnLoad(gameObject);
		LoadPrefs();
	}

	private void OnDestroy()
	{
		if (_instance == this) _instance = null;
		if (loadAudioLevels != null)
		{
			StopCoroutine(loadAudioLevels);
			loadAudioLevels = null;
		}
	}

	[IteratorStateMachine(typeof(_003CLoadAudioLevelsRoutine_003Ed__29))]
	[IteratorStateMachine(typeof(_003CLoadAudioLevelsRoutine_003Ed__27))]
	public IEnumerator LoadAudioLevelsRoutine(float masterVal, float musicVal, float ambienceVal, float sfxVal, float vocalVal, float interfaceVal, float fadeTime, float initialFadeValueOverride = -1f)
	{
		return null;
	}

	private void LoadPrefs()
	{
	}

	private void OnEnable()
	{
		SceneManager.sceneLoaded += SceneManager_sceneLoaded;
	}

	private void OnDisable()
	{
		SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
	}

	public void Enqueue(IEnumerator action)
	{
		if (action != null) StartCoroutine(action);
	}

	public void Enqueue(Action action)
	{
		if (action == null) return;
		if (_executionQueue == null) _executionQueue = new Queue<Action>();
		_executionQueue.Enqueue(action);
	}

	[IteratorStateMachine(typeof(_003CActionWrapper_003Ed__33))]
	[IteratorStateMachine(typeof(_003CActionWrapper_003Ed__35))]
	private IEnumerator ActionWrapper(Action a)
	{
		yield return null;
		a?.Invoke();
	}

	private void Update()
	{
		if (_canTimeForce) Time.timeScale = 1f;
		if (_executionQueue != null && _executionQueue.Count > 0)
		{
			Action next = _executionQueue.Dequeue();
			next?.Invoke();
		}
	}

	private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
	{
		bool menuScene = arg0.name == "Menu" || arg0.name == "MainMenu";
		_canTimeForce = menuScene;
		if (menuScene)
		{
			GameInProgress = false;
			paused = false;
			Time.timeScale = 1f;
		}
	}

	public void SavePrefs()
	{
		PlayerPrefs.SetInt("UI\\statusBars", statusBars ? 1 : 0);
		PlayerPrefs.SetInt("UI\\hideUI", hideUI ? 1 : 0);
		PlayerPrefs.Save();
	}

	public void StopGame()
	{
		GameInProgress = false;
		paused = false;
		_canTimeForce = true;
		Time.timeScale = 1f;
	}
}
