using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GB.Data.Audio
{
	public static class AudioLoader
	{
		private const string AudioDatabaseKey = "Core/Audio/AudioEvents.asset";

		private static AudioDatabase _cachedAudioDatabaseBase;
		private static AsyncOperationHandle<AudioDatabase> _loader;
		private static AsyncOperationHandle<AudioDatabase> _lastLoader;
		private static Action m_OnAudioLoaded;

		public static event Action OnAudioLoaded
		{
			add { m_OnAudioLoaded += value; }
			remove { m_OnAudioLoaded -= value; }
		}

		public static void Initialise()
		{
			if (_cachedAudioDatabaseBase != null) return;
			if (_loader.IsValid() && !_loader.IsDone) return;
			if (_lastLoader.IsValid())
			{
				Addressables.Release(_lastLoader);
				_lastLoader = default(AsyncOperationHandle<AudioDatabase>);
			}

			_loader = Addressables.LoadAssetAsync<AudioDatabase>(AudioDatabaseKey);
			_loader.Completed += OnDatabaseLoaded;
		}

		private static void OnDatabaseLoaded(AsyncOperationHandle<AudioDatabase> operation)
		{
			if (operation.Status == AsyncOperationStatus.Succeeded && operation.Result != null)
			{
				_cachedAudioDatabaseBase = operation.Result;
				_lastLoader = operation;
				Action callback = m_OnAudioLoaded;
				if (callback != null) callback();
			}
			else
			{
				Debug.LogError("AudioLoader failed to load Addressables key '" + AudioDatabaseKey + "': " +
					operation.OperationException);
			}
		}

		public static AudioDatabaseItem LoadAudio(string key)
		{
			if (_cachedAudioDatabaseBase == null || _cachedAudioDatabaseBase.Default == null ||
				string.IsNullOrEmpty(key))
			{
				return null;
			}

			return _cachedAudioDatabaseBase.Default.TryGetValue(key, out AudioDatabaseItem item)
				? item
				: null;
		}
	}
}
