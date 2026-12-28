using System.IO;
using GB.Online;
using UnityEngine;

namespace GB.Stages.Street
{
	public class GBPuertaGaraje : MonoBehaviour, IGBSincronizable
	{
		[Tooltip("Segundos que tarda en abrirse o cerrarse del todo.")]
		[Min(0.1f)]
		public float duracion;

		[Tooltip("Cuanto sube por encima del hueco (m) para no dejar la barra inferior a la altura de la cabeza.")]
		public float margenSuperior;

		[Tooltip("Empieza abierta.")]
		public bool abiertaAlInicio;

		private Rigidbody _rb;

		private Vector3 _base;

		private float _recorrido;

		private Renderer[] _lamas;

		private Collider[] _collidersLamas;

		private float[] _alturaLamas;

		private float _tope;

		private float _apertura;

		private float _objetivo;

		private bool _iniciada;

		private int _claveRed;

		public bool Abierta => false;

		public float Apertura => 0f;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void EscribirEstado(BinaryWriter w)
		{
		}

		public void LeerEstado(BinaryReader r)
		{
		}

		public void RecibirEvento(int codigo, int a, float b)
		{
		}

		private void Iniciar()
		{
		}

		[ContextMenu("Abrir")]
		public void Abrir()
		{
		}

		[ContextMenu("Cerrar")]
		public void Cerrar()
		{
		}

		private void FixedUpdate()
		{
		}

		private void Colocar()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
