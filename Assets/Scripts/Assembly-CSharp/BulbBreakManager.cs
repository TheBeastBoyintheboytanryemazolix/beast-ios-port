using UnityEngine;

[SingularComponent]
public class BulbBreakManager : MonoBehaviour
{
	private static BulbBreakManager _instance;

	[SerializeField]
	private BulbBreakerStopOnJointBreak[] bulbs;

	private void Awake()
	{
	}

	public static void Break(int id)
	{
	}

	private void RpcBreak(int id)
	{
	}

	[ContextMenu("Fetch All Bulb Breaks")]
	private void FetchAllBulbBreaks()
	{
	}
}
