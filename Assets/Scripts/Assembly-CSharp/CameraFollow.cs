using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	[Header("Objetivo")]
	[SerializeField]
	private Transform target;

	[Header("Configuración de Posición")]
	[SerializeField]
	private Vector3 offset;

	[SerializeField]
	private float smoothSpeed;

	[Header("Control de Rotación")]
	[SerializeField]
	private float mouseSensitivity;

	[SerializeField]
	private float minPitch;

	[SerializeField]
	private float maxPitch;

	private float currentYaw;

	private float currentPitch;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}
}
