using UnityEngine;

public class NotificationPanel : MonoBehaviour
{
    [SerializeField] private ItemNotification _newItemNotification;

    private void Start()
    {
        G.Inventory.NewItem.AddListener(ShowNotification);
        G.Game.GameEnd.AddListener(Clear);
    }

    private void OnDestroy()
    {
        if (G.Inventory) G.Inventory.NewItem.RemoveListener(ShowNotification);
        if (G.Game) G.Game.GameEnd.RemoveListener(Clear);
    }

    private void Clear(bool won)
    {
        foreach (var notice in GetComponentsInChildren<ItemNotification>())
            Destroy(notice.gameObject);
    }

    private void ShowNotification(CollectableItem item)
    {
        Instantiate(_newItemNotification, transform).Init(item.Data.Icon);
    }



}
