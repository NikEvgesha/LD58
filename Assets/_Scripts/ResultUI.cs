using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// The market can only be opened at the counter. Results never grant a second payout.
public class ResultUI : MonoBehaviour
{
    const int PageSize=9;
    CryptUI ui;
    RectTransform shade, results, items, pager, current;
    CollectionUI collection;
    MarketUI market;
    Text pageNumber, total, outcome;
    Button previous, next;
    Button descend, home, album;
    IReadOnlyList<KeyValuePair<CollectableItemData,int>> loot;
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
        results.gameObject.SetActive(false);
        album=ui.Command(results,"Crypt/Collection",-374,-303,352,false,()=>Show(collection.Panel));
        home=ui.Command(results,"Surface/Return",0,-303,370,true,()=>LeaveResults(false));
        descend=ui.Command(results,"Surface/Descend",374,-303,352,true,()=>LeaveResults(true));
        collection.Build(ui,shade,Back);
        market.Build(ui,shade,CloseShop,()=>Show(collection.Panel));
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

    public void OpenShop()
    {
        if (!G.Game.IsSurface || !G.CanPlay) return;
        G.IsPaused=true;
        G.Control.CursorActive=true;
        ui.Hud.gameObject.SetActive(false);
        if(!shade) CreatePanels();
        shade.gameObject.SetActive(true);
        collection.Refresh();
        market.Refresh();
        Show(market.Panel);
    }

    void LateUpdate()
    {
        if (!shade || !shade.gameObject.activeSelf) return;
        if (!G.Input.Menu.triggered && UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;
        if (current==collection.Panel) Back();
        else if (current==market.Panel) CloseShop();
    }

    void Back() => Show(G.Game.IsSurface ? market.Panel : results);

    void CloseShop()
    {
        shade.gameObject.SetActive(false);
        ui.Hud.gameObject.SetActive(true);
        G.IsPaused=false;
        G.Control.CursorActive=false;
    }

    void LeaveResults(bool deeper)
    {
        shade.gameObject.SetActive(false);
        if(deeper) G.Game.Descend();
        else G.Game.ReturnToShop();
    }

    public void OnGameEnd(bool win)
    {
        if(!win) return;
        if(!shade) CreatePanels();
        loot=G.Game.Recovered;
        total.text="+"+G.Game.Reward;
        outcome.text=ui.Tr("Crypt/Win");
        bool more=G.Game.Floor<3;
        descend.gameObject.SetActive(more);
        album.GetComponent<RectTransform>().anchoredPosition=new Vector2(more ? -374 : -196,-303);
        home.GetComponent<RectTransform>().anchoredPosition=new Vector2(more ? 0 : 196,-303);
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
