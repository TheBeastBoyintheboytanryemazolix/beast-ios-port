using UnityEngine.Networking;

namespace GB.Online
{
	public class GBMensajeEscena : MessageBase
	{
		public byte[] datos;

		public override void Serialize(NetworkWriter writer)
		{
		}

		public override void Deserialize(NetworkReader reader)
		{
		}
	}
}
