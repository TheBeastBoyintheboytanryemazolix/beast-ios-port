using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Femur;
using GB.Game.Data;
using UnityEngine;

namespace GB.Game
{
	public static class GBWavesHooks
	{
		public delegate bool AISpawnResolver(int index, int count, int type, out Vector3 position, out Quaternion rotation, out Transform anchor);

		[CompilerGenerated]
		private static Action m_OnWavesInit;

		public static Func<int, IEnumerator> BeforeWaveSpawn;

		public static AISpawnResolver ResolveAISpawn;

		public static Func<int, float> AISpawnInterval;

		public static Func<int, Wave, Wave> OverrideWave;

		[CompilerGenerated]
		private static Action<Actor, Transform> m_OnAISpawned;

		[CompilerGenerated]
		private static Action<int, bool> m_OnWaveEnded;

		public static bool WavesActive { get; private set; }

		public static event Action OnWavesInit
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

		public static event Action<Actor, Transform> OnAISpawned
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

		public static event Action<int, bool> OnWaveEnded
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
		}

		internal static void NotifyInit()
		{
		}

		internal static void NotifyCleanup()
		{
		}

		internal static IEnumerator WaitBeforeSpawn(int round)
		{
			return null;
		}

		internal static bool TryResolveAISpawn(int index, int count, int type, out Vector3 position, out Quaternion rotation, out Transform anchor)
		{
			position = default;
			rotation = default;
			anchor = null;
			return false;
		}

		internal static Wave ApplyOverrideWave(int round, Wave wave)
		{
			return null;
		}

		internal static float GetAISpawnInterval(int count)
		{
			return 0f;
		}

		internal static void NotifyAISpawned(Actor actor, Transform anchor)
		{
		}

		internal static void NotifyWaveEnded(int round, bool playersAlive)
		{
		}
	}
}
