using System.Collections.Generic;
using CoreNet.Objects;
using Femur;
using GB.Networking.Objects;
using UnityEngine;

public class DebugSandboxPanel : MonoBehaviour
{
	private class Entry
	{
		public Actor Actor;

		public NetBeast Beast;
	}

	private const string PLAYER_PREFAB = "Ectomorph/actor_humanoidMediumEctomorph";

	private const int AI_CONTROLLER_START = 200;

	private readonly List<Entry> _players;

	private readonly List<Entry> _ais;

	private bool _open;

	private bool _hud;

	private bool _god;

	private bool _showProps;

	private int _aiCounter;

	private bool _hasMark;

	private Vector3 _markedPoint;

	private Vector3 _startPosition;

	private Quaternion _startRotation;

	private Vector2 _scroll;

	private Vector2 _propsScroll;

	private string _status;

	private float _fps;

	private DebugCostumeEditor _costumeEditor;

	private DebugMapCamera _camera;

	private Actor MainPlayer => null;

	public Actor MainActor => null;

	public NetBeast MainBeast => null;

	public bool IsScreenPointOverPanel(Vector2 screenPoint)
	{
		return false;
	}

	public void Init(Actor boundActor, NetBeast beast)
	{
	}

	private void Update()
	{
	}

	private static void Clean(List<Entry> list)
	{
	}

	private static Vector3 GetPosition(Actor actor)
	{
		return default;
	}

	private static Vector3 GroundPointUnder(Actor actor)
	{
		return default;
	}

	private Vector3 FrontOfPlayer(float distance)
	{
		return default;
	}

	private static NetBeast MakeBeast(int controllerId, NetPlayer.PlayerType type, int gang)
	{
		return null;
	}

	private static GameObject Instantiatebeast(Vector3 position, Quaternion rotation)
	{
		return null;
	}

	private void SpawnHuman(int controllerId)
	{
	}

	private void SpawnAI()
	{
	}

	private void ClearAIs()
	{
	}

	private void Respawn()
	{
	}

	private void ReplaceActor(Entry entry, Vector3 position, Quaternion rotation)
	{
	}

	public void ReplaceMainPlayerInPlace()
	{
	}

	private static void Teleport(Actor actor, Vector3 target)
	{
	}

	private void OnGUI()
	{
	}

	private void DrawHud(float height)
	{
	}

	private static string Describe(string label, Actor actor)
	{
		return null;
	}

	private void OnDestroy()
	{
	}
}
