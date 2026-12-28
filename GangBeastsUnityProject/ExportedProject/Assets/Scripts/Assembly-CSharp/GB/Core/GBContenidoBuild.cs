using UnityEngine;

namespace GB.Core
{
	public class GBContenidoBuild : ScriptableObject
	{
		public const string Recurso = "GBContenidoBuild";

		[Header("Colores de piel nuevos")]
		public bool pielOro;

		public bool pielDiamante;

		public bool pielGalaxia;

		public bool pielSlime;

		public bool pielDibujo;

		public bool pielMetalico;

		public bool pielEsqueleto;

		[Header("Modos, objetos y mapas")]
		public bool modoLibre;

		public bool escudo;

		public bool mapaStreetsRemake;

		[Tooltip("Solo afecta a la build: la escena DebugMap nunca se carga desde el juego, pero se asegura que no entre.")]
		public bool mapaDebug;

		[Header("Editor")]
		[Tooltip("Aplica tambien en el editor lo desmarcado (para comprobar como queda la build).")]
		public bool probarEnElEditor;

		private static GBContenidoBuild _actual;

		private static bool _buscado;

		public static GBContenidoBuild Actual => null;

		private static GBContenidoBuild Vigente => null;

		public static bool ModoLibre => false;

		public static bool Escudo => false;

		public static bool StreetsRemake => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		public static bool Piel(string codigo)
		{
			return false;
		}

		public bool IncluyeMapa(string clave)
		{
			return false;
		}
	}
}
