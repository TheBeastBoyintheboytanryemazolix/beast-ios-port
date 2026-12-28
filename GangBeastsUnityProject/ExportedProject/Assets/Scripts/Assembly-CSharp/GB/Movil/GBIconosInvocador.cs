using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.Movil
{
	public static class GBIconosInvocador
	{
		public enum Icono
		{
			Empujar = 0,
			Atraer = 1,
			Pelota = 2,
			PelotaGrande = 3,
			Caja = 4,
			Contenedor = 5,
			Boneloaf = 6,
			Confeti = 7,
			Bot = 8,
			BotGrande = 9,
			BotPequeno = 10
		}

		private const int Lado = 96;

		private static readonly Dictionary<Icono, Sprite> _cache;

		public static Sprite Obtener(Icono icono)
		{
			return null;
		}

		private static Func<Vector2, float> Forma(Icono icono)
		{
			return null;
		}

		private static float Bestia(Vector2 p, float escala)
		{
			return 0f;
		}

		private static float Circulo(Vector2 p, float r)
		{
			return 0f;
		}

		private static float Caja(Vector2 p, Vector2 mitad, float radio)
		{
			return 0f;
		}

		private static float Capsula(Vector2 p, Vector2 a, Vector2 b, float r)
		{
			return 0f;
		}

		private static Vector2 Rotar(Vector2 p, float a)
		{
			return default;
		}

		private static float Union(params float[] d)
		{
			return 0f;
		}
	}
}
