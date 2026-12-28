using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using GB.Data.Loading;
using GB.Setup;
using Newtonsoft.Json.Converters;
using UnityEditor.PostProcessing;
using UnityEngine;

public class GraphicsManager : MonoBehaviour, IDeferredActivator
{
	public class SavedSettings
	{
		public bool Fullscreen { get; set; }

		public int ScreenWidth { get; set; }

		public int ScreenHeight { get; set; }

		public GraphicsSettings Graphics { get; set; }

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

		private static GraphicsSettings CloneGraphics(GraphicsSettings source)
		{
			return null;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	private class CreadorGraficos : CustomCreationConverter<GraphicsSettings>
	{
		public override GraphicsSettings Create(Type objectType)
		{
			return null;
		}
	}

	private static GraphicsManager _instance;

	private GraphicsTracker _tracker;

	private const string _fpsCapKey = "-fpscap";

	private static FieldInfo MainLightCastShadows_FieldInfo;

	private static FieldInfo MainLightShadowmapResolution_FieldInfo;

	private static FieldInfo AdditionalLightCastsShadows_FieldInfo;

	private static FieldInfo AdditionalLightShadowmapResolution_FieldInfo;

	[SerializeField]
	private ResourceCache _resources;

	[CompilerGenerated]
	private Action<GraphicsSettings> m_GFXSettingsUpdate;

	public SavedSettings settings;

	private bool m_AppliedSettings;

	public static GraphicsManager Instance => _instance != null ? _instance : FindObjectOfType<GraphicsManager>();

	public IDataCache Resources => _resources != null ? _resources.Cache : null;

	public event Action<GraphicsSettings> GFXSettingsUpdate
	{
		add
		{
		}
		remove
		{
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		_instance = null;
	}

	private void OnGraphicsResourcesLoaded()
	{
		if (_resources != null) _tracker = _resources.GetData<GraphicsTracker>("GraphicsTracker");
		if (settings == null) LoadSettings();
	}

	private void Awake()
	{
		_instance = this;
		if (_resources != null) _resources.LoadData(OnGraphicsResourcesLoaded);
		GlobalSceneLoader.RegisterDeferredActivator(this);
	}

	public void BeginDeferredActivation()
	{
		LoadSettings();
	}

	public bool HasFinishedDeferredActivation()
	{
		// Native implementation returns true; settings must not stall boot.
		return true;
	}

	private void OnDestroy()
	{
		GlobalSceneLoader.UnregisterDeferredActivator(this);
		if (_instance == this) _instance = null;
		if (_resources != null) _resources.Release();
	}

	private SavedSettings DefaultSettings()
	{
		return new SavedSettings
		{
			Fullscreen = Screen.fullScreen,
			ScreenWidth = Screen.width,
			ScreenHeight = Screen.height,
			Graphics = GetSettingsDataForQuality(QualitySettings.GetQualityLevel())
		};
	}

	private void SetupURPFields()
	{
	}

	public void LoadSettings()
	{
		if (_tracker == null && _resources != null)
		{
			_tracker = _resources.GetData<GraphicsTracker>("GraphicsTracker");
		}
		if (settings == null) settings = DefaultSettings();
		ApplySettings(settings);
	}

	public void PrepSaveSettings()
	{
	}

	public void SaveSettings()
	{
	}

	public void SaveSettings(SavedSettings newSettings)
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
		if (newSettings == null) newSettings = DefaultSettings();
		settings = newSettings;
		if (settings == null) { m_AppliedSettings = true; return; }
		if (settings.ScreenWidth > 0 && settings.ScreenHeight > 0)
			Screen.SetResolution(settings.ScreenWidth, settings.ScreenHeight, settings.Fullscreen);
		else Screen.fullScreen = settings.Fullscreen;
		if (settings.Graphics != null)
		{
			QualitySettings.masterTextureLimit = Mathf.Clamp(2 - (int)settings.Graphics.TextureQuality, 0, 2);
			QualitySettings.anisotropicFiltering = settings.Graphics.AnisotropicFiltering ? AnisotropicFiltering.Enable : AnisotropicFiltering.Disable;
			QualitySettings.vSyncCount = settings.Graphics.VSync ? 1 : 0;
			Application.targetFrameRate = settings.Graphics.FramerateCap > 0 ? settings.Graphics.FramerateCap : -1;
		}
		m_AppliedSettings = true;
		Action<GraphicsSettings> callback = m_GFXSettingsUpdate;
		if (callback != null) callback(settings.Graphics);
	}

	private static void SetURPField(FieldInfo field, object asset, object value)
	{
	}

	public GraphicsSettings GetSettingsDataForQuality(int qualityValue)
	{
		if (_tracker == null && _resources != null) _tracker = _resources.GetData<GraphicsTracker>("GraphicsTracker");
		if (_tracker == null || _tracker.Settings == null || _tracker.Settings.Count == 0) return null;
		int index = Mathf.Clamp(qualityValue, 0, _tracker.Settings.Count - 1);
		GraphicsQualityProfile profile = _tracker.Settings[index];
		if (profile == null) return null;
		switch (Application.platform)
		{
			case RuntimePlatform.OSXPlayer: return profile.Mac ?? profile.PC;
			case RuntimePlatform.LinuxPlayer: return profile.Linux ?? profile.PC;
			case RuntimePlatform.PS4: return profile.PS4 ?? profile.PC;
			case RuntimePlatform.XboxOne: return profile.XboxOne ?? profile.PC;
			case RuntimePlatform.Switch: return profile.Switch ?? profile.PC;
			default: return profile.PC ?? profile.Mac ?? profile.Linux;
		}
	}
}
