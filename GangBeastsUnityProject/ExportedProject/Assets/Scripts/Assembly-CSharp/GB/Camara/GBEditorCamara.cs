using System;
using System.Collections.Generic;
using GB.Movil;
using TMPro;
using UnityEngine;

namespace GB.Camara
{
	public class GBEditorCamara : MonoBehaviour
	{
		private static readonly Color Etiqueta;

		private static readonly Color Gris;

		private GBCamarasInteriores _sistema;

		private CanvasGroup _grupo;

		private RectTransform _raiz;

		private RectTransform _botonAbrir;

		private RectTransform _panel;

		private RectTransform _filas;

		private TextMeshProUGUI _estado;

		private readonly List<Action> _refrescos;

		private int _seleccion;

		private bool _vistaPrevia;

		private int _seccion;

		private bool _verZona;

		private bool _espanol;

		public static GBEditorCamara Crear(GBCamarasInteriores sistema)
		{
			return null;
		}

		private string T(string espanol, string ingles)
		{
			return null;
		}

		private void Construir()
		{
		}

		private void Update()
		{
		}

		private void Abrir()
		{
		}

		private void Cerrar()
		{
		}

		private GBCamarasInteriores.Interior InteriorSeleccionado()
		{
			return null;
		}

		private string NombreSeleccion()
		{
			return null;
		}

		private void Reconstruir()
		{
		}

		private void Refrescar()
		{
		}

		private void FilaZoom(Func<float> leer, Action<float> poner, float y)
		{
		}

		private void FilasRotacion(Func<Vector3> leer, Action<Vector3> poner, ref float y, float paso)
		{
		}

		private static float Redondear(float v, float paso)
		{
			return 0f;
		}

		private static string Grados(float g)
		{
			return null;
		}

		private static string Metros(float m)
		{
			return null;
		}

		private void Selector(RectTransform padre, string titulo, float y, Func<string> valor, Action<int> cambiar, bool refrescarTodo = true)
		{
		}

		private void Interruptor(RectTransform padre, string titulo, float y, Func<bool> valor, Action<bool> poner)
		{
		}

		private void BotonRepetir(RectTransform padre, string texto, Vector2 pos, Action accion)
		{
		}

		private GBTextoBoton BotonTexto(RectTransform padre, string texto, float tam, Vector2 pos, Vector2 caja, Action alPulsar)
		{
			return null;
		}

		private static TextMeshProUGUI Texto(RectTransform padre, string texto, float tam, Vector2 pos, Vector2 caja, TextAlignmentOptions alineacion, Color color)
		{
			return null;
		}

		private static RectTransform Rect(string nombre, Transform padre)
		{
			return null;
		}
	}
}
