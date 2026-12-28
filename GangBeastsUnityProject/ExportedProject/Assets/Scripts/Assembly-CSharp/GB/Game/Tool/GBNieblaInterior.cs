using UnityEngine;

namespace GB.Game.Tool
{
	[RequireComponent(typeof(ParticleSystem))]
	public class GBNieblaInterior : MonoBehaviour
	{
		[Tooltip("Centro de la caja de niebla (local).")]
		public Vector3 centro;

		[Tooltip("Tamano de la caja de niebla (local).")]
		public Vector3 tamano;

		[Tooltip("Color de la niebla (el alfa es la opacidad maxima de cada nube).")]
		public Color color;

		[Tooltip("Nubes por segundo.")]
		[Min(0f)]
		public float densidad;

		[Tooltip("Tamano de cada nube respecto al lado menor de la caja.")]
		[Range(0.2f, 2f)]
		public float tamanoNube;

		[Min(0.2f)]
		[Tooltip("Vida de cada nube (s).")]
		public float vida;

		[Min(0f)]
		[Tooltip("Velocidad del remolino (m/s).")]
		public float velocidad;

		private void Awake()
		{
		}

		[ContextMenu("Aplicar")]
		public void Aplicar()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
