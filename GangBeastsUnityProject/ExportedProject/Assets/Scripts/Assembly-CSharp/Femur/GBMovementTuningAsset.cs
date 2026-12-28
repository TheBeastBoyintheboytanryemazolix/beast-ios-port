using UnityEngine;

namespace Femur
{
	[CreateAssetMenu(fileName = "GBMovementTuning", menuName = "GB/Ajustes de movimiento")]
	public class GBMovementTuningAsset : ScriptableObject
	{
		public const string ResourcePath = "GBMovementTuning";

		[Range(0f, 3f)]
		[Tooltip("Fuerza/altura del salto: multiplica el impulso vertical (90 en el binario). 1 = original. La altura crece con el cuadrado (0.8 -> ~64% de altura).")]
		[Header("Salto")]
		public float JumpImpulse;

		[Tooltip("Empuje horizontal durante el salto (0.6 andando / 0.8 corriendo en el binario). 1 = original. Mas alto = salto mas largo.")]
		[Range(0f, 3f)]
		public float JumpAirControl;

		[Tooltip("Empuje del brazo hacia el objetivo de agarre. 1 = original.")]
		[Header("Agarre")]
		[Range(0f, 3f)]
		public float GrabReachForce;

		[Tooltip("Suavizado del cambio de objetivo del brazo por paso de fisica (1 = instantaneo como el original).")]
		[Range(0.01f, 1f)]
		public float GrabReachSmoothing;
	}
}
