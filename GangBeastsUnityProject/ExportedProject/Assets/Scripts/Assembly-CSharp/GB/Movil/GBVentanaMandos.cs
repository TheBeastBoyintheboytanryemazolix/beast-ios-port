using System;
using System.Collections.Generic;
using GB.Input;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GB.Movil
{
	public class GBVentanaMandos : MonoBehaviour
	{
		public enum Uso
		{
			SinElegir = 0,
			SoloMando = 1,
			PantallaYMando = 2
		}

		private enum Txt
		{
			Titulo = 0,
			TituloManual = 1,
			Pregunta = 2,
			Solo = 3,
			SoloDetalle = 4,
			Pantalla = 5,
			PantallaDetalle = 6,
			Pie = 7,
			Detectados = 8,
			Ninguno = 9,
			Jugador = 10,
			SinJugador = 11,
			Pulsando = 12,
			Cerrar = 13
		}

		private class Opcion
		{
			public Image fondo;

			public Outline borde;

			public Action accion;

			public bool marcada;
		}

		private static GBVentanaMandos _instancia;

		private static UnityInputSystemManager _manager;

		private static bool _escuchando;

		private static readonly Color Amarillo;

		private static readonly Color Tarjeta;

		private static readonly Color TarjetaFoco;

		private static readonly string[][] Textos;

		private static readonly string[] Locales;

		private static readonly string[] Opcion10;

		private bool _overridePrevio;

		private bool _overridePuesto;

		private readonly List<Opcion> _opciones;

		private TextMeshProUGUI _diagnostico;

		private int _foco;

		private float _abierta;

		private bool _construida;

		private bool _manual;

		private float _escalaPrevia;

		private RectTransform _raiz;

		public static Uso Eleccion { get; private set; }

		public static bool TactilSiempreVisible => false;

		public static bool Abierta => false;

		public static string TextoBoton => null;

		public static string TextoOpcion => null;

		private static int Idioma()
		{
			return 0;
		}

		private static string T(Txt t)
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reiniciar()
		{
		}

		public static bool EsMandoFisico(InputDevice d)
		{
			return false;
		}

		public static bool Pedir(UnityInputSystemManager manager, InputDevice dispositivo)
		{
			return false;
		}

		public static void AbrirManual()
		{
		}

		private static void Crear(bool manual)
		{
		}

		private static void Escuchar()
		{
		}

		private static void AlCambiarDispositivo(InputDevice d, InputDeviceChange cambio)
		{
		}

		private static void Apuntar(InputDevice d, string motivo)
		{
		}

		private static UnityInputSystemManager Manager()
		{
			return null;
		}

		private static void Asignar(UnityInputSystemManager manager, InputDevice dispositivo)
		{
		}

		private static int UsuarioQuePerdioMando(UnityInputSystemManager manager)
		{
			return 0;
		}

		private static bool UsuarioTieneMando(UnityInputSystemManager manager, int indice)
		{
			return false;
		}

		private void Elegir(Uso uso)
		{
		}

		private void Cerrar()
		{
		}

		private void OnDestroy()
		{
		}

		private void Pausar()
		{
		}

		private void Reanudar()
		{
		}

		private void Update()
		{
		}

		private static bool HayMandos()
		{
			return false;
		}

		private static string Diagnostico()
		{
			return null;
		}

		private static string Pulsado(InputDevice d)
		{
			return null;
		}

		private void LeerMandos()
		{
		}

		private void Pintar()
		{
		}

		private void Construir()
		{
		}

		private Opcion Boton(Vector2 pos, Vector2 tam, string titulo, string detalle, TMP_FontAsset fuente, Action accion)
		{
			return null;
		}

		private void Texto(string nombre, string texto, Vector2 pos, Vector2 tam, float letra, Color color, TMP_FontAsset fuente)
		{
		}

		private static void Estilo(TextMeshProUGUI t, string texto, float letra, Color color, TMP_FontAsset fuente)
		{
		}

		private static TMP_FontAsset Fuente(string muestra)
		{
			return null;
		}
	}
}
