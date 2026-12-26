using System.Collections.Generic;
using UnityEditor.PostProcessing;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class GraphicsEffects : MonoBehaviour
{
	private struct AmbientOriginal
	{
		public AmbientMode Mode;

		public float Intensity;

		public float Reflection;

		public Color Sky;

		public Color Equator;

		public Color Ground;
	}

	private struct LightOriginal
	{
		public float Intensity;

		public float ShadowStrength;

		public LightShadows Shadows;
	}

	private struct MapLighting
	{
		public float Ambient;

		public float Fill;

		public float Main;

		public float Local;

		public float Exposure;

		public MapLighting(float ambient, float fill, float main, float local, float exposure)
		{
			Ambient = 0f;
			Fill = 0f;
			Main = 0f;
			Local = 0f;
			Exposure = 0f;
		}
	}

	private static readonly MapLighting DefaultMapLighting;

	private static readonly Dictionary<string, MapLighting> MapLightingByScene;

	private static readonly float[] AmbientScale;

	private static readonly float[] ReflectionScale;

	private static readonly float[] FillLightScale;

	private static GraphicsEffects _instance;

	private Volume _volume;

	private VolumeProfile _profile;

	private UnityEngine.Rendering.Universal.Tonemapping _tonemapping;

	private ColorAdjustments _colorAdjustments;

	private ShadowsMidtonesHighlights _shadowsMidtones;

	private UnityEngine.Rendering.Universal.Bloom _bloom;

	private Vignette _vignette;

	private FilmGrain _grain;

	private ChromaticAberration _chromatic;

	private UnityEngine.Rendering.Universal.DepthOfField _depthOfField;

	private bool _postProcessing;

	private bool _needsCameraPost;

	private int _shadowContrast;

	private float _cameraTimer;

	private bool _warnedNoSSAO;

	private readonly Dictionary<int, AmbientOriginal> _ambientByScene;

	private readonly Dictionary<Light, LightOriginal> _lights;

	private readonly List<Light> _deadLights;

	private readonly Dictionary<Light, float> _localIntensities;

	private float _appliedLocalScale;

	private static readonly int[] LocalShadowBudget;

	private const int PointShadowCost = 4;

	private readonly Dictionary<Light, LightShadows> _localLights;

	private readonly List<KeyValuePair<float, Light>> _localCandidates;

	private readonly Plane[] _frustum;

	private int _localShadowLevel;

	private float _localTimer;

	private float _localCollectTimer;

	public static GraphicsEffects Instance => null;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void Apply(UnityEditor.PostProcessing.GraphicsSettings graphics, bool postProcessing, int shadowContrast)
	{
	}

	private void BuildVolume()
	{
	}

	private void Update()
	{
	}

	public void SetLocalLightShadows(int level)
	{
	}

	private void CollectLocalLights()
	{
	}

	private void UpdateLocalLightShadows()
	{
	}

	private void ApplyCameras()
	{
	}

	private void SetupCamera(Camera camera)
	{
	}

	private void SetAmbientOcclusion(bool enabled)
	{
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private void OnActiveSceneChanged(Scene previous, Scene next)
	{
	}

	private void CaptureOriginals()
	{
	}

	private MapLighting GetMapLighting(int level)
	{
		return default;
	}

	private void ApplyLighting()
	{
	}

	private Light FindMainLight()
	{
		return null;
	}
}
