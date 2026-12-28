using System;
using Audio;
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

	public static GlobalManager I
	{
		get
		{
			if (_instance == null) _instance = FindObjectOfType<GlobalManager>();
			return _instance;
		}
	}

	public TimeManager TimeManager
	{
		get
		{
			if (_timeManager == null) _timeManager = GetComponent<TimeManager>();
			return _timeManager;
		}
	}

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
		firstLoad = true;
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
		float initialMaster = VolumeLevels.kMasterVolume;
		float initialMusic = VolumeLevels.kMusicVolume;
		float initialAmbience = VolumeLevels.kAmbienceVolume;
		float initialSFX = VolumeLevels.kSFXVolume;
		float initialVocal = VolumeLevels.kVocalVolume;
		float initialInterface = VolumeLevels.kInterfaceVolume;

		if (fadeTime <= 0f)
		{
			VolumeLevels.kMasterVolume = masterVal;
			VolumeLevels.kMusicVolume = musicVal;
			VolumeLevels.kAmbienceVolume = ambienceVal;
			VolumeLevels.kSFXVolume = sfxVal;
			VolumeLevels.kVocalVolume = vocalVal;
			VolumeLevels.kInterfaceVolume = interfaceVal;
			yield break;
		}

		float seconds = 1f / fadeTime;
		float time = 0f;
		while (time < 1f)
		{
			time = Mathf.Clamp01(time + Time.deltaTime * seconds);
			float evaluated = audioFadeInCurve != null ? audioFadeInCurve.Evaluate(time) : time;

			float fromMaster = initialFadeValueOverride >= 0f ? initialFadeValueOverride : initialMaster;
			float fromMusic = initialFadeValueOverride >= 0f ? initialFadeValueOverride : initialMusic;
			float fromAmbience = initialFadeValueOverride >= 0f ? initialFadeValueOverride : initialAmbience;
			float fromSFX = initialFadeValueOverride >= 0f ? initialFadeValueOverride : initialSFX;
			float fromVocal = initialFadeValueOverride >= 0f ? initialFadeValueOverride : initialVocal;
			float fromInterface = initialFadeValueOverride >= 0f ? initialFadeValueOverride : initialInterface;

			VolumeLevels.kMasterVolume = Mathf.Lerp(fromMaster, masterVal, evaluated);
			VolumeLevels.kMusicVolume = Mathf.Lerp(fromMusic, musicVal, evaluated);
			VolumeLevels.kAmbienceVolume = Mathf.Lerp(fromAmbience, ambienceVal, evaluated);
			VolumeLevels.kSFXVolume = Mathf.Lerp(fromSFX, sfxVal, evaluated);
			VolumeLevels.kVocalVolume = Mathf.Lerp(fromVocal, vocalVal, evaluated);
			VolumeLevels.kInterfaceVolume = Mathf.Lerp(fromInterface, interfaceVal, evaluated);
			yield return null;
		}
	}

	private void LoadPrefs()
	{
		statusBars = PlayerPrefs.GetInt("UI\\statusBars", 1) == 1;
		VolumeLevels.kMusicEnabled = PlayerPrefs.GetInt("Audio\\music", 1) == 1;

		float master = PlayerPrefs.GetFloat("Audio\\masterVolume", 1f);
		float music = PlayerPrefs.GetFloat("Audio\\musicVolume", 1f);
		float ambience = PlayerPrefs.GetFloat("Audio\\ambienceVolume", 1f);
		float sfx = PlayerPrefs.GetFloat("Audio\\sfxVolume", 1f);
		float vocals = PlayerPrefs.GetFloat("Audio\\vocalsVolume", 1f);
		float interfaceVolume = PlayerPrefs.GetFloat("Audio\\interfaceVolume", 1f);

		if (loadAudioLevels != null)
		{
			StopCoroutine(loadAudioLevels);
		}

		float initialFade = firstLoad ? 0f : -1f;
		loadAudioLevels = StartCoroutine(LoadAudioLevelsRoutine(
			master, music, ambience, sfx, vocals, interfaceVolume,
			audioLoadFadeInDuration, initialFade));
		firstLoad = false;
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
	}

	public void Enqueue(Action action)
	{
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
		if (_canTimeForce)
		{
			Time.timeScale = 1f;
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
		PlayerPrefs.SetInt("Audio\\music", VolumeLevels.kMusicEnabled ? 1 : 0);
		PlayerPrefs.SetInt("Audio\\statusBars", statusBars ? 1 : 0);
		PlayerPrefs.SetFloat("Audio\\masterVolume", VolumeLevels.kMasterVolume);
		PlayerPrefs.SetFloat("Audio\\musicVolume", VolumeLevels.kMusicVolume);
		PlayerPrefs.SetFloat("Audio\\ambienceVolume", VolumeLevels.kAmbienceVolume);
		PlayerPrefs.SetFloat("Audio\\sfxVolume", VolumeLevels.kSFXVolume);
		PlayerPrefs.SetFloat("Audio\\vocalsVolume", VolumeLevels.kVocalVolume);
		PlayerPrefs.SetFloat("Audio\\interfaceVolume", VolumeLevels.kInterfaceVolume);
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
