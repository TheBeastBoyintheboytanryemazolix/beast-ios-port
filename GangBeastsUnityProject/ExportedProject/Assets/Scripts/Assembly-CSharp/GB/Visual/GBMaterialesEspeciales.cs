using System.Collections.Generic;
using Femur;
using UnityEngine;

namespace GB.Visual
{
	public class GBMaterialesEspeciales : MonoBehaviour
	{
		public static readonly Color OroPiel;

		public static readonly Color OroTraje;

		public static readonly Color DiamantePiel;

		public static readonly Color DiamanteTraje;

		public static readonly Color GalaxiaPiel;

		public static readonly Color GalaxiaTraje;

		public static readonly Color SlimePiel;

		public static readonly Color SlimeTraje;

		public static readonly Color DibujoPiel;

		public static readonly Color DibujoTraje;

		public static readonly Color MetalicoPiel;

		public static readonly Color MetalicoTraje;

		public static readonly Color EsqueletoPiel;

		public static readonly Color EsqueletoTraje;

		private static Material _oro;

		private static Material _diamante;

		private static Material _galaxia;

		private static Material _ojosNegros;

		private static readonly int IdBase;

		private static readonly int IdMetal;

		private static readonly int IdSuave;

		private static readonly int IdEmision;

		private static Material _slime;

		private static Material _dibujo;

		private static Material _metalico;

		private static Material _hueso;

		private Actor _actor;

		private GBTipoEspecial _aplicado;

		private readonly Dictionary<Renderer, Material[]> _originales;

		private readonly Dictionary<Renderer, KeyValuePair<bool, Material[]>> _huesos;

		private bool _huesosVisibles;

		private readonly List<GameObject> _esqueleto;

		private readonly List<Renderer> _esqueletoRender;

		private readonly List<Renderer> _ocultos;

		private bool _esqueletoVisible;

		private int _versionAjustes;

		public int PiezasEsqueleto => 0;

		public int HuesosTotales => 0;

		public static GBTipoEspecial TipoDe(Color c)
		{
			return GBTipoEspecial.Ninguno;
		}

		public static bool EsEspecial(Color c)
		{
			return false;
		}

		private static bool Igual(Color a, Color b)
		{
			return false;
		}

		private static Material MaterialDe(GBTipoEspecial tipo, Material piel)
		{
			return null;
		}

		private static Material CrearDeShader(string archivo, string nombre)
		{
			return null;
		}

		private static Material Hueso()
		{
			return null;
		}

		private static bool EsColisionadorDelCuerpo(Renderer r)
		{
			return false;
		}

		private static Material OjosNegros(Material ojos)
		{
			return null;
		}

		public static bool Aplicar(Actor actor, Color color)
		{
			return false;
		}

		private static bool EsPersona(Actor actor)
		{
			return false;
		}

		private void OnDestroy()
		{
		}

		private void AlCambiarRopa()
		{
		}

		private void Poner(GBTipoEspecial tipo)
		{
		}

		private void Restaurar()
		{
		}

		private void PonerEsqueleto()
		{
		}

		private void QuitarEsqueleto()
		{
		}

		private void LateUpdate()
		{
		}

		public int HuesosEncendidos()
		{
			return 0;
		}
	}
}
