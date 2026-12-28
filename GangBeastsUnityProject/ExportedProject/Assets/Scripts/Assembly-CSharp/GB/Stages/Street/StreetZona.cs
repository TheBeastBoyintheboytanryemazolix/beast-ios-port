using System;
using System.Collections.Generic;
using UnityEngine;

namespace GB.Stages.Street
{
	public class StreetZona : MonoBehaviour
	{
		[Tooltip("Nombre para el Inspector y la consola.")]
		public string nombre;

		[Header("Activacion (caja que cruzan los jugadores)")]
		public Vector3 centro;

		public Vector3 tamano;

		[Header("Oleada de esta zona")]
		[Tooltip("Puntos de aparicion de los enemigos normales.")]
		public List<Transform> puntosAparicion;

		[Tooltip("Punto de aparicion de las bestias grandes (dentro del garaje).")]
		public Transform puntoBestiaGrande;

		[Tooltip("Garaje que se abre al activarse la ronda de esta zona.")]
		public GBPuertaGaraje garaje;

		[Tooltip("Cierra el garaje cuando termina su ronda.")]
		public bool cerrarGarajeAlTerminar;

		[NonSerialized]
		public string estado;

		public bool HayJugadorDentro()
		{
			return false;
		}

		public bool Aparicion(int indice, bool grande, out Vector3 posicion, out Quaternion rotacion, out Transform ancla)
		{
			posicion = default;
			rotacion = default;
			ancla = null;
			return false;
		}

		private void OnDrawGizmos()
		{
		}
	}
}
