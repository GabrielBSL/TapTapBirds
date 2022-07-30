using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UITouchInteraction : MonoBehaviour, IPointerDownHandler
{
    public static UITouchInteraction Instance;

    public event Action<bool> TouchResponse;

    private void Awake()
    {
        Instance = this;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        TouchResponse?.Invoke(true);
    }
}
