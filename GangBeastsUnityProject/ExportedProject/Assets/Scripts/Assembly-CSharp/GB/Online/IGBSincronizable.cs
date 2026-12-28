using System.IO;

namespace GB.Online
{
	public interface IGBSincronizable
	{
		void EscribirEstado(BinaryWriter w);

		void LeerEstado(BinaryReader r);

		void RecibirEvento(int codigo, int a, float b);
	}
}
