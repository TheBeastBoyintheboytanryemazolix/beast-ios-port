namespace GB.Gamemodes
{
	public static class GBExtraModes
	{
		public const string PrefKey = "GB.ExtraModesEnabled";

		public const GameModeEnum Modes = GameModeEnum.KingOfTheHill | GameModeEnum.CaptureTheFlag | GameModeEnum.Rumble | GameModeEnum.BigFight;

		public static bool Enabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
