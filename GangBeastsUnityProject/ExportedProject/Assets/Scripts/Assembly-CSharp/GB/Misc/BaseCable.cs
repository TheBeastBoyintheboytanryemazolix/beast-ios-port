using System.Runtime.CompilerServices;
using Femur;
using UnityEngine;

namespace GB.Misc
{
	public class BaseCable : MonoBehaviour
	{
		public delegate void BeastAction(Actor beast);

		[CompilerGenerated]
		private BeastAction m_OnBreak;

		private bool _jointBroken;

		[CompilerGenerated]
		private BeastAction m_OnBreak;

		public event BeastAction OnBreak
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public bool IsJointBroken()
		{
			return false;
		}

		protected void TriggerJointBreakEvent(Actor beast)
		{
		}
	}
}
