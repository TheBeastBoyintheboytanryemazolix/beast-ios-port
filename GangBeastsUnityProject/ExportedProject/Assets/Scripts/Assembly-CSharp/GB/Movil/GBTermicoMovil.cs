using System;
using UnityEngine;

namespace GB.Movil
{
	public class GBTermicoMovil : MonoBehaviour
	{
		private const float Intervalo = 10f;

		private const float EsperaParaBajar = 60f;

		private static GBTermicoMovil _instancia;

		private float _proxima;

		private float _frescoDesde;

		private int _sdk;

		private AndroidJavaObject _power;

		private AndroidJavaObject _actividad;

		private bool _fallo;

		private IntPtr _registrar;

		public static void Iniciar()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private float TemperaturaBateria()
		{
			return 0f;
		}

		private void OnDestroy()
		{
		}
	}
}
