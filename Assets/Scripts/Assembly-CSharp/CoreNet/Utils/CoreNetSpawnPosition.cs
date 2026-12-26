using UnityEngine;

namespace CoreNet.Utils
{
	public abstract class CoreNetSpawnPosition : MonoBehaviour
	{
		protected bool _locked;

		public virtual bool Locked
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public virtual Vector3 Position => default;

		public virtual Quaternion Rotation => default;
	}
}
