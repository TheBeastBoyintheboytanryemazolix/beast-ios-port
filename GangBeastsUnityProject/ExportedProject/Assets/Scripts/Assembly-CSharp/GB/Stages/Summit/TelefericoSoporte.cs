using System;
using UnityEngine;

namespace GB.Stages.Summit
{
	[DisallowMultipleComponent]
	public class TelefericoSoporte : MonoBehaviour
	{
		[Tooltip("Vida del soporte (los cables de Elevators tienen 20).")]
		[Min(1f)]
		public float vidaMaxima;

		[Tooltip("Si sostiene la cabina: cuando se rompen todos los soportes que sostienen, la cabina cae. Si no, solo se suelta esta pieza.")]
		public bool sostiene;

		[Tooltip("Rafaga de chispas en cada golpe.")]
		public ParticleSystem chispas;

		[Tooltip("Humo continuo cuando esta danado.")]
		public ParticleSystem humo;

		[Tooltip("Particulas de humo por segundo con la vida a 0.")]
		[Min(0f)]
		public float humoMaximo;

		[Min(0f)]
		[Tooltip("Dano minimo de un golpe para contar (filtra roces).")]
		public float danoMinimo;

		[NonSerialized]
		public TelefericoController cabina;

		private float _vida;

		private bool _roto;

		private Vector3 _centroLocal;

		public bool Roto => false;

		public float Vida => 0f;

		public float VidaRelativa => 0f;

		public Vector3 CentroMundo => default;

		private void Awake()
		{
		}

		private void OnCollisionEnter(Collision collision)
		{
		}

		private static float Dano(Collision collision)
		{
			return 0f;
		}

		public void Danar(float dano, Vector3 punto, Vector3 normal)
		{
		}

		[ContextMenu("Romper")]
		public void Romper()
		{
		}

		public void AplicarEstadoRed(float vida, bool roto)
		{
		}

		public void ChispasRed(float dano)
		{
		}

		private void EmitirChispas(Vector3 punto, Vector3 normal, int cantidad)
		{
		}

		private void ActualizarHumo()
		{
		}
	}
}
