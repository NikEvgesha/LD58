using System;
using UnityEngine;

[Serializable]
public struct CollectableItemData
{
    public string Name;
    public ItemType Type;
    public Rarity Rarity;
    public int Price;
    public Sprite Icon;
    public string Description;
}


[RequireComponent(typeof(Outline))]
public class CollectableItem : MonoBehaviour
{
    [SerializeField] private CollectableItemData _data;
    [SerializeField] private InteractionPanel _interactionPanel;
    private Outline _outline;
    public static CollectableItem Focused { get; private set; }
    public float PickupProgress => _interactionPanel.Progress;

    public CollectableItemData Data => _data;

    private void Awake()
    {
        _interactionPanel = GetComponentInChildren<InteractionPanel>();
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
        _interactionPanel.gameObject.SetActive(false);
    }


    public void OnPlayerViewOn()
    {
        Focused = this;
        SetOutline(true);
        SetInteractionPanel(true);
    }

    public void OnPlayerViewOff()
    {
        if (Focused == this) Focused = null;
        SetOutline(false);
        SetInteractionPanel(false);
    }


    private void SetOutline(bool show)
    {
        _outline.enabled = show;
    }

    private void OnDisable()
    {
        if (Focused == this) OnPlayerViewOff();
    }

    public void UseHudPrompt()
    {
        // Leave the input handler active and preserve the world canvas on touch devices.
        if (_interactionPanel.TryGetComponent<Canvas>(out var canvas)) canvas.enabled = false;
    }

    private void SetInteractionPanel(bool visible)
    {
        _interactionPanel.gameObject.SetActive(visible);
    }


    public void _Collect()
    {
        G.Inventory.Add(this);

    }

}
