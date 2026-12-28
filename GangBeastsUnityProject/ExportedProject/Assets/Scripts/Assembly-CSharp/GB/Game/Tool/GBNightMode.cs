using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Game.Tool
{
	public class GBNightMode : MonoBehaviour
	{
		[Serializable]
		public class Floodlight
		{
			public Vector3 position;

			public Vector3 target;

			public Color color;

			public float intensity;

			public float range;

			public float spotAngle;

			public bool shadows;
		}

		public static int ForceNight;

		[Range(0f, 1f)]
		public float nightChance;

		[Header("Sol y ambiente")]
		public float sunIntensity;

		public Color sunColor;

		public Color ambientColor;

		[Header("Cielo (skybox procedural)")]
		public float skyExposure;

		public Color skyTint;

		public Color skyGround;

		[Header("Niebla")]
		public bool darkenFog;

		public Color fogColor;

		[Header("Luces de la escena")]
		public string[] lightNameContains;

		public float sceneLightRangeMul;

		public float sceneLightIntensityMul;

		public float sceneLightPitch;

		public float sceneLightSpotAngle;

		[Header("Focos nuevos")]
		public Floodlight[] floodlights;

		private bool _decided;

		public static bool CurrentIsNight { get; private set; }

		public bool IsNight { get; private set; }

		private void Start()
		{
		}

		public void ForceNightNow()
		{
		}

		private void OnDestroy()
		{
		}

		private void ApplyNight()
		{
		}

		private bool MatchesName(string lightName)
		{
			return false;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void AutoInstall()
		{
		}

		private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}
	}
}
