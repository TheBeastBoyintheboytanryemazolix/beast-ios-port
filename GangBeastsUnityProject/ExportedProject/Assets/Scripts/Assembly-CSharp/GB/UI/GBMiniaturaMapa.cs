using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GB.UI
{
	public class GBMiniaturaMapa : MonoBehaviour
	{
		private const float Alto = 300f;

		private const float Separacion = 64f;

		private static readonly Color Dorado;

		private static readonly Color Borde;

		private Transform _fila;

		private GameObject _raiz;

		private RawImage _foto;

		private List<string> _random;

		private bool _esRandom;

		private bool _hayImagen;

		private int _indice;

		private float _proximo;

		private float _proximoAjuste;

		private float _altoActual;

		private string _ultimaClave;

		public static GBMiniaturaMapa Crear(Transform fila)
		{
			return null;
		}

		private static RectTransform Capa(string nombre, Transform padre, float margen, Color color)
		{
			return null;
		}

		private void Construir(RectTransform filaRt)
		{
		}

		public void Mostrar(string mapa, List<string> todos)
		{
		}

		private void Poner(string mapa)
		{
		}

		private void AjustarAlto()
		{
		}

		private void AjustarRecorte(Texture t)
		{
		}

		private void Update()
		{
		}
	}
}
