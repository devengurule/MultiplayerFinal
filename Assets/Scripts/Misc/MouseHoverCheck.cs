using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class MouseHoverCheck : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public static event Action<bool> IsHovering;

    public void OnPointerEnter(PointerEventData eventData)
    {
        IsHovering?.Invoke(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        IsHovering?.Invoke(false);
    }
}
