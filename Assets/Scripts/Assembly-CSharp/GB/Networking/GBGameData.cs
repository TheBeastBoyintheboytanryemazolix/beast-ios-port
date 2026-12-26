using System.Collections.Generic;

namespace GB.Networking
{
	public class GBGameData
	{
		public string MapName;

		public string GameMode;

		public int NumberOfWins;

		public int StageTimeLimit;

		public List<GBPlayerData> Players { get; set; }
	}
}
