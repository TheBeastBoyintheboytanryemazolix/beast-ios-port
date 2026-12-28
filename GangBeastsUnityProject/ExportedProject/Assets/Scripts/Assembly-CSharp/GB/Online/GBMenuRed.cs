using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GB.Online
{
	public class GBMenuRed : MonoBehaviour
	{
		private enum Pantalla
		{
			Cerrada = 0,
			Inicio = 1,
			Manual = 2
		}

		private static readonly Color ColorNormal;

		private static readonly Color ColorSeleccion;

		private static readonly Color ColorError;

		private static readonly Color ColorListo;

		private static GBMenuRed _instancia;

		private TMP_FontAsset _fuente;

		private Material _materialFuente;

		private Button _botonOnline;

		private CanvasGroup _menuTapado;

		private Pantalla _pantalla;

		private RectTransform _raiz;

		private RectTransform _contenido;

		private RectTransform _hud;

		private TextMeshProUGUI _hudTitulo;

		private TextMeshProUGUI _hudCuerpo;

		private TextMeshProUGUI _hudAviso;

		private Button _hudSalir;

		private TextMeshProUGUI _estado;

		private TMP_InputField _campoNombre;

		private TMP_InputField _campoIp;

		private TMP_InputField _campoPuerto;

		private string _aviso;

		private float _avisoHasta;

		private bool _irAlMenuLocal;

		private RectTransform _listaSalas;

		private string _firmaSalas;

		private float _proximaLista;

		private const int MaxBestiasSala = 8;

		public static GBMenuRed Instancia => null;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReiniciarEstaticos()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Crear()
		{
		}

		public static void Abrir(Button botonOnline)
		{
		}

		public static void Aviso(string texto)
		{
		}

		private void Construir()
		{
		}

		private void TomarFuente(TMP_Text referencia)
		{
		}

		private void BuscarFuente()
		{
		}

		private static RectTransform Rect(string nombre, Transform padre)
		{
			return null;
		}

		private static void Estirar(RectTransform r)
		{
		}

		private TextMeshProUGUI Texto(Transform padre, string texto, float tamano, TextAlignmentOptions alineacion = TextAlignmentOptions.Center)
		{
			return null;
		}

		private Button Boton(Transform padre, string texto, float tamano, UnityAction accion)
		{
			return null;
		}

		private TMP_InputField Campo(Transform padre, string etiqueta, string valor, TMP_InputField.ContentType tipo, int maximo)
		{
			return null;
		}

		private void Limpiar()
		{
		}

		private void ActualizarListaSalas()
		{
		}

		private Button FilaSala(Transform padre, string texto, UnityAction accion)
		{
			return null;
		}

		private void ConectarA(string ip, int puerto)
		{
		}

		private void Mostrar(Pantalla p)
		{
		}

		private void Volver()
		{
		}

		private void TaparMenu(bool tapar)
		{
		}

		private void GuardarCampos()
		{
		}

		private void AbrirSala()
		{
		}

		private void Conectar()
		{
		}

		private void IrAlMenuLocal()
		{
		}

		private void Update()
		{
		}

		private bool Atras()
		{
			return false;
		}

		private void ActualizarPantalla()
		{
		}

		private void ActualizarHud()
		{
		}
	}
}
