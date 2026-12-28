using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GB.Core;
using GB.Setup;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Audio
{
	public class AudioResourceLoader : MonoBehaviour, IAsyncResourceLoader
	{
		private sealed class _003CLoadAudioConfigs_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AudioResourceLoader _003C_003E4__this;

			private LoadResourceTask<AudioConfig> _003CaudioConfigAsyncLoadRequest_003E5__2;

			private LoadResourceTask<JukeboxConfig> _003CjukeBoxAsyncLoadRequest_003E5__3;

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
			public _003CLoadAudioConfigs_003Ed__19(int _003C_003E1__state)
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
		private sealed class _003CLoadAudioConfigs_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AudioResourceLoader _003C_003E4__this;

			private LoadResourceTask<AudioConfig> _003CaudioConfigAsyncLoadRequest_003E5__2;

			private LoadResourceTask<JukeboxConfig> _003CjukeBoxAsyncLoadRequest_003E5__3;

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
			public _003CLoadAudioConfigs_003Ed__20(int _003C_003E1__state)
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

		private const string AUDIO_CONFIG_ADDRESS = "Core/Audio/AudioConfig.asset";

		private const string AUDIO_JUKEBOX_ADDRESS = "Core/Audio/JukeboxConfig.asset";

		private const string AUDIO_ADDRESSABLE_LABEL = "Audio";

		public static Action OnCurrentAudioDataChanged;

		private static AudioConfig _mapTracker;

		public static GlobalMusicConfig GlobalMusicData;

		public static TransitionTimes TransitionTimeData;

		public static UISoundConfig UISoundData;

		public static KOSoundConfig KOSoundConfig;

		public static SceneAudioConfig CurrentSceneAudioConfig;

		public static JukeboxConfig JukeboxData;

		private bool _isDone;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			OnCurrentAudioDataChanged = null;
			_mapTracker = null;
			GlobalMusicData = null;
			TransitionTimeData = null;
			UISoundData = null;
			KOSoundConfig = null;
			CurrentSceneAudioConfig = null;
			JukeboxData = null;
		}

		public bool HasCompletedLoading()
		{
			return false;
		}

		public void Awake()
		{
			_isDone = false;
			GlobalSceneLoader.RegisterAsyncResourceLoader(this);
		}

		public IList<object> GetAssetKeys()
		{
			return new List<object>
			{
				AUDIO_ADDRESSABLE_LABEL,
				AUDIO_CONFIG_ADDRESS,
				AUDIO_JUKEBOX_ADDRESS
			};
		}

		public void BeginAsyncLoading()
		{
			if (!_isDone)
			{
				StartCoroutine(LoadAudioConfigs());
			}
		}

		public bool HasFinishedAsyncLoading()
		{
			return _isDone;
		}

		public bool HasErrors()
		{
			return _isDone && _mapTracker == null;
		}

		private IEnumerator LoadAudioConfigs()
		{
			_isDone = false;

			var audioConfigTask = new LoadResourceTask<AudioConfig>(AUDIO_CONFIG_ADDRESS);
			yield return audioConfigTask;

			var jukeboxTask = new LoadResourceTask<JukeboxConfig>(AUDIO_JUKEBOX_ADDRESS);
			yield return jukeboxTask;

			if (jukeboxTask.Status == AsyncOperationStatus.Succeeded)
			{
				JukeboxData = jukeboxTask.Result;
			}
			else
			{
				UnityEngine.Debug.LogError("AudioResourceLoader could not load " + AUDIO_JUKEBOX_ADDRESS + ". Status: " + jukeboxTask.Status);
			}

			if (audioConfigTask.Status == AsyncOperationStatus.Succeeded && audioConfigTask.Result != null)
			{
				_mapTracker = audioConfigTask.Result;
				GlobalMusicData = _mapTracker.globalMusicConfig;
				TransitionTimeData = _mapTracker.transitionTimeData;
				UISoundData = _mapTracker.uiDefaultConfig;
				KOSoundConfig = _mapTracker.koSoundConfig;
			}
			else
			{
				UnityEngine.Debug.LogError("AudioResourceLoader could not load " + AUDIO_CONFIG_ADDRESS + ". Status: " + audioConfigTask.Status);
			}

			LevelChanged();
			_isDone = true;
			Action callback = OnCurrentAudioDataChanged;
			if (callback != null) callback();
		}

		public void OnDestroy()
		{
			GlobalSceneLoader.UnregisterAsyncResourceLoader(this);
			GB.Core.Resources.Release(AUDIO_CONFIG_ADDRESS);
			GB.Core.Resources.Release(AUDIO_JUKEBOX_ADDRESS);
		}

		public static SceneAudioConfig GetLevelData()
		{
			return GetLevelData(SceneManager.GetActiveScene().name);
		}

		public void LevelChanged()
		{
			CurrentSceneAudioConfig = GetLevelData();
		}

		public static SceneAudioConfig GetLevelData(string levelName)
		{
			if (_mapTracker == null || _mapTracker.sceneAudioConfigs == null)
			{
				return null;
			}

			for (int i = 0; i < _mapTracker.sceneAudioConfigs.Count; i++)
			{
				SceneAudioConfig config = _mapTracker.sceneAudioConfigs[i];
				if (config != null && string.Equals(config.sceneName, levelName, StringComparison.OrdinalIgnoreCase))
				{
					return config;
				}
			}
			return null;
		}

		public void LevelChanged(Scene prevScene, Scene newScene)
		{
			LevelChanged();
			Action callback = OnCurrentAudioDataChanged;
			if (callback != null) callback();
		}
	}
}
