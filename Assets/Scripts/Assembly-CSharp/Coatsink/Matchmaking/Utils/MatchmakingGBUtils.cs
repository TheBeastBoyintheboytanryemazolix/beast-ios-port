using System.Collections.Generic;
using Coatsink.Matchmaker.Data;
using GB.Networking;

namespace Coatsink.Matchmaking.Utils
{
	public static class MatchmakingGBUtils
	{
		public static int GetTotalPlayerCount(GBSessionData sessionData)
		{
			return 0;
		}

		public static List<GBPlayerData> CombineAllPlayers(List<MatchmakingTicketModel<GBGameData, object>> models)
		{
			return null;
		}

		public static HashSet<string> CombineUniqueMatchmakerPlayerIds(List<MatchmakingTicketModel<GBGameData, object>> models)
		{
			return null;
		}
	}
}
