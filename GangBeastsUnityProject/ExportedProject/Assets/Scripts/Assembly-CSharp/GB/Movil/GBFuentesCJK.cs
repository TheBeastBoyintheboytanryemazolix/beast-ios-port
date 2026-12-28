using TMPro;
using UnityEngine;

namespace GB.Movil
{
	public static class GBFuentesCJK
	{
		private static readonly string[] Idiomas;

		private static bool _negraPedida;

		private static bool _boldPedida;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Iniciar()
		{
		}

		private static void Falta(int unicode, int indice, string texto, TMP_FontAsset fuente, TMP_Text componente)
		{
		}

		public static void Cargar(bool bold)
		{
		}

		private static void Enganchar(bool bold, TMP_FontAsset[] cjk)
		{
		}

		private static bool EsCJK(int u)
		{
			return false;
		}
	}
}
