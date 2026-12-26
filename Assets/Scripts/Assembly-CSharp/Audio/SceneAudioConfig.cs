using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio
{
	[Serializable]
	public class SceneAudioConfig
	{
		public string sceneName;

		public AudioMixer audioMixer;

		[SerializeField]
		public MusicAudioConfig musicData;

		public SceneAudioConfig()
		{
		}

		public SceneAudioConfig(string map)
		{
		}
	}
}
