using System.Collections.Generic;
using GB.Data.Loading;
using GB.MobileControls;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GB.Movil
{
	public class GBInvocadorMovil : MonoBehaviour
	{
		private static GBInvocadorMovil _instancia;

		private const float LadoBoton = 92f;

		private const float AnchoCelda = 86f;

		private const float AltoCelda = 108f;

		private const float Hueco = 6f;

		private const float Margen = 20f;

		private static readonly Color Relleno;

		private static readonly Color RellenoPulsado;

		private static readonly Color AmarilloXbox;

		private static readonly Color RellenoXbox;

		private static readonly Color RellenoXboxPulsado;

		private CanvasGroup _grupo;

		private RectTransform _raiz;

		private RectTransform _barra;

		private RectTransform _contenido;

		private CanvasGroup _grupoBarra;

		private Image _fondoBarra;

		private Image _bordeBarra;

		private GameObject _fuera;

		private readonly List<CanvasGroup> _celdas;

		private SpawnList.SpawnInfo[] _lista;

		private bool _abierta;

		private float _t;

		private float _proximaComprobacion;

		private float _proximoUso;

		private int _idioma;

		private int _estilo;

		private int _colorCeldas;

		private TouchActionButton _boton;

		public static bool Disponible { get; private set; }

		private static bool EstiloXbox => false;

		private Color ColorDelBoton(bool xbox)
		{
			return default;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		private void Construir()
		{
		}

		private void Alternar()
		{
		}

		private void Abrir()
		{
		}

		private void Cerrar()
		{
		}

		private void RehacerCeldas()
		{
		}

		private static void Describir(SpawnList.SpawnInfo info, out string nombre, out GBIconosInvocador.Icono icono)
		{
			nombre = null;
			icono = default;
		}

		private void Invocar(int id)
		{
		}

		private static Vector3 PosicionDelante()
		{
			return default;
		}

		private void Update()
		{
		}

		private void Colocar()
		{
		}

		private static Rect ALocal(RectTransform r, float escala)
		{
			return default;
		}

		private static Rect Pantalla(RectTransform r)
		{
			return default;
		}

		private static bool DebeVerse()
		{
			return false;
		}

		private static RectTransform Rect(string nombre, Transform padre, Vector2 ancla, Vector2 pivote, Vector2 pos, Vector2 tam)
		{
			return null;
		}

		private static RectTransform Hijo(string nombre, RectTransform padre)
		{
			return null;
		}

		private static void Estirar(RectTransform r)
		{
		}

		private static Image Img(RectTransform r, Color color, Sprite sprite, bool raycast)
		{
			return null;
		}

		private static TextMeshProUGUI Texto(RectTransform r, string texto, float tam)
		{
			return null;
		}
	}
}
