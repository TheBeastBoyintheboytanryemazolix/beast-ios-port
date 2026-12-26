using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Femur;
using UnityEngine;
using UnityEngine.UI;

public class TheHill : MonoBehaviour
{
	public delegate void HillTickHandler(TheHill hill, Actor hillOwner);

	public Text countText;

	private Dictionary<Actor, int> playersInTheHill;

	private float tickTimer;

	private Actor currentOwner;

	private Material targetMaterial;

	private Color targetColor;

	private int hillCount;

	[CompilerGenerated]
	private static HillTickHandler m_OnHillTick;

	public Color NetworktargetColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int NetworkhillCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static event HillTickHandler OnHillTick
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	public void OnTriggerEnter(Collider col)
	{
	}

	public void OnTriggerExit(Collider col)
	{
	}

	private void UpdateOwner()
	{
	}

	public void UpdateCount(int newCount)
	{
	}

	private void Update()
	{
	}
}
