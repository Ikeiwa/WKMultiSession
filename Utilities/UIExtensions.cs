using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace WKMultiSession.Utilities;

public enum HorizontalAnchor
{
    Left,
    Center,
    Right,
    Stretch
}
    
public enum VerticalAnchor
{
    Bottom,
    Center,
    Top,
    Stretch
}

public static class UIExtensions
{
    extension(RectTransform transform)
    {
        public void SetAnchor(HorizontalAnchor horizontalAnchor,
            VerticalAnchor verticalAnchor)
        {
            if (!transform) return;
        
            float xMin = transform.anchorMin.x;
            float xMax = transform.anchorMax.x;
            float yMin = transform.anchorMin.y;
            float yMax = transform.anchorMax.y;

            switch (horizontalAnchor)
            {
                case HorizontalAnchor.Left:
                    xMin = xMax = 0f;
                    break;
                case HorizontalAnchor.Center:
                    xMin = xMax = 0.5f;
                    break;
                case HorizontalAnchor.Right:
                    xMin = xMax = 1f;
                    break;
                case HorizontalAnchor.Stretch:
                    xMin = 0f;
                    xMax = 1f;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(horizontalAnchor), horizontalAnchor, null);
            }

            switch (verticalAnchor)
            {
                case VerticalAnchor.Bottom:
                    yMin = yMax = 0f;
                    break;
                case VerticalAnchor.Center:
                    yMin = yMax = 0.5f;
                    break;
                case VerticalAnchor.Top:
                    yMin = yMax = 1f;
                    break;
                case VerticalAnchor.Stretch:
                    yMin = 0f;
                    yMax = 1f;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(verticalAnchor), verticalAnchor, null);
            }
        
            transform.anchorMin = new Vector2(xMin, yMin);
            transform.anchorMax = new Vector2(xMax, yMax);
        }

        public void SetTransform(HorizontalAnchor horizontalAnchor,
            VerticalAnchor verticalAnchor, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            if(!transform) return;
            transform.SetAnchor(horizontalAnchor, verticalAnchor);
            transform.anchoredPosition = anchoredPosition;
            transform.sizeDelta = sizeDelta;
        }

        public void CopyFrom(RectTransform from)
        {
            if(!transform || !from) return;
            
            transform.anchorMin = from.anchorMin;
            transform.anchorMax = from.anchorMax;
            transform.offsetMin = from.offsetMin;
            transform.offsetMax = from.offsetMax;
            transform.sizeDelta = from.sizeDelta;
            transform.pivot = from.pivot;
            transform.anchoredPosition3D = from.anchoredPosition3D;
            transform.localRotation = from.localRotation;
            transform.localScale = from.localScale;
        }
        
        public void SetSize(Vector2 newSize)
        {
            if (!transform) return;
        
            Vector2 oldSize = transform.rect.size;
            Vector2 deltaSize = newSize - oldSize;
            transform.offsetMin -= new Vector2(deltaSize.x * transform.pivot.x, deltaSize.y * transform.pivot.y);
            transform.offsetMax += new Vector2(deltaSize.x * (1f - transform.pivot.x), deltaSize.y * (1f - transform.pivot.y));
        }

        public float Width
        {
            get => transform.rect.width;
            set => transform.SetSize(new Vector2(value, transform.rect.size.y));
        }
        
        public float Height
        {
            get => transform.rect.height;
            set => transform.SetSize(new Vector2(transform.rect.size.x, value));
        }
    }
    
    extension(UnityEventBase evt)
    {
        public void Clear()
        {
            evt.RemoveAllListeners();
            evt.m_PersistentCalls.Clear();
            evt.DirtyPersistentCalls();
        }
    }
}