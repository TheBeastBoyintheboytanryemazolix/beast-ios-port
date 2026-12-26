using System.Runtime.CompilerServices;
using DG.Tweening;
using GB.Networking.Objects;
using UnityEngine;

public class FlagCapturePoint : MonoBehaviour
{
	public delegate void FlagCaptureHandler(FlagCapturePoint flagCP);

	private Material targetMaterial;

	private Sequence flashSequence;

	private NetBeast _owner;

	[CompilerGenerated]
	private static FlagCaptureHandler m_OnFlagCapture;

	public NetBeast Owner
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static event FlagCaptureHandler OnFlagCapture
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void Awake()
	{
	}

	public void OnTriggerEnter(Collider col)
	{
	}

	private void RpcFlashColor()
	{
	}

	private void FlashColor()
	{
	}
}
