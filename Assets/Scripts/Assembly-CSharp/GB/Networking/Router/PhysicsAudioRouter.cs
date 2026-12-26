using System.Collections.Generic;
using UnityEngine;

namespace GB.Networking.Router
{
	public class PhysicsAudioRouter : MonoBehaviour
	{
		[SerializeField]
		public List<PhysicsAudioData> registeredAudioData;

		public void RegisterEmitterData(PhysicsAudioData adding)
		{
		}

		public void UnregisterEmitterData(PhysicsAudioData adding)
		{
		}

		public void SendEmittionEvent(PhysicsAudioData data, int clip, bool hardImpact, Vector2 contactPos, float volume, float pitch)
		{
		}

		public void Rpc_TriggerAudio(int index, int clip, bool hardImpact, Vector2 contactPos, float volume, float pitch)
		{
		}
	}
}
