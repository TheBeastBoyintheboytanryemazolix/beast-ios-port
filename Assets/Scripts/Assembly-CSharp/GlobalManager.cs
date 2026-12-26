using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Femur;
using GB.UI.Menu;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLoadAudioLevelsRoutine_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CLoadAudioLevelsRoutine_003Ed__25(int _003C_003E1__state)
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

	private bool _canTimeForce;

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

	public float TimeScale;

	[HideInInspector]
	public float targetTimeScale;

	public AnimationCurve audioFadeInCurve;

	private Coroutine loadAudioLevels;

	public float audioLoadFadeInDuration;

	private bool firstLoad;

	public static GlobalManager I => null;

	public void Update()
	{
	}

	public void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	[IteratorStateMachine(typeof(_003CLoadAudioLevelsRoutine_003Ed__25))]
	public IEnumerator LoadAudioLevelsRoutine(float masterVal, float musicVal, float ambienceVal, float sfxVal, float vocalVal, float interfaceVal, float fadeTime, float initialFadeValueOverride = -1f)
	{
		return null;
	}

	private void LoadPrefs()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
	{
	}

	public void SavePrefs()
	{
	}

	public void StopGame()
	{
	}
}
