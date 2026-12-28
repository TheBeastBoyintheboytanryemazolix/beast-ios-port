using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AntiKinematic : MonoBehaviour
{
	public bool IgnoreCollision;

	private const float EmpujeMaximo = 45f;

	private const float FrenoContacto = 4f;

	private static readonly Collider[] _cercanos;

	private Rigidbody _gbCuerpo;

	private float _gbRadio;

	private int _gbMascara;

	private bool _gbSuave;

	public static int GBContactosSuaves;

	private void Start()
	{
	}

	private void GBEstabilizarEnCliente()
	{
	}

	public void SetClientsideIgnoreLayer()
	{
	}

	private void GBContactoSuaveEnCliente()
	{
	}

	private void FixedUpdate()
	{
	}
}
