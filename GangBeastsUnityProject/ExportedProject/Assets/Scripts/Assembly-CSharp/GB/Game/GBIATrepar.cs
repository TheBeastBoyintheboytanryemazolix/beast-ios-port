using Femur;
using Unity.Profiling;
using UnityEngine;

namespace GB.Game
{
	public class GBIATrepar
	{
		public enum FaseTrepar
		{
			Nada = 0,
			Bajando = 1,
			Acercar = 2,
			Alcanzar = 3,
			Tirar = 4,
			Soltar = 5
		}

		public static bool MapaActivo;

		public static bool SinNadar;

		public static bool Avanzada;

		public static bool CaidaAmplia;

		public static int Saltos;

		public static int Rescates;

		private bool _ahogandose;

		private const float TiempoBajar = 2.5f;

		private const float TiempoAcercar = 1.5f;

		private const float TiempoAlcanzar = 2.5f;

		private const float TiempoTirar = 4f;

		private const float TiempoSoltar = 2.5f;

		private const float SinAvanceMaximo = 2f;

		private readonly Actor _actor;

		private readonly ControlHandeler_Computer _control;

		private readonly SphereCollider _asidero;

		private Vector3 _salida;

		private Vector3 _direccion;

		private float _tiempo;

		private float _esperaReintento;

		private bool _porEnlace;

		private int _capasMundo;

		private float _proximaMedida;

		private Vector3 _ultimaMedida;

		private float _sinAvance;

		private static readonly ProfilerMarker MarcaTrepar;

		private Vector3 _atascoPos;

		private float _atascoProxMedida;

		private float _atascoTiempo;

		private float _atascoCooldown;

		private int _atascoSaltos;

		private float _astuciaProx;

		private Vector3 _astuciaOffset;

		private float _proximoSalto;

		private float _proximaMuestraFlotar;

		private Vector3 _puntoPuente;

		private bool _hayPuntoPuente;

		private Vector3 _colocarPos;

		private float _colocarTiempo;

		private float _colocarProxima;

		public static int Colocaciones;

		private bool _agenteListo;

		private float _proximaCaida;

		private float _proximoDestino;

		private Vector3 _ultimoPedido;

		private const float IntervaloDestino = 0.25f;

		private Vector3 _destinoPrevio;

		private bool _hayDestino;

		public FaseTrepar Fase { get; private set; }

		public bool Activa => false;

		public bool Tirando => false;

		public int Escaladas { get; private set; }

		private BodyHandeler Cuerpo => null;

		private Vector3 PosBola => default;

		private bool LlevaAlguien => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReiniciarEstaticos()
		{
		}

		private bool EnAgua()
		{
			return false;
		}

		private void Ahogarse()
		{
		}

		public GBIATrepar(Actor actor, ControlHandeler_Computer control)
		{
		}

		public bool DirectionCheck()
		{
			return false;
		}

		private void Desatascar()
		{
		}

		public Vector3 DestinoAstuto(Vector3 pos, Actor victima)
		{
			return default;
		}

		private bool BuscarSaltoHueco()
		{
			return false;
		}

		private void Lanzarse(Vector3 destino, float vMax)
		{
		}

		private void Flotar()
		{
		}

		private void ColocarSiAtascado()
		{
		}

		private void BuscarMotivo()
		{
		}

		private bool BuscarCaida()
		{
			return false;
		}

		private bool BuscarAtasco()
		{
			return false;
		}

		private bool BuscarRepisa(Vector3 desde, Vector3 direccion, out Vector3 repisa)
		{
			repisa = default;
			return false;
		}

		private void Empezar(FaseTrepar fase)
		{
		}

		private void Mover(bool correr)
		{
		}

		private void TickBajando()
		{
		}

		private void TickAcercar()
		{
		}

		private void TickAlcanzar()
		{
		}

		private void DescartarAgarresMalos()
		{
		}

		private static bool EsBestia(Rigidbody rb)
		{
			return false;
		}

		private void TickTirar()
		{
		}

		private void Soltarse(bool impulso)
		{
		}

		private void TickSoltar()
		{
		}

		public void Interrumpir()
		{
		}

		private void Terminar(bool exito)
		{
		}

		public void FijarDestino(Vector3 destino)
		{
		}

		public Vector3 Proyectar(Vector3 destino)
		{
			return default;
		}

		private static Vector3 Plano(Vector3 v)
		{
			return default;
		}

		private static Vector3 Plano2(Vector3 v)
		{
			return default;
		}
	}
}
