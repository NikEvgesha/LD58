using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int _safeBagCapacity = 3;
    [SerializeField] private MarketItemsList _marketItems;
    private List<CollectableItem> _items;
    private List<CollectableItem> _safeItems;
    private HashSet<CollectableItemData> _collected;
    private Dictionary<MarketItemData, int> _consumables;
    private AudioSource _audioSource;

    public bool IsReady { get; private set; }
    public int SafeBagCapacity => _safeBagCapacity;
    public HashSet<CollectableItemData> Collected => _collected;
    public Dictionary<MarketItemData, int> Consumables => _consumables;

    [HideInInspector]
    public UnityEvent<ReadOnlyCollection<CollectableItem>> ItemsUpdated;
    [HideInInspector]
    public UnityEvent<ReadOnlyCollection<CollectableItem>> SafeItemsUpdated;
    [HideInInspector]
    public UnityEvent NoSpaceInSafeBag;
    [HideInInspector]
    public UnityEvent<CollectableItem> NewItem;
    [HideInInspector]
    public UnityEvent<MarketItemData, int> ConsumablesUpdated;
    [HideInInspector]
    public UnityEvent<MarketItemData> ItemUsed;
    [HideInInspector]
    public UnityEvent<MarketItemData> NoConsumable;



    public ReadOnlyCollection<CollectableItem> Items => _items.AsReadOnly();
    public ReadOnlyCollection<CollectableItem> SafeItems => _safeItems.AsReadOnly();
    public ReadOnlyCollection<CollectableItem> AllItems => _items.Concat(_safeItems).ToList().AsReadOnly();

    private void Awake()
    {
        if (G.Inventory == null)
        {
            G.Inventory = this;
        }
        else
        {
            Destroy(this);
        }
        _items = new();
        _safeItems = new();
        _collected = new();
        _consumables = new();
        _audioSource = GetComponent<AudioSource>();
    }


    public void Init()
    {
        G.Game.GameStart.AddListener(ResetInventory);
        foreach (MarketItemData item in _marketItems.Values)
        {
            _consumables.Add(item, Mathf.Max(0, G.SaveManager.LoadItem(item)));
        }
        IsReady = true;
    }

    private void ResetInventory()
    {
        _items.Clear();
        _safeItems.Clear();
        SafeItemsUpdated?.Invoke(_safeItems.AsReadOnly());
        ItemsUpdated?.Invoke(_items.AsReadOnly());
    }



    public void Add(CollectableItem item, bool tryAddSafe=true)
    {
        if (!G.CanPlay || !item || _items.Contains(item) || _safeItems.Contains(item)) return;
        _audioSource?.Play();
        if (tryAddSafe && _safeItems.Count < _safeBagCapacity)
        {
            _safeItems.Add(item);
            SafeItemsUpdated?.Invoke(_safeItems.AsReadOnly());
        } else
        {
            _items.Add(item);
            ItemsUpdated?.Invoke(_items.AsReadOnly());
        }
        
        if (!_collected.Contains(item.Data))
        {
            _collected.Add(item.Data);
            NewItem?.Invoke(item);
        }

        //item.transform.SetParent(PlayerManager.Instance.transform);
        item.gameObject.SetActive(false);
        
    }

    public void Remove(CollectableItem item)
    {
        if (_safeItems.Remove(item))
        {
            SafeItemsUpdated?.Invoke(_safeItems.AsReadOnly());
        } else if (_items.Remove(item))
        {
            ItemsUpdated?.Invoke(_items.AsReadOnly());
        }
            
        //item.position = 
        
    }


    public List<KeyValuePair<CollectableItemData, int>> GetResultItems(bool all)
    {
        
        Dictionary<CollectableItemData, int> itemsCount = new Dictionary<CollectableItemData, int>();

        foreach (CollectableItem item in _safeItems)
        {
            if (itemsCount.ContainsKey(item.Data))
            {
                itemsCount[item.Data]++;
            }
            else
            {
                itemsCount.Add(item.Data, 1);
            }
        }


        if (all)
        {
            foreach (CollectableItem item in _items)
            {
                if (itemsCount.ContainsKey(item.Data))
                {
                    itemsCount[item.Data]++;
                }
                else
                {
                    itemsCount.Add(item.Data, 1);
                }
            }
        }


        return itemsCount.OrderByDescending(x => x.Value).ToList();
    }


    public void TryMoveToSafe(CollectableItem item)
    {
        if (_safeItems.Count >= _safeBagCapacity)
        {
            NoSpaceInSafeBag?.Invoke();
            return;
        }

        if (!_items.Remove(item)) return;
        _safeItems.Add(item);
        SafeItemsUpdated?.Invoke(_safeItems.AsReadOnly());
        ItemsUpdated?.Invoke(_items.AsReadOnly());

    }

    public void MoveToMain(CollectableItem item)
    {
        if (!_safeItems.Remove(item)) return;
        _items.Add(item);
        SafeItemsUpdated?.Invoke(_safeItems.AsReadOnly());
        ItemsUpdated?.Invoke(_items.AsReadOnly());
    }



    public void AddConsumable(MarketItemData itemData)
    {
        if (_consumables.ContainsKey(itemData)) {
            _consumables[itemData]++;
            ConsumablesUpdated?.Invoke(itemData, _consumables[itemData]);
            G.SaveManager.SaveItem(itemData, _consumables[itemData]);
        }
    }

    public bool RemoveConsumable(MarketItemData itemData)
    {
        if (_consumables.ContainsKey(itemData) && _consumables[itemData] > 0) {
            _consumables[itemData]--;
            ConsumablesUpdated?.Invoke(itemData, _consumables[itemData]);
            G.SaveManager.SaveItem(itemData, _consumables[itemData]);
            return true;
        }
        //NoConsumable?.Invoke(itemData);
        return false;
    }


    public void TryUse(MarketItemData item)
    {
        if (!item || !G.CanPlay || G.Game.IsSurface) return;
        var stats = G.PlayerStatManager;
        if (item.ConsumableType == ConsumableType.HealPotion && stats.HP >= stats.MaxHP) return;
        if (item.ConsumableType == ConsumableType.FearPotion && stats.Fear <= 0) return;
        if (RemoveConsumable(item)) ItemUsed?.Invoke(item);
    }

    public void SetCollected(List<CollectableItemData> itemsData)
    {
        _collected = new HashSet<CollectableItemData>(itemsData);
    }

}
