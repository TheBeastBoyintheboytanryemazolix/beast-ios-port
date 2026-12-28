using System;
using UnityEngine;

namespace GB.Camara
{
	[Serializable]
	public class GBAjustesInterior
	{
		public string nombre;

		public bool activa;

		public Vector3 desplazamiento;

		public float fov;

		public float suavizado;

		public Vector3 rotacion;

		public float zoom;

		public bool fija;

		public Vector3 zonaCentro;

		public Vector3 zonaTamano;

		public float zonaGiro;

		public GBAjustesInterior Clonar()
		{
			return null;
		}
	}
}
