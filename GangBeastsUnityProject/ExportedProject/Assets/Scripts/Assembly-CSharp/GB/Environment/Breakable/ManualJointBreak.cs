using System.Runtime.CompilerServices;
using UnityEngine;

namespace GB.Environment.Breakable
{
	public class ManualJointBreak : MonoBehaviour, IBreakable
	{
		[SerializeField]
		private Joint _joint;

		[CompilerGenerated]
		private IBreakable.BreakableEvent m_OnBroken;

		public bool IsBroken => false;

		public event IBreakable.BreakableEvent OnBroken
		{
			add
			{
			}
			remove
			{
			}
		}

		public void Awake()
		{
		}

		public void Break()
		{
		}
	}
}
