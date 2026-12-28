using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Owns the three screens between runs. Only the GameEnd event pays out the loot.
public class ResultUI : MonoBehaviour
{
    const int PageSize=9;
    CryptUI ui;
    RectTransform shade, results, items, pager, current;
    CollectionUI collection;
    MarketUI market;
    Text pageNumber, total, outcome;
    Button previous, next;
    List<KeyValuePair<CollectableItemData,int>> loot;
    int page;

    public void Build(CryptUI screen)
    {
        ui=screen;
        collection=GetComponent<CollectionUI>();
        market=GetComponent<MarketUI>();
        G.Game.GameEnd.AddListener(OnGameEnd);
    }

    void OnDestroy()
    {
        if(G.Game) G.Game.GameEnd.RemoveListener(OnGameEnd);
    }

    void CreatePanels()
    {
        shade=ui.Stretch(transform,"Intermission");
        shade.gameObject.AddComponent<Image>().color=CryptArt.Tint(0x070510,195);
        results=ui.Panel(shade,"Crypt/Result",1260,850);
        items=ui.Node(results,"Recovered relics",0,0,1100,390);
        outcome=ui.Label(results,"",-318,-192,400,56,34,CryptUI.Ivory,TextAnchor.MiddleLeft);
        ui.Pic(results,ui.Art.Symbol("coin"),-96,-192,40,40);
        total=ui.Label(results,"",76,-192,272,50,34,CryptUI.Gold,TextAnchor.MiddleLeft,true);
        pager=ui.Node(results,"Pages",338,-192,342,64);
        previous=PageButton(-106,"<",-1);
        next=PageButton(106,">",1);
        pageNumber=ui.Label(pager,"",0,0,124,48,24,CryptUI.Ivory,TextAnchor.MiddleCenter,true);
        ui.Command(results,"Crypt/Collection",-268,-303,510,false,()=>Show(collection.Panel));
        ui.Command(results,"Crypt/Shop",268,-303,510,true,OpenShop);
        collection.Build(ui,shade,()=>Show(results),OpenShop);
        market.Build(ui,shade,NextGame);
    }

    Button PageButton(int x,string text,int change)
    {
        var image=ui.Pic(pager,ui.Art.Frame(32,28),x,0,64,56,text);
        ui.Label(image.transform,text,0,0,50,50,32,CryptUI.Gold,TextAnchor.MiddleCenter,true);
        return ui.Clickable(image,()=>DrawPage(page+change));
    }

    void Show(RectTransform panel)
    {
        if(current) current.gameObject.SetActive(false);
        current=panel;
        current.gameObject.SetActive(true);
    }

    void OpenShop()
    {
        market.Refresh();
        Show(market.Panel);
    }

    void NextGame()
    {
        shade.gameObject.SetActive(false);
        G.Game.OnGameStart();
    }

    public void OnGameEnd(bool win)
    {
        if(!shade) CreatePanels();
        loot=G.Inventory.GetResultItems(win);
        int value=loot.Sum(pair=>pair.Key.Price*pair.Value);
        G.Currency.AddCurrency(value);
        total.text="+"+value;
        outcome.text=ui.Tr(win ? "Crypt/Win" : "Crypt/Loss");
        collection.Refresh();
        shade.gameObject.SetActive(true);
        Show(results);
        G.Control.CursorActive=true;
        DrawPage(0);
    }

    void DrawPage(int index)
    {
        page=index;
        int pages=(loot.Count+PageSize-1)/PageSize;
        pager.gameObject.SetActive(pages>1);
        previous.interactable=page>0;
        next.interactable=page+1<pages;
        pageNumber.text=(page+1)+" / "+pages;
        foreach(Transform child in items) Destroy(child.gameObject);
        if(loot.Count==0)
            ui.Label(items,ui.Tr("Crypt/Empty"),0,12,990,90,36,CryptUI.Muted);

        int count=Mathf.Min(PageSize,loot.Count-index*PageSize);
        for(int i=0;i<count;i++)
        {
            var pair=loot[index*PageSize+i];
            var data=pair.Key;
            int columns=Mathf.Min(3,count);
            int x=(2*(i%3)-columns+1)*179;
            int y=24+((count-1)/3-2*(i/3))*58;
            var tile=ui.Pic(items,ui.Art.Frame(174,54),x,y,348,108);
            ui.Pic(tile.transform,data.Icon,-110,0,76,76).preserveAspect=true;
            ui.Label(tile.transform,ui.RelicName(data.Name),39,20,208,45,23,CryptUI.Ivory,TextAnchor.MiddleLeft);
            ui.Label(tile.transform,"x "+pair.Value,-17,-21,96,35,21,CryptUI.Muted,TextAnchor.MiddleLeft,true);
            ui.Pic(tile.transform,ui.Art.Symbol("coin"),61,-20,26,26);
            ui.Label(tile.transform,(data.Price*pair.Value).ToString(),116,-21,70,35,21,CryptUI.Gold,TextAnchor.MiddleLeft,true);
        }
    }
}
