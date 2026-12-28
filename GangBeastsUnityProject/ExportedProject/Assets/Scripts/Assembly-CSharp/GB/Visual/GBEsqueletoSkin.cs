using System.Collections.Generic;
using Femur;
using UnityEngine;

namespace GB.Visual
{
	public static class GBEsqueletoSkin
	{
		private class Molde
		{
			public Mesh malla;

			public Vector3 eje;

			public float largo;

			public Bounds limites;

			public Quaternion giro;

			public Vector3 escala;
		}

		private class ParteRef
		{
			public Transform real;

			public Matrix4x4 m;

			public bool hayAncla;

			public Vector3 ancla;

			public bool hayMalla;

			public Bounds malla;
		}

		private enum Alineado
		{
			Centro = 0,
			Arriba = 1
		}

		public const string Recurso = "GBMateriales/GBEsqueleto";

		public static readonly Color ColorHueso;

		private static GameObject _modelo;

		private static Material _material;

		private static Material _ojos;

		private static bool _cargado;

		private static readonly Dictionary<string, Molde> _moldes;

		private static GameObject _prefabReposo;

		private static readonly Dictionary<string, Transform> _partesReposo;

		public static bool Registro;

		public static bool Disponible => false;

		public static int PartesDeReposo { get; private set; }

		private static void Cargar()
		{
		}

		private static Transform BuscarReposo(string nombre)
		{
			return null;
		}

		private static ParteRef Ref(Actor actor, BodyPart p)
		{
			return null;
		}

		public static List<GameObject> Poner(Actor actor)
		{
			return null;
		}

		private static Vector3 Inicio(ParteRef p)
		{
			return default;
		}

		private static Vector3 Extremo(ParteRef p, Vector3 anterior)
		{
			return default;
		}

		private static Bounds Limites(ParteRef[] partes)
		{
			return default;
		}

		private static Bounds Transformar(Bounds b, Matrix4x4 m)
		{
			return default;
		}

		private static GameObject Pieza(List<GameObject> creados, string nombre, ParteRef parte, out Molde molde)
		{
			molde = null;
			return null;
		}

		private static Bounds Colocar(GameObject go, ParteRef parte, string nombre, Molde m, Vector3 pos, Quaternion rot, Vector3 escala, Quaternion baseRot)
		{
			return default;
		}

		private static void Largo(List<GameObject> creados, string nombre, ParteRef parte, Vector3 inicio, Vector3 fin, Quaternion baseRot)
		{
		}

		private static Bounds PonerPelvis(List<GameObject> creados, ParteRef cadera, ParteRef musloI, ParteRef musloD, Quaternion baseRot)
		{
			return default;
		}

		private static Bounds Encajar(List<GameObject> creados, string nombre, ParteRef parte, ParteRef[] zona, Quaternion baseRot, Alineado alineado)
		{
			return default;
		}
	}
}
