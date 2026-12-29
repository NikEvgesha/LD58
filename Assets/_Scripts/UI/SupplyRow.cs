using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Both panels use the same order, icons, selection and localised descriptions.
// Only the shop attaches a purchase button to the bottom of each card.
internal sealed class SupplyRow
{
    readonly Dictionary<MarketItemData,Text> amounts=new();
    readonly Sprite normal,selected;
    Image active;
    Text description;

    public SupplyRow(CryptUI ui,Transform parent,MarketItemsList list,
                     Action<Transform,MarketItemData> addPurchase=null)
    {
        normal=ui.Art.ShopCard(false);
        selected=ui.Art.ShopCard(true);
        int x=-(list.Values.Count-1)*161;
        foreach(var item in list.Values)
        {
            string key="Crypt/"+item.ConsumableType;
            var card=ui.Pic(parent,normal,x,21,304,464,key+" card");
            var root=card.transform;
            ui.Pic(root,ui.Art.ShopSetting(item.ConsumableType),0,93,264,248);
            int size=item.ConsumableType==ConsumableType.Picklock ? 172 : 192;
            ui.Pic(root,ui.Art.ShopIcon(item.ConsumableType),0,93,size,size,"Icon");
            ui.Caption(root,key,0,-78,266,94,36).lineSpacing=.88f;
            var help=ui.Caption(parent,key+"/Use",0,-269,1430,86,44);
            help.gameObject.SetActive(false);
            card.raycastTarget=true;
            card.gameObject.AddComponent<CardPreview>().show=()=>Preview(card,help);
            if(!active) Preview(card,help);

            if(addPurchase!=null)
            {
                ui.Pic(root,ui.Art.Symbol("bag"),78,193,34,34);
                amounts[item]=ui.Label(root,"",114,193,46,35,26,CryptUI.Ivory,TextAnchor.MiddleCenter,true);
                addPurchase(root,item);
            }
            else
            {
                ui.Caption(root,"Bag/Stock",-37,-166,145,56,30,CryptUI.Muted);
                amounts[item]=ui.Label(root,"",76,-166,78,52,34,CryptUI.Gold,TextAnchor.MiddleCenter,true);
                SetAmount(item,G.Inventory.Consumables[item]);
            }
            x+=322;
        }
    }

    void Preview(Image card,Text help)
    {
        if(active==card) return;
        if(active) active.sprite=normal;
        if(description) description.gameObject.SetActive(false);
        active=card;
        active.sprite=selected;
        description=help;
        description.gameObject.SetActive(true);
    }

    public void SetAmount(MarketItemData item,int count) => amounts[item].text=count.ToString();
}
