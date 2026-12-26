using System.Collections.Generic;
using Cinemachine;
using Femur;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-31000)]
public class DebugMapCameraController : MonoBehaviour
{
	private const float HUMAN_WEIGHT = 1f;

	private const float HUMAN_RADIUS = 1f;

	private const float AI_WEIGHT = 0.5f;

	private const float AI_RADIUS = 0.6f;

	private const float REFRESH_INTERVAL = 0.2f;

	private CinemachineVirtualCamera _vcam;

	private CinemachineTargetGroup _group;

	private float _timer;

	public void Init(Scene debugScene)
	{
	}

	private void Update()
	{
	}

	private void RefreshTargets()
	{
	}

	private static void CollectActors(List<Actor> actors, List<CinemachineTargetGroup.Target> targets)
	{
	}

	private static CinemachineVirtualCamera FindVirtualCamera(Scene scene)
	{
		return null;
	}

	private static void DisableDuplicateCameras(Scene scene)
	{
	}
}
