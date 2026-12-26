using System.Collections.Generic;
using Stages._Prototype.Scripts;
using UnityEngine;

public class BuoyancyManager : MonoBehaviour
{
	private List<SimpleBuoyancy> simpleBuoyancies;

	private static BuoyancyManager instance;

	public List<Liquid> AllLiquidComponents;

	public List<Collider> AllLiquidColliders;

	private Dictionary<Collider, SimpleBuoyancyCollider> BuoyancyColliders;

	public static BuoyancyManager Instance => null;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void AddLiquid(Liquid liquid)
	{
	}

	public void RemoveLiquid(Liquid liquid)
	{
	}

	public void AddSimpleBuoyancy(SimpleBuoyancy simpleBuoyancy)
	{
	}

	public void RemoveSimpleBuoyancy(SimpleBuoyancy simpleBuoyancy)
	{
	}

	public void AddBuoyancyCollider(Collider physicsCollider, SimpleBuoyancyCollider buoyancyCollider)
	{
	}

	public void RemoveBuoyancyCollider(Collider physicsCollider)
	{
	}

	private void FixedUpdate()
	{
	}

	public SimpleBuoyancyCollider GetBuoyancyCollider(Collider collider)
	{
		return null;
	}
}
