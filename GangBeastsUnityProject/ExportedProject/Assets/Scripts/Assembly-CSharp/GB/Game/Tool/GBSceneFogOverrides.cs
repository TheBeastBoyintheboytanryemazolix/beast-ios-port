using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Game.Tool
{
	[CreateAssetMenu(fileName = "GBSceneFogOverrides", menuName = "Gang Beasts/GB/Scene Fog Overrides")]
	public class GBSceneFogOverrides : ScriptableObject
	{
		[Serializable]
		public class Entry
		{
			public string sceneName;

			public bool enabled;

			public OpaqueSurfaceFogRendererFeature.OpaqueSurfaceFogSettings settings;
		}

		public const string ResourcePath = "GBSceneFogOverrides";

		public List<Entry> entries;

		public Entry Find(string sceneName)
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Install()
		{
		}

		private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}
	}
}
