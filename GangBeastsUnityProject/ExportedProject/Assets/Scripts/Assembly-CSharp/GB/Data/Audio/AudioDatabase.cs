using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.Data.Audio
{
	public class AudioDatabase : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public struct Element
		{
			[SerializeField]
			public string key;

			[SerializeField]
			public AudioDatabaseItem audio;

			public Element(string keyValue, AudioDatabaseItem audioValue)
			{
				key = keyValue;
				audio = audioValue;
			}
		}

		public Dictionary<string, AudioDatabaseItem> Default;

		[SerializeField]
		private List<Element> _serializer;

		[SerializeField]
		private int _markers;

		public void OnBeforeSerialize()
		{
			_serializer = new List<Element>();
			if (Default == null) return;
			foreach (KeyValuePair<string, AudioDatabaseItem> pair in Default)
			{
				_serializer.Add(new Element(pair.Key, pair.Value));
			}
		}

		public void OnAfterDeserialize()
		{
			Default = new Dictionary<string, AudioDatabaseItem>(StringComparer.Ordinal);
			if (_serializer == null) return;
			for (int i = 0; i < _serializer.Count; i++)
			{
				Element element = _serializer[i];
				if (string.IsNullOrEmpty(element.key) || element.audio == null) continue;
				Default[element.key] = element.audio;
			}
		}
	}
}
