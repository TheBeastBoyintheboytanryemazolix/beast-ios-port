using System.Collections.Generic;
using Femur;
using UnityEngine;

namespace GB.Stages.Dam
{
	public class GBDamCorriente : MonoBehaviour
	{
		[Tooltip("Tamano de la zona (m), en ejes del objeto: X ancho, Y alto, Z largo (en la direccion del empuje).")]
		public Vector3 tamano;

		[Tooltip("Aceleracion (m/s2) hacia delante (eje Z del objeto) para quien esta en la zona.")]
		public float fuerza;

		[Tooltip("Aceleracion hacia abajo extra (m/s2) para que no se pueda remontar la corriente.")]
		public float empujeAbajo;

		[Tooltip("Empuja solo en horizontal aunque el objeto este inclinado.")]
		public bool soloHorizontal;

		private readonly Dictionary<Actor, Rigidbody[]> _cuerpos;

		private float _limpiarCache;

		public Vector3 Direccion => default;

		public bool Contiene(Vector3 punto)
		{
			return false;
		}

		private void FixedUpdate()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
