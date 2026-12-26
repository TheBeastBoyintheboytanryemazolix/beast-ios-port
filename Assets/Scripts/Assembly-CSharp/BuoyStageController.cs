using UnityEngine;

public class BuoyStageController : MonoBehaviour
{
	private BuoyStageMechanics[] _iceChunks;

	private int index;

	public int Networkindex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private int BreakCheck()
	{
		return 0;
	}

	[ContextMenu("Break all")]
	private void BreakAll()
	{
	}
}
