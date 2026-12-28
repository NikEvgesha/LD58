using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MarketUI : MonoBehaviour
{
    [SerializeField] MarketItemsList _marketItems;
    readonly List<(MarketItemData item,Button buy,Text price,Text stock)> offers=new();
    Text balance;
    public RectTransform Panel { get; private set; }

    public void Build(CryptUI ui,Transform parent,UnityAction ready)
    {
        Panel=ui.Panel(parent,"Crypt/Shop",1280,926);
        Panel.gameObject.SetActive(false);
        int y=195;
        foreach(var item in _marketItems.Values)
        {
            var row=ui.Pic(Panel,ui.Art.Frame(562,41),0,y,1124,82,item.Name);
            var button=ui.Clickable(row,()=>Buy(item));
            ui.Pic(row.transform,item.Icon,-496,0,66,66).preserveAspect=true;
            string key="Crypt/"+item.ConsumableType;
            ui.Caption(row.transform,key,-304,0,268,60,29,CryptUI.Ivory,TextAnchor.MiddleLeft);
            ui.Caption(row.transform,key+"/Use",35,0,390,64,24,CryptUI.Muted,TextAnchor.MiddleLeft);
            var stock=ui.Label(row.transform,"",298,0,100,48,23,CryptUI.Ivory,TextAnchor.MiddleCenter,true);
            var cost=ui.Pic(row.transform,ui.Art.Frame(77,29,"safe"),440,0,154,58);
            ui.Pic(cost.transform,ui.Art.Symbol("coin"),-43,0,32,32);
            var price=ui.Label(cost.transform,item.Price.ToString(),21,0,77,40,24,CryptUI.Gold,TextAnchor.MiddleCenter,true);
            offers.Add((item,button,price,stock));
            y-=92;
        }
        ui.Caption(Panel,"Crypt/Buy",-281,-256,556,48,26,CryptUI.Muted,TextAnchor.MiddleLeft);
        ui.Pic(Panel,ui.Art.Symbol("coin"),361,-256,40,40);
        balance=ui.Label(Panel,"",477,-256,166,54,33,CryptUI.Gold,TextAnchor.MiddleLeft,true);
        ui.Command(Panel,"Crypt/Enter",0,-349,590,true,ready);
    }

    void Buy(MarketItemData item)
    {
        if(!G.Currency.RemoveCurrency(item.Price)) return;
        G.Inventory.AddConsumable(item);
        Refresh();
    }

    public void Refresh()
    {
        int coins=G.Currency.Coins;
        balance.text=coins.ToString();
        foreach(var offer in offers)
        {
            bool available=offer.item.Price<=coins;
            offer.buy.interactable=available;
            offer.price.color=CryptArt.Tint(available ? CryptUI.Gold : 0xff8797);
            offer.stock.text="x "+G.Inventory.Consumables[offer.item];
        }
    }
}
