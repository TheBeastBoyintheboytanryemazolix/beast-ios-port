using UnityEngine;

namespace GB.Canal
{
	public class GBLogoCanal : MonoBehaviour
	{
		public const string RutaLogo = "GBCanal/By204_Logo";

		public const string RutaLogoInicio = "GBCanal/Gatoperfil";

		public const string Url = "https://www.youtube.com/@By204-c1x";

		private static GBLogoCanal _instancia;

		private CanvasGroup _grupo;

		private bool _visible;

		private float _proxima;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		private void Construir(Texture logo)
		{
		}

		public static RectTransform LogoRedondo(RectTransform padre, Vector2 ancla, Vector2 pos, float lado, Texture logo)
		{
			return null;
		}

		private void Update()
		{
		}

		private static bool EnPantallaPrincipal()
		{
			return false;
		}
	}
}
