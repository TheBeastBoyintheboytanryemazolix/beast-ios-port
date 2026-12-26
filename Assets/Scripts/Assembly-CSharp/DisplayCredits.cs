using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DisplayCredits : MonoBehaviour
{
	public TextAsset textFile;

	public TextMeshProUGUI textFieldText;

	public RectTransform textFieldTransform;

	public float scrollSpeed;

	public float offset;

	public Sprite[] forgrounds;

	public Image forground;

	public Image background;

	public Image fader;

	public bool fade;

	public float fadeTime;

	public float showTime;

	public int currentforground;

	public Color[] colours;

	public int currentColour;

	private float fadeTimer;

	private float showTimer;

	[SerializeField]
	private float startPosY;

	[SerializeField]
	private float endPosY;

	private float endPoint;

	[SerializeField]
	private UnityEvent OnCompelete;

	private bool fadeIn;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	public void Reset()
	{
	}
}
