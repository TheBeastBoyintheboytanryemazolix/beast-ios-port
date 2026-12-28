using System;
using TMPro;
using UnityEngine;

namespace GB.Core.Loading
{
	public class GBPantallaCargaDatos : ScriptableObject
	{
		[Serializable]
		public class Fondo
		{
			public string mapa;

			public Texture textura;
		}

		[Serializable]
		public class Pictograma
		{
			public string nombre;

			public Texture textura;
		}

		public Fondo[] fondos;

		public Fondo[] miniaturas;

		public Pictograma[] pictogramas;

		public Texture controlesEs;

		public Texture controlesEn;

		public Texture vineta;

		public TMP_FontAsset fuente;

		public Color tinte;

		public Texture BuscarFondo(string mapa)
		{
			return null;
		}

		public Texture BuscarMiniatura(string mapa)
		{
			return null;
		}

		public Texture BuscarPictograma(string nombre)
		{
			return null;
		}
	}
}
