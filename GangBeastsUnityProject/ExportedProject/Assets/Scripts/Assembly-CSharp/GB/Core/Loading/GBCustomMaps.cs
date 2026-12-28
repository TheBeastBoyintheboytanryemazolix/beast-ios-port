using System;
using System.Collections.Generic;
using GB.Data.Loading;
using GB.Gamemodes;
using UnityEngine;

namespace GB.Core.Loading
{
	[CreateAssetMenu(fileName = "GBCustomMaps", menuName = "Gang Beasts/GB/Custom Maps")]
	public class GBCustomMaps : ScriptableObject
	{
		[Serializable]
		public class Map
		{
			[Tooltip("Clave del mapa (la que usa el menu y las rotaciones). Unica.")]
			public string key;

			public bool enabled;

			[Tooltip("Nombre en el menu (STAGE_<CLAVE>). Si esta vacio se usa la clave.")]
			public string displayName;

			public string displayNameSpanish;

			[Tooltip("Datos del mapa (spawn, audio, oleadas...). Lo que falte se toma del SceneData por defecto del juego.")]
			public SceneData sceneData;

			[Header("Editor")]
			[Tooltip("Escena editable que se carga en el editor.")]
			public string editorScenePath;

			[Tooltip("Catalogo relativo a StreamingAssets.")]
			[Header("Build (Addressables del mod)")]
			public string modCatalog;

			public string modSceneKey;

			[Header("Modos")]
			public GameModeEnum allowedModesLocal;

			public GameModeEnum allowedModesOnline;
		}

		public const string ResourcePath = "GBCustomMaps";

		public List<Map> maps;

		private static GBCustomMaps _instance;

		public const string MapaLibre = "StreetsRemake";

		public static GBCustomMaps Instance => null;

		public static bool LibreActivo => false;

		public static Map Find(string key)
		{
			return null;
		}

		public static bool EsMapaLibre(Map m)
		{
			return false;
		}

		public static bool Disponible(Map m)
		{
			return false;
		}

		public static string GetDisplayName(string stringKey, string localeCode)
		{
			return null;
		}

		public static void RegisterInConfig(GameModeSetupConfiguration config)
		{
		}
	}
}
