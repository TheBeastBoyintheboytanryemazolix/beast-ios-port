using System;
using UnityEngine;

namespace SuperGenius.Scripts.Fracture.Utilities
{
	[Serializable]
	public class ShardCollider
	{
		[SerializeField]
		private ShardColliderType _shardColliderType;

		[SerializeField]
		private PhysicsMaterial _physicMaterial;

		public void AddCollider(GameObject gameObject)
		{
		}

		private void AddBoxCollider(GameObject gameObject, PhysicsMaterial physicMaterial)
		{
		}

		private void AddSphereCollider(GameObject gameObject, PhysicsMaterial physicMaterial = null)
		{
		}

		private void AddMeshCollider(GameObject gameObject, bool convex, PhysicsMaterial physicMaterial = null)
		{
		}
	}
}
