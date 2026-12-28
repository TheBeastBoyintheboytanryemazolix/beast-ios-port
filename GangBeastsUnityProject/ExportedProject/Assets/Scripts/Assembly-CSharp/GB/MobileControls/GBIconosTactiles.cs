using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.MobileControls
{
	public static class GBIconosTactiles
	{
		private const int Tam = 128;

		private static readonly Dictionary<string, Sprite> _cache;

		private static readonly Dictionary<Sprite, Func<float, float, float>> _formas;

		private static readonly Dictionary<(int, int, int, int, int), Sprite> _botones;

		private const int TamBoton = 256;

		public static Sprite Salto => null;

		public static Sprite Puno => null;

		public static Sprite Agarrar => null;

		public static Sprite Patada => null;

		public static Sprite Cabezazo => null;

		public static Sprite PatadaPie => null;

		public static Sprite Tumbado => null;

		public static Sprite CabezazoImpacto => null;

		public static Sprite Mover => null;

		public static Sprite Correr => null;

		public static Sprite BotonXbox(Sprite alTocar, Sprite alMantener, Color relleno, Color borde, float grosor)
		{
			return null;
		}

		private static int Empaquetar(Color c)
		{
			return 0;
		}

		private static Sprite Obtener(string clave, Func<float, float, float> forma)
		{
			return null;
		}

		private static float Min(params float[] d)
		{
			return 0f;
		}

		private static float Circulo(float x, float y, float cx, float cy, float r)
		{
			return 0f;
		}

		private static float Capsula(float x, float y, float ax, float ay, float bx, float by, float r)
		{
			return 0f;
		}

		private static float Caja(float x, float y, float cx, float cy, float hx, float hy, float r)
		{
			return 0f;
		}

		private static float Triangulo(float x, float y, float ax, float ay, float bx, float by, float cx, float cy)
		{
			return 0f;
		}

		private static float Segmento(float x, float y, float ax, float ay, float bx, float by)
		{
			return 0f;
		}

		private static float Cruz(float ax, float ay, float bx, float by)
		{
			return 0f;
		}
	}
}
