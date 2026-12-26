using CoreNet.StateSync.Routers.Mappings;
using CoreNet.StateSync.Syncs;
using UnityEngine;

namespace CoreNet.StateSync.Routers
{
	public class TransformSyncRouter : BaseSyncRouter
	{
		private short _PositionX;

		private short _PositionY;

		private short _PositionZ;

		private short _RotationX;

		private short _RotationY;

		private short _RotationZ;

		private short _ScaleX;

		private short _ScaleY;

		private short _ScaleZ;

		public static float DefaultSyncRange;

		public bool CustomSyncRange;

		[Tooltip("Larger ranges will be of lower networked fidelity")]
		public float SyncRange;

		protected Vector3 _PrevPosition;

		protected Vector3 _PrevRotation;

		protected Vector3 _PrevScale;

		protected SyncMapping _PositionMapping;

		protected SyncMapping _RotationMapping;

		protected SyncMapping _ScaleMapping;

		protected Vector3 eulAngStorage;

		protected Vector3 scaleStorage;

		protected Vector3 reconPosStorage;

		protected Vector3 reconScaleStorage;

		public short PositionX
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short PositionY
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short PositionZ
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short RotationX
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short RotationY
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short RotationZ
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short ScaleX
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short ScaleY
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short ScaleZ
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_PositionX
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_PositionY
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_PositionZ
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_RotationX
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_RotationY
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_RotationZ
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_ScaleX
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_ScaleY
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public short Network_ScaleZ
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected override void InitMappings()
		{
		}

		protected override BaseSync GetSync()
		{
			return null;
		}

		public void ForceSync()
		{
		}

		protected override void CalculateMappings()
		{
		}

		protected override void UpdateState()
		{
		}

		protected virtual void CalculatePositionMappings(Vector3 position)
		{
		}

		protected virtual void CalculateRotationMappings(Quaternion rotation)
		{
		}

		protected void CalculateScaleMappings(Vector3 scale)
		{
		}

		protected virtual Vector3 GetRecontructedPosition()
		{
			return default;
		}

		protected virtual Vector3 GetReconstructedScale()
		{
			return default;
		}

		protected virtual Quaternion GetRecontructedRotation()
		{
			return default;
		}
	}
}
