using UnityEngine;

public class SingletonHelper
{
	private static bool _quitting;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
	}

	public static void OnQuitting()
	{
	}

	public static T GetSingleton<T>(bool logError) where T : Object
	{
		return null;
	}

	public static T GetSingleton<T>() where T : Object
	{
		return null;
	}

	public static T[] FindObjectsOfType<T>() where T : Object
	{
		return null;
	}

	public static T[] FindObjectsOfTypeAll<T>() where T : Object
	{
		return null;
	}
}
