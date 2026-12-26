using System.Collections.Generic;
using UnityEngine;

namespace GB.UI.Utils.Settings
{
	public class GraphicsApplicator : OptionsMenu
	{
		public enum QualitySetting
		{
			TextureQuality = 0,
			AnisotropicFiltering = 1,
			PostAntialiasing = 2,
			VSync = 3,
			Shadows = 4,
			AmbientOcclusion = 5,
			ScreenSpaceReflection = 6,
			Grain = 7,
			DepthOfField = 8,
			Bloom = 9,
			ChromaticAberration = 10,
			Vignette = 11
		}

		[SerializeField]
		private IntOptionHandler resolutionOptRef;

		[SerializeField]
		private IntOptionHandler screenModeOptRef;

		[SerializeField]
		private IntOptionHandler qualityOptRef;

		[SerializeField]
		private IntOptionHandler textureQualityOptRef;

		[SerializeField]
		private BoolOptionHandler anisotropicFilteringOptRef;

		[SerializeField]
		private IntOptionHandler postAntialiasingOptRef;

		[SerializeField]
		private BoolOptionHandler vsyncOptRef;

		[SerializeField]
		private IntOptionHandler shadowOptRef;

		[SerializeField]
		private BoolOptionHandler ambientOcclusionOptRef;

		[SerializeField]
		private IntOptionHandler screenSpaceReflectionsOptRef;

		[SerializeField]
		private BoolOptionHandler grainOptRef;

		[SerializeField]
		private BoolOptionHandler depthOfFieldOptRef;

		[SerializeField]
		private BoolOptionHandler bloomOptRef;

		[SerializeField]
		private BoolOptionHandler chromaticAbberationOptRef;

		[SerializeField]
		private BoolOptionHandler vignetteOptRef;

		private List<Vector2Int> screenResolutionLookup;

		private GraphicsManager.SavedSettings customisedSettings;

		private bool allowSettingToCustom;

		private static readonly float[] MobileScaleSteps;

		private static readonly int[] MobileFrameRates;

		private bool mobileExtrasBuilt;

		private BoolOptionHandler fogOptRef;

		private IntOptionHandler lodOptRef;

		private IntOptionHandler frameRateOptRef;

		private BoolOptionHandler postProcessingOptRef;

		private IntOptionHandler shadowContrastOptRef;

		private IntOptionHandler localLightShadowsOptRef;

		private static bool Spanish => false;

		private void BuildMobileExtras()
		{
		}

		private static T CloneRow<T>(T template, RectTransform container, string rowName, string label) where T : MonoBehaviour
		{
			return null;
		}

		private void InitResolutionDictionaries()
		{
		}

		private void UpdateResolutionUI()
		{
		}

		private int LookupResolutionCodes(int width, int height)
		{
			return 0;
		}

		public void Initialise()
		{
		}

		public void UpdateFullscreenSetting()
		{
		}

		public void UpdateResolutionSettings()
		{
		}

		public void UpdateQualitySetting()
		{
		}

		public void UpdateSetting(int settingValue)
		{
		}

		public override void RejectSettings()
		{
		}

		public override void SetupSettings()
		{
		}

		public override void ApplySettings()
		{
		}

		public override bool HaveSettingsChanged()
		{
			return false;
		}
	}
}
