using System.IO;
using GB.Online;
using UnityEngine;

namespace GB.Stages.Dam
{
	public class GBPuertaBatiente : MonoBehaviour, IGBSincronizable
	{
		[Tooltip("Grados que gira al abrirse (signo = sentido).")]
		public float angulo;

		[Tooltip("Segundos que tarda en abrirse o cerrarse del todo.")]
		[Min(0.1f)]
		public float duracion;

		public bool abiertaAlInicio;

		private Rigidbody _rb;

		private Quaternion _cerrada;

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
