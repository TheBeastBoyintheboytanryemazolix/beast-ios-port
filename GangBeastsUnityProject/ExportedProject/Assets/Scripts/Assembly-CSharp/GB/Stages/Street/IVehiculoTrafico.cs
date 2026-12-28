using UnityEngine;

namespace GB.Stages.Street
{
	public interface IVehiculoTrafico
	{
		bool EnRuta { get; }

		void Arrancar(Vector3[] ruta, float velocidad);

		void Frenar(float duracion);

		void Reanudar();
	}
}
