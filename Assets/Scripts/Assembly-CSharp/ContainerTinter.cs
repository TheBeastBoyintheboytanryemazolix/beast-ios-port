using UnityEngine;

public class ContainerTinter : MonoBehaviour
{
	public Material materialA;

	public Material materialB;

	public Color[] colors;

	public Color selectedColour;

	public int seedModifier;

	public Color NetworkselectedColour
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	private void SetColour(Color newColour)
	{
	}
}
