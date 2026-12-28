using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.Game.Tool
{
	[DisallowMultipleComponent]
	public class GBFadeableObject : MonoBehaviour
	{
		[Tooltip("Renderers que se desvanecen juntos. Vacio = los de este objeto y sus hijos.")]
		public Renderer[] renderers;

		[Tooltip("Gemelos transparentes de los materiales de los renderers, en el mismo orden (los rellena la herramienta).")]
		public Material[] materialesFade;

		[NonSerialized]
		public float alpha;

		[NonSerialized]
		public int marca;

		[NonSerialized]
		public bool activo;

		[NonSerialized]
		public int protegido;

		private static readonly int BaseColorId;

		private static readonly int ColorId;

		private static MaterialPropertyBlock _bloque;

		private static readonly Dictionary<Material, Material> _gemelosCreados;

		private Material[][] _originales;

		private Material[][] _fades;

		private Color[][] _colores;

		private bool _enFade;

		private bool _preparado;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void Preparar()
		{
		}

		public void Aplicar(float a)
		{
		}

		private void Restaurar()
		{
		}

		private static Color ColorBase(Material m)
		{
			return default;
		}

		public static Material CrearMaterialFade(Material original)
		{
			return null;
		}
	}
}
