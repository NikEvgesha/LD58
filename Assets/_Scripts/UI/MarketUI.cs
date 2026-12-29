using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MarketUI : MonoBehaviour
{
    [SerializeField] MarketItemsList _marketItems;
    sealed class Offer
    {
        public MarketItemData item;
        public Button buy;
        public Text action,price;
    }

    readonly List<Offer> offers=new();
    Text balance;
    SupplyRow cards;
    RectTransform supplies, upgrades;
    Image stockTab, upgradeTab;
    UpgradeShelf shelf;
    CryptUI screen;
    public RectTransform Panel { get; private set; }

    public void Build(CryptUI ui,Transform parent,UnityAction close,UnityAction collection)
    {
        screen=ui;
        Panel=ui.Panel(parent,"Crypt/Shop",1760,956);
        Panel.gameObject.SetActive(false);

        var purse=ui.Pic(Panel,ui.Art.Frame(117,39,"safe"),645,336,234,78,"Wallet");
        ui.Pic(purse.transform,ui.Art.Symbol("coin"),-68,0,52,52);
        balance=ui.Label(purse.transform,"",28,0,134,54,39,CryptUI.Gold,TextAnchor.MiddleCenter,true);

        supplies=ui.Stretch(Panel,"Supplies");
        upgrades=ui.Stretch(Panel,"Permanent upgrades");
        stockTab=ui.Command(Panel,"Bag/Supplies",-680,336,218,false,()=>SelectTab(false)).image;
        upgradeTab=ui.Command(Panel,"Upgrade/Tabs",-425,336,266,false,()=>SelectTab(true)).image;
        cards=new SupplyRow(ui,supplies,_marketItems,(root,item)=>BuildPurchase(ui,root,item));
        shelf=new UpgradeShelf(ui,upgrades,Refresh);
        SelectTab(false);
        G.LocalizationManager.OnLanguageChanged+=RefreshLanguage;
        ui.Command(Panel,"Crypt/Collection",-268,-375,510,false,collection);
        ui.Command(Panel,"Surface/Leave",268,-375,510,true,close);
    }

    void OnDestroy()
    {
        if(G.LocalizationManager) G.LocalizationManager.OnLanguageChanged-=RefreshLanguage;
    }

    void RefreshLanguage(string language) => Refresh();

    void SelectTab(bool permanent)
    {
        supplies.gameObject.SetActive(!permanent);
        upgrades.gameObject.SetActive(permanent);
        stockTab.sprite=screen.Art.Frame(109,39,permanent ? "slate" : "crimson");
        upgradeTab.sprite=screen.Art.Frame(133,39,permanent ? "crimson" : "slate");
        if(permanent) Refresh();
    }

    void BuildPurchase(CryptUI ui,Transform root,MarketItemData item)
    {
        var cost=ui.Pic(root,ui.Art.Frame(127,39,"safe"),0,-166,254,78,item.Name);
        var button=ui.Clickable(cost,()=>Buy(item));
        var action=ui.Caption(cost.transform,"Crypt/Buy",-54,0,112,56,32);
        ui.Pic(cost.transform,ui.Art.Symbol("coin"),26,0,36,36);
        var price=ui.Label(cost.transform,item.Price.ToString(),79,0,65,46,30,
            CryptUI.Gold,TextAnchor.MiddleCenter,true);
        offers.Add(new Offer {item=item,buy=button,action=action,price=price});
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
        if(upgrades.gameObject.activeSelf) shelf.Refresh(coins);
        foreach(var offer in offers)
        {
            bool available=offer.item.Price<=coins;
            offer.buy.interactable=available;
            offer.action.color=CryptArt.Tint(available ? CryptUI.Ivory : CryptUI.Muted);
            offer.price.color=CryptArt.Tint(available ? CryptUI.Gold : 0xff8797);
            cards.SetAmount(offer.item,G.Inventory.Consumables[offer.item]);
        }
    }
}
