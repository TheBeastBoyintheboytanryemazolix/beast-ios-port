using System.Collections.Generic;
using Cinemachine;
using Femur;
using GB.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(32000)]
public class DebugMapCamera : MonoBehaviour
{
	public enum Mode
	{
		FollowPlayer = 0,
		Group = 1,
		Free = 2,
		Cinemachine = 3
	}

	private enum KeyAction
	{
		FreeForward = 0,
		FreeBack = 1,
		FreeLeft = 2,
		FreeRight = 3,
		FreeUp = 4,
		FreeDown = 5,
		FreeFast = 6,
		OrbitLeft = 7,
		OrbitRight = 8,
		PitchUp = 9,
		PitchDown = 10,
		ZoomIn = 11,
		ZoomOut = 12,
		NextMode = 13
	}

	private static readonly Key[] DefaultKeys;

	private static readonly string[] KeyLabels;

	private static readonly string[] ModeNames;

	private const string PREFS = "DebugMapCamera.";

	public Mode mode;

	[Header("Seguir / Grupo")]
	public float distance;

	public float pitch;

	public float yaw;

	public float heightOffset;

	public float smoothTime;

	public float orbitSpeed;

	public float groupSpreadFactor;

	public bool includeAIInGroup;

	[Header("Libre")]
	public float freeSpeed;

	public float freeFastMultiplier;

	public float lookSensitivity;

	public bool freezePlayerInFreeMode;

	private Camera _camera;

	private Scene _scene;

	private readonly List<CinemachineBrain> _disabledBrains;

	private readonly List<GangBeastsInputControls> _frozen;

	private readonly Key[] _keys;

	private int _rebinding;

	private bool _showKeys;

	private Vector3 _smoothedFocus;

	private Vector3 _focusVelocity;

	private bool _hasFocus;

	private Vector3 _freePosition;

	private float _freeYaw;

	private float _freePitch;

	private DebugMapCameraController _cinemachineController;

	private DebugSandboxPanel _panel;

	private string _status;

	private readonly List<Actor> _sceneHumans;

	private float _sceneScanTimer;

	private float _brainCheckTimer;

	public Camera ControlledCamera => null;

	public void Init(Scene debugScene)
	{
	}

	private static Camera FindGameCamera()
	{
		return null;
	}

	private static void DisableOtherSceneCameras(Scene scene, Camera keep)
	{
	}

	private void ApplyLevelCullingMask()
	{
	}

	public void SetMode(Mode newMode, bool force = false)
	{
	}

	private bool SceneHasVirtualCamera()
	{
		return false;
	}

	private void DisableBrains()
	{
	}

	private void RestoreBrains()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdateOrbitInput(float dt)
	{
	}

	private void UpdateFollow(float dt)
	{
	}

	private void UpdateFree(float dt)
	{
	}

	private static float NormalizePitch(float x)
	{
		return 0f;
	}

	private bool TryGetFocus(bool group, out Vector3 focus, out float spread)
	{
		focus = default;
		spread = default;
		return false;
	}

	private void AddPoints(List<Actor> actors, List<Vector3> points)
	{
	}

	private Actor FindMainPlayer()
	{
		return null;
	}

	private static bool TryGetPoint(Actor actor, out Vector3 point)
	{
		point = default;
		return false;
	}

	private void FreezePlayers()
	{
	}

	private void UnfreezePlayers()
	{
	}

	private bool Held(KeyAction action)
	{
		return false;
	}

	private bool Pressed(KeyAction action)
	{
		return false;
	}

	private float Axis(KeyAction positive, KeyAction negative)
	{
		return 0f;
	}

	private void CaptureRebind(Keyboard keyboard)
	{
	}

	private static string KeyName(Key key)
	{
		return null;
	}

	private void ResetKeys()
	{
	}

	private void LoadSettings()
	{
	}

	private void SaveSettings()
	{
	}

	private bool PointerOverPanel(Mouse mouse)
	{
		return false;
	}

	public void DrawPanelSection()
	{
	}

	private static float LabeledSlider(string label, float value, float min, float max)
	{
		return 0f;
	}
}
