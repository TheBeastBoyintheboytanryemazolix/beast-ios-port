using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace GB.Data.Loading
{
	internal static class NetObjectRegistery
	{
		private static List<GameObject> _objects;

		private static List<int> _counter;

		static NetObjectRegistery()
		{
			_objects = new List<GameObject>();
			_counter = new List<int>();
		}

		public static void Reregister()
		{
			if (_objects == null || _counter == null) return;
			for (int i = 0; i < _objects.Count; i++)
			{
				GameObject prefab = _objects[i];
				if (prefab != null) ClientScene.RegisterPrefab(prefab);
			}
		}

		public static void Register(GameObject register)
		{
			if (register == null) return;
			if (_objects == null) _objects = new List<GameObject>();
			if (_counter == null) _counter = new List<int>();
			int index = _objects.IndexOf(register);
			if (index >= 0)
			{
				_counter[index]++;
				return;
			}
			_objects.Add(register);
			_counter.Add(1);
			ClientScene.RegisterPrefab(register);
		}

		public static void Unregister(GameObject register)
		{
			if (register == null || _objects == null || _counter == null) return;
			int index = _objects.IndexOf(register);
			if (index < 0) return;
			_counter[index]--;
			if (_counter[index] > 0) return;
			_objects.RemoveAt(index);
			_counter.RemoveAt(index);
			ClientScene.UnregisterPrefab(register);
		}

		public static string DebugInfo()
		{
			if (_objects == null || _counter == null || _objects.Count == 0) return string.Empty;
			StringBuilder builder = new StringBuilder();
			for (int i = 0; i < _objects.Count; i++)
			{
				GameObject prefab = _objects[i];
				builder.Append(prefab != null ? prefab.name : "<destroyed>");
				builder.Append(" x");
				builder.Append(i < _counter.Count ? _counter[i] : 0);
				if (i + 1 < _objects.Count) builder.AppendLine();
			}
			return builder.ToString();
		}
	}
}
