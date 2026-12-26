using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.Networking.Utils.Spawn
{
	[CreateAssetMenu(fileName = "SpawnLevelPatternLinks", menuName = "GB/Game/Spawn/SpawnLevelPatternLinks", order = 1)]
	public class SpawnLevelPatternLinks : ScriptableObject
	{
		[Serializable]
		private struct PatternLinks
		{
			[SerializeField]
			public string scene;

			[SerializeField]
			public SpawnPatternCarrier pattern;

			public PatternLinks(string _scene, SpawnPatternCarrier _pattern)
			{
				scene = null;
				pattern = null;
			}
		}

		[SerializeField]
		private List<PatternLinks> _patterns;

		public SpawnPatternCarrier GetPattern(string level)
		{
			return null;
		}
	}
}
