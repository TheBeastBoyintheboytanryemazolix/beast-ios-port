using UnityEngine;
using UnityEngine.UI;

namespace GangBeasts.UI
{
    /// <summary>
    /// Concrete replacement for legacy serialized HorizontalOrVerticalLayoutGroup
    /// references. The original base class is abstract and cannot be instantiated.
    /// Determine the intended axis from the recovered child positions, then use
    /// Unity's original layout implementation for that axis.
    /// </summary>
    public sealed class RecoveredLayoutGroup : HorizontalOrVerticalLayoutGroup
    {
        private bool m_OrientationResolved;
        private bool m_IsVertical = true;

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            ResolveOrientation();
            CalcAlongAxis(0, m_IsVertical);
        }

        public override void CalculateLayoutInputVertical()
        {
            ResolveOrientation();
            CalcAlongAxis(1, m_IsVertical);
        }

        public override void SetLayoutHorizontal()
        {
            ResolveOrientation();
            SetChildrenAlongAxis(0, m_IsVertical);
        }

        public override void SetLayoutVertical()
        {
            ResolveOrientation();
            SetChildrenAlongAxis(1, m_IsVertical);
        }

        private void ResolveOrientation()
        {
            if (m_OrientationResolved || rectChildren == null || rectChildren.Count == 0)
            {
                return;
            }

            float minX = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float minY = float.PositiveInfinity;
            float maxY = float.NegativeInfinity;

            for (int i = 0; i < rectChildren.Count; i++)
            {
                Vector2 position = rectChildren[i].anchoredPosition;
                minX = Mathf.Min(minX, position.x);
                maxX = Mathf.Max(maxX, position.x);
                minY = Mathf.Min(minY, position.y);
                maxY = Mathf.Max(maxY, position.y);
            }

            float horizontalSpan = maxX - minX;
            float verticalSpan = maxY - minY;

            // Recovered scenes retain the pre-layout child positions. A clear
            // spread along one axis is the strongest signal of the original type.
            if (horizontalSpan > 1f && horizontalSpan > verticalSpan * 1.2f)
            {
                m_IsVertical = false;
            }
            else if (verticalSpan > 1f && verticalSpan > horizontalSpan * 1.2f)
            {
                m_IsVertical = true;
            }
            else
            {
                string objectName = gameObject.name.ToLowerInvariant();
                if (objectName.Contains("list") ||
                    objectName.Contains("binding") ||
                    objectName.Contains("root") ||
                    objectName.Contains("modal") ||
                    objectName.Contains("section") ||
                    objectName.Contains("graphics") ||
                    objectName.Contains("audio") ||
                    objectName.Contains("costume") ||
                    objectName.Contains("head") ||
                    objectName.Contains("chest") ||
                    objectName.Contains("voice") ||
                    objectName.Contains("input"))
                {
                    m_IsVertical = true;
                }
                else if (objectName.Contains("button") && rectChildren.Count <= 2)
                {
                    m_IsVertical = false;
                }
                else
                {
                    Rect bounds = rectTransform.rect;
                    if (bounds.height > bounds.width * 1.2f)
                    {
                        m_IsVertical = true;
                    }
                    else if (bounds.width > bounds.height * 1.2f)
                    {
                        m_IsVertical = false;
                    }
                    else
                    {
                        // Ambiguous multi-item containers are more commonly
                        // vertical lists than horizontal rows in the recovered UI.
                        m_IsVertical = rectChildren.Count > 1;
                    }
                }
            }

            m_OrientationResolved = true;
            Debug.Log(
                "[GB-UI] Recovered layout group '" + gameObject.name + "' -> " +
                (m_IsVertical ? "VerticalLayoutGroup" : "HorizontalLayoutGroup") +
                "; children=" + rectChildren.Count +
                "; spanX=" + horizontalSpan.ToString("0.##") +
                "; spanY=" + verticalSpan.ToString("0.##"));
        }
    }
}
