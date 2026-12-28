using UnityEngine;

public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
	protected static T _Instance;

	public static T Instance
	{
		get
		{
			if (_Instance == null)
			{
				_Instance = UnityEngine.Object.FindObjectOfType<T>();
			}
			return _Instance;
		}
	}

	public static T GetInstance(bool logError)
	{
		T instance = Instance;
		if (instance == null && logError)
		{
			Debug.LogError("No active instance of " + typeof(T).FullName + " exists in the scene.");
		}
		return instance;
	}

	public static bool HasInstance()
	{
		return Instance != null;
	}
}
