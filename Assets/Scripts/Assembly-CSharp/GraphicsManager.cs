using System.Reflection;
using GB.Setup;
using UnityEditor.PostProcessing;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GraphicsManager : MonoBehaviour, IDeferredActivator
{
	public class SavedSettings
	{
		public bool Fullscreen { get; set; }

		public int ScreenWidth { get; set; }

		public int ScreenHeight { get; set; }

		public GraphicsSettings Graphics { get; set; }

		public bool Fog { get; set; }

		public int LodQuality { get; set; }

		public int FrameRate { get; set; }

		public bool PostProcessing { get; set; }

		public int ShadowContrast { get; set; }

		public int DefaultsVersion { get; set; }

		public int LocalLightShadows { get; set; }

		public static bool operator ==(SavedSettings a, SavedSettings b)
		{
			return false;
		}

		public static bool operator !=(SavedSettings a, SavedSettings b)
		{
			return false;
		}

		public override bool Equals(object other)
		{
			return false;
		}

		public static SavedSettings Clone(SavedSettings source)
		{
			return null;
		}
	}

	private static GraphicsManager _instance;

	private GraphicsTracker _tracker;

	private static FieldInfo MainLightCastShadows_FieldInfo;

	private static FieldInfo MainLightShadowmapResolution_FieldInfo;

	private static FieldInfo AnyShadowsSupported_FieldInfo;

	private static FieldInfo SoftShadowsSupported_FieldInfo;

	private static FieldInfo AdditionalLightShadowsSupported_FieldInfo;

	private bool _sceneFog;

	private bool _sceneFogKnown;

	public SavedSettings settings;

	private bool m_AppliedSettings;

	private const int CurrentDefaultsVersion = 1;

	public static Vector2Int NativeResolution => default;

	public static GraphicsManager Instance => null;

	private void Start()
	{
	}

	private void Awake()
	{
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private void ApplyExtras(SavedSettings newSettings)
	{
	}

	private static void ApplyMobileFrameRate(int requested)
	{
	}

	private static bool IsMultipleOf(float refresh, int frameRate)
	{
		return false;
	}

	private static void SetURPField(FieldInfo field, object target, int value)
	{
	}

	public void BeginDeferredActivation()
	{
	}

	public bool HasFinishedDeferredActivation()
	{
		return false;
	}

	private void OnDestroy()
	{
	}

	private SavedSettings DefaultSettings()
	{
		return null;
	}

	private void SetupURPFields()
	{
	}

	public void LoadSettings()
	{
	}

	public void PrepSaveSettings()
	{
	}

	public void SaveSettings()
	{
	}

	public void ResetSettings(bool save = true)
	{
	}

	public void ReapplySettings()
	{
	}

	public void ApplySettings(SavedSettings newSettings)
	{
	}

	private static void SetBoolField(FieldInfo field, object target, bool value)
	{
	}

	public GraphicsSettings GetSettingsDataForQuality(int qualityValue)
	{
		return null;
	}
}
