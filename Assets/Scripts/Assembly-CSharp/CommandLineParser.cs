using System.Collections.Generic;

public class CommandLineParser
{
	private static Dictionary<string, string> _CommandLineOptions;

	private static CommandLineParser _Instance;

	public static CommandLineParser Instance => null;

	private CommandLineParser()
	{
	}

	public Dictionary<string, string> GetCommandLineOptions()
	{
		return null;
	}

	public bool KeyExists(string arg)
	{
		return false;
	}

	public string GetValueForKey(string arg, bool logging = true)
	{
		return null;
	}
}
