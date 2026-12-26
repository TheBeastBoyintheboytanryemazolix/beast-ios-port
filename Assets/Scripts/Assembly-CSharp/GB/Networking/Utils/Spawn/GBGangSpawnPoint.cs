using System;
using UnityEngine;

namespace GB.Networking.Utils.Spawn
{
	public class GBGangSpawnPoint : GBMultiSpawnPoint
	{
		[Serializable]
		private struct Options
		{
			public Vector3 offset;

			public Vector3 rotation;

			public Options(Vector3 _offset, Vector3 _rotation)
			{
				offset = default;
				rotation = default;
			}
		}

		[SerializeField]
		private Options[] _options;

		public override bool Locked => false;

		public override int Size => 0;

		public void SetOffsets(Vector3[] offsets)
		{
		}

		protected override Vector3 ResultingPosition(int i)
		{
			return default;
		}

		protected override Quaternion ResultingRotation(int i)
		{
			return default;
		}
	}
}
