using UnityEngine;

namespace CoreNet.Environment.Fracturing
{
	public class NetFractureRouter : MonoBehaviour
	{
		[SerializeField]
		private NetFractureSync[] FractureSyncs;

		public void AlertFracture(NetFractureSync sync, Vector3 centre, float force)
		{
		}

		public void Rpc_TriggerClientsideFracture(int fractureIndex, Vector3 centre, float force)
		{
		}
	}
}
