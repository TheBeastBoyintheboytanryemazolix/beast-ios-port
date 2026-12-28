using System.Collections.Generic;
using UnityEngine;

namespace GB.Game.Tool
{
	public class GBObjectFader : MonoBehaviour
	{
		[Tooltip("Camara desde la que se mira. Vacio = Camera.main (la camara de juego).")]
		public Camera camara;

		[Tooltip("Alfa de un objeto que tapa a un personaje (0 = invisible, 1 = opaco).")]
		[Range(0f, 1f)]
		public float alphaOculto;

		[Tooltip("Velocidad del desvanecido (unidades de alfa por segundo).")]
		[Min(0.1f)]
		public float velocidad;

		[Tooltip("Segundos entre comprobaciones (mas alto = mas barato).")]
		[Min(0.02f)]
		public float intervalo;

		[Tooltip("Radio del rayo: cuanto 'hueco' se abre alrededor del personaje.")]
		[Min(0f)]
		public float radio;

		[Tooltip("Distancia antes del personaje en la que se deja de buscar (para no desvanecer el suelo que pisa).")]
		[Min(0f)]
		public float margenObjetivo;

		[Tooltip("Lo que esta a menos de esta distancia del personaje no se desvanece (la pared o el borde por el que escala o al que se asoma): solo lo que tapa desde mas lejos. 0 = desactivado.")]
		[Min(0f)]
		public float distanciaProtegida;

		[Tooltip("Nunca se desvanece la pieza que un personaje tiene agarrada (escalando o colgando).")]
		public bool protegerAgarres;

		[Tooltip("Tambien se desvanece lo que tapa a la IA (enemigos).")]
		public bool incluirIA;

		[Tooltip("Personajes que se comprueban como maximo en cada pasada.")]
		[Min(1f)]
		public int maxObjetivos;

		[Tooltip("Capas que pueden tapar.")]
		public LayerMask capas;

		private readonly RaycastHit[] _impactos;

		private readonly List<GBFadeableObject> _activos;

		private readonly Dictionary<Collider, GBFadeableObject> _cache;

		private int _marca;

		private float _proxima;

		public int Desvanecidos => 0;

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void Comprobar()
		{
		}

		private void Proteger(Rigidbody agarrado, Joint junta)
		{
		}

		private GBFadeableObject Buscar(Collider c)
		{
			return null;
		}

		private void Animar(float dt)
		{
		}
	}
}
