using UnityEngine;
using UnityEngine.UI;

namespace GB.Core.Loading
{
	public static class GBPantallaCargaClasica
	{
		private class Pista
		{
			public string[] pictos;

			public string[] es;

			public string[] en;

			public Pista(string[] pictos, string[] es, string[] en)
			{
			}
		}

		private const string NombreCapa = "GB Consejos";

		private const string NombreVineta = "GB Vineta";

		private static readonly Color Amarillo;

		private static readonly Pista[] Consejos;

		private static GBPantallaCargaDatos _datos;

		private static bool _cargado;

		private static int _ultimo;

		private static GBPantallaCargaDatos Datos => null;

		public static Texture TexturaVineta => null;

		public static Texture Miniatura(string mapa)
		{
			return null;
		}

		public static string Clave(string nivel)
		{
			return null;
		}

		public static void Fondo(RawImage fondo, string nivel)
		{
		}

		public static void MostrarVineta(RawImage fondo, bool visible)
		{
		}

		private static RawImage Vineta(RawImage fondo, bool crear)
		{
			return null;
		}

		public static void Consejo(Transform zona, string nivel, string modo, Component titulo, Component subtitulo)
		{
		}

		private static void Mostrar(Component c, bool visible)
		{
		}

		private static T Hijo<T>(RectTransform padre, string nombre, Vector2 pos, Vector2 tam) where T : Component
		{
			return null;
		}

		private static void Estirar(RectTransform r)
		{
		}
	}
}
