using System.Collections.Generic;
using Femur;
using GB.NetworkedInput;
using UnityEngine;

namespace GB.Game
{
	public class GBBotFutbol : MonoBehaviour
	{
		private const float INTERVALO_DECISION = 0.1f;

		private const float DISTANCIA_PELEA = 1.8f;

		private const float DISTANCIA_TIRO = 14f;

		private GBFutbolBots.Bot _bot;

		private Actor _actor;

		private InputState _input;

		private float _siguienteDecision;

		private Vector3 _direccion;

		private bool _correr;

		private readonly Dictionary<string, float> _soltarEn;

		private readonly List<string> _paraSoltar;

		private float _siguienteGolpe;

		private float _siguientePatada;

		private bool _manoIzquierda;

		private Vector3 _posicionAtascado;

		private float _tiempoAtascado;

		private float _ladoRodeo;

		public Actor Actor => null;

		public void Configurar(GBFutbolBots.Bot bot)
		{
		}

		private void Update()
		{
		}

		private void AsegurarControlador()
		{
		}

		private void Decidir()
		{
		}

		private void JugarBalon(Vector3 yo, Vector3 posBalon, Vector3 objetivo, Vector3 porteriaAtaque)
		{
		}

		private Vector3 PosicionSinBalon(Vector3 posBalon, Vector3 porteriaPropia, Vector3 porteriaAtaque)
		{
			return default;
		}

		private void IrA(Vector3 yo, Vector3 destino, float tolerancia, bool correr)
		{
		}

		private void Pelear(Vector3 yo, Vector3? posBalon, bool agresivo)
		{
		}

		private Actor EnemigoMasCercano(Vector3 yo, float radio)
		{
			return null;
		}

		private void ComprobarAtasco(Vector3 yo)
		{
		}

		private void Pulsar(string boton, float duracion)
		{
		}

		private void Mantener(string boton, bool valor)
		{
		}

		private void SoltarBotones()
		{
		}
	}
}
