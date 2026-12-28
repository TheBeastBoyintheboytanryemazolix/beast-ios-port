using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.Visual
{
	[CreateAssetMenu(fileName = "GBEsqueletoAjustes", menuName = "Gang Beasts/GB/Ajustes del esqueleto")]
	public class GBEsqueletoAjustes : ScriptableObject
	{
		[Serializable]
		public class Pieza
		{
			[Tooltip("Hueso (no cambiar el nombre).")]
			public string pieza;

			[Tooltip("Craneo, pecho, puno: parte de su zona de la bestia que ocupa (0,8 = 80 %). Pelvis: ancho respecto a la distancia entre las caderas. Columna, cuello y huesos largos: largo (1 = de articulacion a articulacion).")]
			[Range(0.2f, 3f)]
			public float tamano;

			[Range(0.3f, 3f)]
			[Tooltip("Solo huesos largos, cuello y columna: grosor (1 = el actual).")]
			public float grosor;

			[Tooltip("Desplazamiento en cm: X = hacia fuera (lateral), Y = arriba, Z = adelante.")]
			public Vector3 desplazamientoCm;

			[Tooltip("Giro extra en grados (sobre los ejes de la propia pieza).")]
			public Vector3 giro;

			[Tooltip("Ocultar la pieza (para comparar).")]
			public bool ocultar;

			public Pieza Copia()
			{
				return null;
			}
		}

		public const string Recurso = "GBMateriales/GBEsqueletoAjustes";

		public static readonly Pieza[] PorDefecto;

		[Tooltip("Desmarcado (normal): el juego usa los valores fijos de la skin. Marcado: usa los de este archivo, para volver a retocar en Play.")]
		public bool probarEnElJuego;

		public List<Pieza> piezas;

		private static GBEsqueletoAjustes _actual;

		private static bool _buscado;

		public static int Version { get; private set; }

		public static GBEsqueletoAjustes Actual => null;

		public static Pieza De(string nombre)
		{
			return null;
		}

		public void NotificarCambio()
		{
		}

		private void OnValidate()
		{
		}

		private void OnEnable()
		{
		}

		public void Completar()
		{
		}

		[ContextMenu("Restablecer valores")]
		public void Restablecer()
		{
		}
	}
}
