using System.Collections.Generic;
using UnityEngine;

namespace GB.Networking.Environment
{
	public class NetRandomPickerTarget : MonoBehaviour
	{
		[SerializeField]
		private List<Component> ChildrenToDestroy;

		public void TriggerDestroy()
		{
		}

		public void TriggerSubDestroy()
		{
		}
	}
}
