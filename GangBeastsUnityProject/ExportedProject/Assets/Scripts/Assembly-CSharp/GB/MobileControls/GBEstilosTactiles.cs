using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace GB.MobileControls
{
	public class GBEstilosTactiles : ScriptableObject
	{
		[Serializable]
		public class Icono
		{
			public int estilo;

			public string boton;

			public Texture2D textura;

			public Rect recorte;
		}

		public const int Clasico = 0;

		public const int Xbox = 1;

		public const int Cantidad = 2;

		public static readonly Color ColorXbox;

		private static Shader _shaderTinte;

		private static readonly Dictionary<int, Material> _tintes;

		public const string BaseJoystick = "StickBase";

		public const string BolaJoystick = "StickKnob";

		public const string PanelAcciones = "Pad";

		public const string Invocador = "Summon";

		public Icono[] iconos;

		private static GBEstilosTactiles _datos;

		private static bool _cargado;

		private readonly Dictionary<int, Sprite> _sprites;

		private readonly Dictionary<string, Sprite> _piezas;

		private static GBEstilosTactiles Datos => null;

		public static bool EsColorXbox(Color c)
		{
			return false;
		}

		public static Material Tinte(Color color)
		{
			return null;
		}

		public static string Nombre(int estilo, bool espanol)
		{
			return null;
		}

		public static Sprite Obtener(int estilo, GamepadButton boton)
		{
			return null;
		}

		public static Sprite Pieza(int estilo, string nombre)
		{
			return null;
		}

		private Sprite Crear(int estilo, Predicate<Icono> coincide)
		{
			return null;
		}
	}
}
