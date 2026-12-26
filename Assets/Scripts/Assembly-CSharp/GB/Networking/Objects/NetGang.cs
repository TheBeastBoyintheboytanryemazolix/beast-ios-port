using CoreNet.Objects;
using UnityEngine;
using UnityEngine.Networking;

namespace GB.Networking.Objects
{
	public class NetGang : NetObject
	{
		public int GangID;

		public Color GangColor;

		public int GangMapScore;

		public int GangPlaylistScore;

		public NetGang()
		{
		}

		public NetGang(int gangId, Color gangColor, int startingScore)
		{
		}

		public override void Serialize(NetworkWriter writer)
		{
		}

		public override void Deserialize(NetworkReader reader)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
