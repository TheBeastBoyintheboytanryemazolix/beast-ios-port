using UnityEngine;

namespace GB.DebugTools
{
	[RequireComponent(typeof(Camera))]
	public class GBDebugCamera : MonoBehaviour
	{
		public Transform target;

		public bool follow;

		[Header("Seguimiento")]
		public Vector3 targetOffset;

		public float distance;

		public float yaw;

		public float pitch;

		public float smoothing;

		public float orbitSpeed;

		public float zoomSpeed;

		[Header("Libre")]
		public float flySpeed;

		[Header("Lente")]
		public float fieldOfView;

		private Camera _camera;

		private Vector3 _smoothedTarget;

		public Camera Camera => null;

		public bool BlocksPlayerInput => false;

		public Vector3 FlatForward => default;

		private void Awake()
		{
		}

		public void ResetView()
		{
		}

		public void SnapToTarget()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
