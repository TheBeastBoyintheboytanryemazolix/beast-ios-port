using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GB.MobileControls
{
	public class TouchControlsLayoutEditor : MonoBehaviour
	{
		private sealed class Opcion
		{
			public GameObject Fila;

			public TextMeshProUGUI Valor;

			public Func<string> Texto;

			public Func<bool> Visible;
		}

		private static readonly Color[] Palette;

		private static readonly Color PanelColor;

		private static readonly Color ButtonColor;

		private static readonly Color SaveColor;

		private static readonly Color CancelColor;

		private static readonly Color LabelColor;

		private static readonly Color UnsafeColor;

		private static readonly Color SafeFrameColor;

		private static readonly Color SelectionColor;

		private static TouchControlsLayoutEditor _open;

		private MobileTouchControls _controls;

		private TouchControlsLayout _working;

		private TouchControlsLayout _original;

		private List<TouchControlElement> _elements;

		private string _selectedId;

		private RectTransform _root;

		private Canvas _canvas;

		private GameObject _previousSelection;

		private RectTransform _unsafeLeft;

		private RectTransform _unsafeRight;

		private RectTransform _unsafeTop;

		private RectTransform _unsafeBottom;

		private RectTransform _safeFrame;

		private TextMeshProUGUI _safeLabel;

		private Rect _lastSafe;

		private Vector2Int _lastScreen;

		private RectTransform _selectionFrame;

		private TextMeshProUGUI _selectionLabel;

		private readonly Dictionary<string, TextMeshProUGUI> _hiddenTags;

		private RectTransform _window;

		private GameObject _body;

		private TextMeshProUGUI _collapseText;

		private TextMeshProUGUI _infoText;

		private GameObject _selectionRows;

		private TextMeshProUGUI _hideButtonText;

		private readonly List<Image> _swatchRings;

		private readonly List<Opcion> _opciones;

		private readonly List<GameObject> _paginas;

		private readonly List<TextMeshProUGUI> _pestanas;

		private readonly List<string> _nombresPestanas;

		private int _pestana;

		private TextMeshProUGUI _ayudaText;

		private string _ayuda;

		private static readonly Color PestanaInactiva;

		private static readonly Color AyudaColor;

		private int _dragPointer;

		private Vector2 _lastDragLocal;

		private bool _pinching;

		private float _pinchStartDistance;

		private float _pinchStartScale;

		private static bool Spanish => false;

		public static bool IsOpen => false;

		private TouchControlElement SelectedElement => null;

		private TouchControlsLayout.Element SelectedData => null;

		private bool EnXbox => false;

		private static string T(string spanish, string english)
		{
			return null;
		}

		public static void Open()
		{
		}

		private void Build(MobileTouchControls controls)
		{
		}

		private void Close(TouchControlsLayout final)
		{
		}

		private void OnDestroy()
		{
		}

		private void SaveAndClose()
		{
		}

		private void CancelAndClose()
		{
		}

		private void ResetAll()
		{
		}

		private void ApplyWorking()
		{
		}

		private void BuildCanvas()
		{
		}

		private void BuildSafeAreaView()
		{
		}

		private void Line(RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
		{
		}

		private void BuildSurface()
		{
		}

		private void BuildSelectionVisuals()
		{
		}

		private void BuildWindow()
		{
		}

		private void ToggleCollapse()
		{
		}

		private void Select(TouchControlElement element)
		{
		}

		private void SelectModeElement(string id)
		{
		}

		private void ChangeSelected(Action<TouchControlsLayout.Element> change)
		{
		}

		private Color ColorPaleta(int i)
		{
			return default;
		}

		private void ResetSelected()
		{
		}

		private void ColorToAll()
		{
		}

		private void RefreshPanel()
		{
		}

		private void CambiarPestana(int indice)
		{
		}

		private void Pestana(RectTransform parent, string nombre)
		{
		}

		private RectTransform Pagina(RectTransform parent)
		{
			return null;
		}

		private void OptionRow(RectTransform parent, string title, string help, Action<int> onStep, Func<string> value, Func<bool> visible = null)
		{
		}

		private static void Flecha(RectTransform row, string text, Action onClick)
		{
		}

		internal void OnSurfaceDown(PointerEventData eventData)
		{
		}

		internal void OnSurfaceDrag(PointerEventData eventData)
		{
		}

		internal void OnSurfaceUp(PointerEventData eventData)
		{
		}

		private TouchControlElement HitTest(Vector2 screenPosition)
		{
			return null;
		}

		private static bool ScreenToParentLocal(TouchControlElement element, Vector2 screenPosition, out Vector2 local)
		{
			local = default;
			return false;
		}

		private void MoveSelected(Vector2 delta)
		{
		}

		private static Vector2 ClampCorrection(RectTransform rect)
		{
			return default;
		}

		private void Update()
		{
		}

		private void UpdatePinch()
		{
		}

		private void LateUpdate()
		{
		}

		private bool GetCanvasRect(RectTransform rect, out Rect result)
		{
			result = default;
			return false;
		}

		private void UpdateSafeAreaView(bool force)
		{
		}

		private static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
		{
		}

		private static RectTransform NewRect(string name, Transform parent)
		{
			return null;
		}

		private static void Stretch(RectTransform rect)
		{
		}

		private static Image AddImage(RectTransform rect, Color color, bool raycast)
		{
			return null;
		}

		private static TextMeshProUGUI AddText(RectTransform rect, string text, float size, Color color, TextAlignmentOptions alignment)
		{
			return null;
		}

		private static RectTransform Row(RectTransform parent, float height)
		{
			return null;
		}

		private static void AddSpacer(RectTransform parent, float width)
		{
		}

		private static TextMeshProUGUI AddLayoutText(RectTransform parent, string text, float size, float width, TextAlignmentOptions alignment)
		{
			return null;
		}

		private static TextMeshProUGUI MakeButton(RectTransform parent, string text, float width, float height, Color color, Action onClick)
		{
			return null;
		}

		private static Image MakeSwatch(RectTransform parent, Color color, Action onClick)
		{
			return null;
		}
	}
}
