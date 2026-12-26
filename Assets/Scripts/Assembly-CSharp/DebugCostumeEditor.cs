using System.Collections.Generic;
using Costumes;
using Femur;
using GB.Networking.Objects;
using UnityEngine;

public class DebugCostumeEditor : MonoBehaviour
{
	private DebugSandboxPanel _panel;

	private bool _open;

	private bool _autoApply;

	private Vector2 _scroll;

	private string _status;

	private NetBeast _loadedFor;

	private readonly Dictionary<CostumeParts, List<CostumeObject>> _items;

	private readonly List<CostumeParts> _partOrder;

	private readonly Dictionary<CostumeParts, int> _selection;

	private readonly Dictionary<CostumeParts, int> _tint;

	private Color _primary;

	private Color _secondary;

	private Actor.Voice _voice;

	private const int PLAYER_VOICES = 12;

	public void Init(DebugSandboxPanel panel)
	{
	}

	public void Toggle()
	{
	}

	private void Update()
	{
	}

	private bool EnsureLoaded()
	{
		return false;
	}

	private CostumeObject Current(CostumeParts part)
	{
		return null;
	}

	private string DisabledBy(CostumeParts part)
	{
		return null;
	}

	private void Step(CostumeParts part, int direction)
	{
	}

	private void StepTint(CostumeParts part, int direction, int range)
	{
	}

	private CostumeSaveEntry BuildEntry()
	{
		return null;
	}

	private void Changed(bool recreate)
	{
	}

	private void ApplyColoursLive()
	{
	}

	private void Apply()
	{
	}

	private void Randomize()
	{
	}

	private void ResetAll()
	{
	}

	private void OnGUI()
	{
	}

	private void DrawPartRow(CostumeParts part)
	{
	}

	private void DrawSwatches()
	{
	}

	private Color DrawRgb(Color colour, string id)
	{
		return default;
	}
}
