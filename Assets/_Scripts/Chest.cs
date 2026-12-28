using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct Reward
{
    public CollectableItem item;
    public float weight;
}

public class Chest : DungeonTreasures
{
    [SerializeField] private List<Reward> _rewards;
    [SerializeField] private Transform _itemPoint;
    [SerializeField] private MarketItemData _cons;
    private InteractionPanel _interactionPanel;
    private Animator _animator;
    private BoxCollider _interactionTriggerCollider;
    private AudioSource _audioSource;

    private bool _opened;

    // Shared by the chests in this expedition, including the next floor.
    internal sealed class RewardHistory { public CollectableItem Previous; }
    internal RewardHistory History { get; set; }

    private void Awake()
    {
        _interactionTriggerCollider = GetComponent<BoxCollider>();
        _interactionPanel = GetComponentInChildren<InteractionPanel>();
        _audioSource = GetComponent<AudioSource>();
        _animator = GetComponent<Animator>();
        _interactionPanel.gameObject.SetActive(false);
    }

    public void _OnRaycastHit()
    {
        if (_opened) return;
        if (G.Inventory.Consumables[_cons] > 0)
        {
            ShowInteractionPanel(true);
        } else
        {
            G.Inventory.NoConsumable.Invoke(_cons);
        }
    }

    public void _OnRaycastNoHit()
    {
        if (_opened) return;
        ShowInteractionPanel(false);
    }



    private void ShowInteractionPanel(bool show)
    {
        _interactionPanel.gameObject.SetActive(show);
    }


    public void Open()
    {
        if (_opened || !G.CanPlay || !G.Inventory.RemoveConsumable(_cons)) return;
        _audioSource.Play();
        _opened = true;
        _animator.SetTrigger("Open");
        Destroy(_interactionPanel.gameObject);
        _interactionTriggerCollider.enabled = false;
        SpawnReward();

    }

    private void SpawnReward()
    {
        var skip = History?.Previous;
        float total = 0;
        foreach (var reward in _rewards)
            if (reward.item && reward.item != skip && reward.weight > 0)
                total += reward.weight;

        // A single-item chest can still pay out on consecutive openings.
        var selected = skip;
        if (total > 0)
        {
            float roll = UnityEngine.Random.Range(0f, total);
            foreach (var reward in _rewards)
            {
                if (!reward.item || reward.item == skip || reward.weight <= 0) continue;
                selected = reward.item;
                roll -= reward.weight;
                if (roll <= 0) break;
            }
        }

        if (!selected) return;
        if (History != null) History.Previous = selected;
        Instantiate(selected.gameObject, _itemPoint);
    }
}
