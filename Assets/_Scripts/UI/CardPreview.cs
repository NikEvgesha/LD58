using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Leave wheel and drag events to the backpack's parent ScrollRect.
internal sealed class CardPreview : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public Action show;

    public void OnPointerEnter(PointerEventData data) => show();
    public void OnPointerClick(PointerEventData data) => show();
}
