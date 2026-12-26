using System.Collections.Generic;
using UnityEngine;

public class TentacleSegmentManager : MonoBehaviour
{
	private const int k_TentacleSegmentPreAllocation = 170;

	private List<TentacleSegment> m_TentacleSegments;

	public static TentacleSegmentManager Instance { get; private set; }

	private void Awake()
	{
	}

	private void FixedUpdate()
	{
	}

	public void AddTentacleSegment(TentacleSegment tentacleSegment)
	{
	}

	public void RemoveTentacleSegment(TentacleSegment tentacleSegment)
	{
	}
}
