using TMPro;
using UnityEngine;

namespace GB.Canal
{
	public class GBAvisoLegal : MonoBehaviour
	{
		private const float Ignorar = 0.5f;

		private const float Fundido = 0.35f;

		private static GBAvisoLegal _instancia;

		private static bool _mostrado;

		private static readonly Color Amarillo;

		private CanvasGroup _grupo;

		private TextMeshProUGUI _pie;

		private float _tiempo;

		private bool _cerrando;

		private const float MaxPorFrame = 0.1f;

		private int _frames;

		private float _peorFrame;

		private float _inicioReal;

		public static bool Activo => false;

		public static void Mostrar()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		private void Construir()
		{
		}

		private static TMP_FontAsset Fuente()
		{
			return null;
		}

		private void Update()
		{
		}

		private void Registrar(string motivo)
		{
		}

		private static string AlgoPulsado()
		{
			return null;
		}

		private static TextMeshProUGUI Texto(RectTransform padre, string nombre, Vector2 pos, Vector2 tam, TMP_FontAsset fuente, float letra)
		{
			return null;
		}

		internal static T Hijo<T>(RectTransform padre, string nombre, Vector2 anclaMin, Vector2 anclaMax, Vector2 pos, Vector2 tam) where T : Component
		{
			return null;
		}
	}
}
