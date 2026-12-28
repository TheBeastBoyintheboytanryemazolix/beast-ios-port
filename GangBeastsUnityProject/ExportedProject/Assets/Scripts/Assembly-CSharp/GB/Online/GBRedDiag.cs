using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GB.Online
{
	public class GBRedDiag : MonoBehaviour
	{
		private const long TamanoMaximo = 524288L;

		private const float Intervalo = 2f;

		private static GBRedDiag _instancia;

		private const bool RegistroDesactivado = true;

		private readonly Queue<string> _pendientes;

		private StreamWriter _salida;

		private float _proxima;

		private float _inicio;

		private static readonly Dictionary<string, float> _ultimas;

		public static bool Activo => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void AlRecibirLog(string texto, string pila, LogType tipo)
		{
		}

		public static void Anotar(string linea)
		{
		}

		public static void AnotarCada(string clave, float segundos, string linea)
		{
		}

		public static string Ruta(Transform t, int niveles = 3)
		{
			return null;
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

		private void Volcar()
		{
		}

		private void Escribir(string linea)
		{
		}

		private static string Estado()
		{
			return null;
		}
	}
}
