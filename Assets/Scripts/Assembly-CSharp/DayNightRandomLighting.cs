using UnityEngine;

public class DayNightRandomLighting : MonoBehaviour
{
	[Range(0f, 1f)]
	public float nightChance;

	public Light sun;

	public Material nightSkybox;

	public GameObject[] nightOnlyObjects;

	public Renderer[] nightGlowRenderers;

	public Material nightGlowMaterial;

	public Color moonColor;

	public float moonIntensity;

	public float nightFillScale;

	public Color nightAmbientSky;

	public Color nightAmbientEquator;

	public Color nightAmbientGround;

	public float nightReflectionIntensity;

	public bool IsNight { get; private set; }

	private void Awake()
	{
	}

	public void ApplyNight()
	{
	}
}
