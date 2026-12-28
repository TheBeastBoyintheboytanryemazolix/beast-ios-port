using UnityEngine.Networking;

namespace GB.Networking.Objects
{
	public class NetCostumeArticle : MessageBase
	{
		public ushort ItemId;

		public ushort ColorId;

		public NetCostumeArticle()
		{
		}

		public NetCostumeArticle(ushort itemID, ushort colorId = 0)
		{
			ItemId = itemID;
			ColorId = colorId;
		}

		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(ItemId);
			writer.Write(ColorId);
		}

		public override void Deserialize(NetworkReader reader)
		{
			ItemId = reader.ReadUInt16();
			ColorId = reader.ReadUInt16();
		}
	}
}
