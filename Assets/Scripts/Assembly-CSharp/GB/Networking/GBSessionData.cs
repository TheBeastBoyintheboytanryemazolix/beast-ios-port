using System.Collections.Generic;
using Coatsink.Matchmaker.Data;
using Coatsink.Multiplay.Server;

namespace GB.Networking
{
	public class GBSessionData
	{
		public HashSet<string> MatchmakerPlayerIds;

		public ServerConfig.Config ServerConfig;

		public MatchmakingGameData MatchmakingGameData;

		public GBGameData GameData;

		public List<MatchmakingEncryptionModel> EncryptionModels;

		public bool EncryptionActive()
		{
			return false;
		}
	}
}
