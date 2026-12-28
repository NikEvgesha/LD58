using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Shared visual language and input ownership for the in-game canvas.
public sealed class CryptUI : MonoBehaviour
{
    [SerializeField] Font lettering;
    [SerializeField] Font digits;
    internal readonly CryptArt Art=new();
    internal const int Ivory=0xffeabf, Gold=0xebbd79, Muted=0xbfb5c9;
    readonly Dictionary<Text,string> labels=new();
    readonly Dictionary<string,string> relicNames=new();
    public RectTransform Hud {get; private set;}
    public RectTransform Tools {get; private set;}
    public RectTransform Bag {get; private set;}
    public RectTransform Menu {get; private set;}
    RectTransform shade, current;
    float previousTimeScale;
    InventoryUI inventory;
    CollectableItem inspected;
    RectTransform pickup;
    Image pickupIcon, pickupProgress;
    Text pickupName, pickupPrice;
    public bool InMenu=>current==Menu;

    public void Build(ResultUI lobby)
    {
        LoadRelicNames();
        inventory=GetComponentInChildren<InventoryUI>();
        var settings=GetComponentInChildren<SettingUI>();
        Hud=Stretch(transform,"Crypt HUD");
        foreach(var bar in G.PlayerStatManager.GetComponentsInChildren<ValueBar>())
            Gauge(bar);
        Tools=Stretch(Hud,"Equipment");
        BuildPickup();
        Shortcut("bag", "B",-242,ToggleBag);
        Shortcut("menu", "Esc",-104,ToggleMenu);

        shade=Stretch(transform,"Backdrop");
        var veil=shade.gameObject.AddComponent<Image>();
        veil.color=CryptArt.Tint(0x070510,183);
        Bag=Panel(shade,"Inventory",1376,860,Close);
        Menu=Panel(shade,"Menu",806,718,Close);
        inventory.Build(this);
        settings.Build(this);
        Bag.gameObject.SetActive(false);
        Menu.gameObject.SetActive(false);
        shade.gameObject.SetActive(false);
        G.Game.GameEnd.AddListener(OnGameEnd);
        G.Game.GameStart.AddListener(OnGameStart);
        lobby.Build(this);
        if(G.LocalizationManager) G.LocalizationManager.OnLanguageChanged+=LanguageChanged;
    }

    void OnDestroy()
    {
        if(current) Time.timeScale=previousTimeScale;
        if(G.Game)
        {
            G.Game.GameEnd.RemoveListener(OnGameEnd);
            G.Game.GameStart.RemoveListener(OnGameStart);
        }
        if(G.LocalizationManager) G.LocalizationManager.OnLanguageChanged-=LanguageChanged;
        Art.Dispose();
    }

    public string Tr(string key)
    {
        var manager=G.LocalizationManager;
        return manager && manager.LocalizationData ? manager.LocalizationData.GetTranslation(key) : key;
    }

    void LanguageChanged(string language)
    {
        LoadRelicNames();
        if(inspected) pickupName.text=RelicName(inspected.Data.Name);
        foreach(var pair in labels) if(pair.Key) pair.Key.text=Tr(pair.Value);
        inventory.RefreshBag();
    }

    void LoadRelicNames()
    {
        relicNames.Clear();
        var manager=G.LocalizationManager;
        if(!manager || !manager.LocalizationData) return;
        foreach(var entry in manager.LocalizationData.Entries)
            if(entry.Key.StartsWith("Relic/",StringComparison.Ordinal))
                relicNames[entry.Key.Substring(6)]=Tr(entry.Key);
    }

    public string RelicName(string item) => relicNames.TryGetValue(item,out string title) ? title : item;

    void BuildPickup()
    {
        pickup=Pic(Tools,Art.Frame(280,53),0,213,560,106,"Pickup").rectTransform;
        pickup.anchorMin=pickup.anchorMax=new Vector2(.5f,0);
        pickupIcon=Pic(pickup,null,-219,0,82,82);
        pickupIcon.preserveAspect=true;
        pickupName=Label(pickup,"",-13,17,302,42,30,Ivory,TextAnchor.MiddleLeft);
        Pic(pickup,Art.Symbol("coin"),157,17,30,30);
        pickupPrice=Label(pickup,"",216,17,74,40,23,Gold,TextAnchor.MiddleLeft,true);
        var key=Pic(pickup,Art.Frame(19,16,"key"),-147,-21,38,32);
        Label(key.transform,"E",0,0,30,26,20,Gold,TextAnchor.MiddleCenter,true);
        Caption(pickup,"Crypt/Take",63,-21,346,36,23,Muted,TextAnchor.MiddleLeft);
        pickupProgress=Pic(pickup,null,-166,-42,0,4);
        pickupProgress.rectTransform.pivot=new Vector2(0,.5f);
        pickupProgress.color=CryptArt.Tint(Gold);
        pickup.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if(!pickup || G.Control.UseTouchControl) return;
        var item=CollectableItem.Focused;
        if(!item)
        {
            if(pickup.gameObject.activeSelf) pickup.gameObject.SetActive(false);
            inspected=null;
            return;
        }
        if(inspected!=item)
        {
            inspected=item;
            item.UseHudPrompt();
            pickupIcon.sprite=item.Data.Icon;
            pickupName.text=RelicName(item.Data.Name);
            pickupPrice.text=item.Data.Price.ToString();
            pickup.gameObject.SetActive(true);
        }
        pickupProgress.rectTransform.sizeDelta=new Vector2(404*item.PickupProgress,4);
    }

    public void ToggleBag()
    {
        if(!G.IsPaused) Show(current==Bag ? null : Bag);
    }
    public void ToggleMenu()
    {
        if(!G.IsPaused) Show(current ? null : Menu);
    }
    public void Close() => Show(null);
    void OnGameStart()
    {
        foreach(var bar in G.PlayerStatManager.GetComponentsInChildren<ValueBar>()) bar.SnapToTarget();
        Hud.gameObject.SetActive(true);
    }
    void OnGameEnd(bool win)
    {
        Show(null);
        Hud.gameObject.SetActive(false);
    }
    void Show(RectTransform panel)
    {
        // Keep menu input live. G.IsPaused is reserved for the end-of-run screen.
        if(!current && panel)
        {
            previousTimeScale=Time.timeScale;
            Time.timeScale=0;
        }
        else if(current && !panel) Time.timeScale=previousTimeScale;
        if(current) current.gameObject.SetActive(false);
        current=panel;
        Tools.gameObject.SetActive(!current);
        shade.gameObject.SetActive(current);
        if(current)
        {
            current.gameObject.SetActive(true);
            if(current==Bag) inventory.RefreshBag();
        }
        G.Control.CursorActive=current || G.IsPaused;
        var events=UnityEngine.EventSystems.EventSystem.current;
        if(events) events.SetSelectedGameObject(null);
    }

    public RectTransform Node(Transform parent,string title,float x,float y,float width,float height)
    {
        var rect=new GameObject(title,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.gameObject.layer=gameObject.layer;
        rect.sizeDelta=new Vector2(width,height);
        rect.anchoredPosition=new Vector2(x,y);
        return rect;
    }
    public RectTransform Stretch(Transform parent,string title)
    {
        var rect=Node(parent,title,0,0,0,0);
        rect.anchorMin=Vector2.zero;
        rect.anchorMax=Vector2.one;
        return rect;
    }
    public Image Pic(Transform parent,Sprite art,float x,float y,int width,int height,string title=null)
    {
        var image=Node(parent,title ?? (art ? art.name : "Image"),x,y,width,height).gameObject.AddComponent<Image>();
        image.raycastTarget=false;
        image.sprite=art;
        return image;
    }
    public Text Label(Transform parent,string text,float x,float y,int width,int height,int size,
                      int color=Ivory,TextAnchor align=TextAnchor.MiddleCenter,bool number=false)
    {
        var label=Node(parent,"Label",x,y,width,height).gameObject.AddComponent<Text>();
        label.font=number ? digits : lettering;
        label.raycastTarget=false;
        label.fontSize=size;
        label.resizeTextForBestFit=true;
        label.resizeTextMinSize=Mathf.Min(15,size);
        label.resizeTextMaxSize=size;
        label.horizontalOverflow=HorizontalWrapMode.Wrap;
        label.verticalOverflow=VerticalWrapMode.Truncate;
        label.alignment=align;
        label.color=CryptArt.Tint(color);
        label.text=text;
        var shadow=label.gameObject.AddComponent<Shadow>();
        shadow.effectColor=CryptArt.Tint(0x040209,224);
        shadow.effectDistance=new Vector2(1.5f,-2);
        return label;
    }
    public Text Caption(Transform parent,string key,float x,float y,int width,int height,int size,
                         int color=Ivory,TextAnchor align=TextAnchor.MiddleCenter)
    {
        var label=Label(parent,Tr(key),x,y,width,height,size,color,align);
        label.name=key;
        labels.Add(label,key);
        return label;
    }
    public Button Clickable(Image target,UnityAction action)
    {
        target.raycastTarget=true;
        var button=target.gameObject.AddComponent<Button>();
        button.targetGraphic=target;
        button.navigation=new Navigation {mode=Navigation.Mode.None};
        var colors=button.colors;
        colors.normalColor=new Color(.82f,.82f,.82f);
        colors.highlightedColor=new Color(1,.96f,.86f);
        colors.pressedColor=new Color(.68f,.59f,.52f);
        colors.selectedColor=colors.normalColor;
        colors.colorMultiplier=1.23f;
        colors.fadeDuration=.09f;
        button.colors=colors;
        button.onClick.AddListener(action);
        return button;
    }

    public RectTransform Panel(Transform parent,string title,int width,int height,UnityAction onClose=null)
    {
        var panel=Pic(parent,Art.Panel(width/2,height/2),0,-23,width,height,title+" panel");
        var behind=panel.gameObject.AddComponent<Shadow>();
        behind.effectColor=CryptArt.Tint(0x000000,150);
        behind.effectDistance=new Vector2(0,-10);
        int top=height/2;
        Pic(panel.transform,Art.Crest(),0,top-28,470,156);
        Caption(panel.transform,title,0,top-142,width-260,83,62);
        Pic(panel.transform,Art.Rule(228),0,top-197,456,26);
        if(onClose==null) return panel.rectTransform;
        var close=Pic(panel.transform,Art.Frame(29,29),width/2-77,top-77,58,58,"Close");
        Pic(close.transform,Art.Symbol("close"),0,0,36,36);
        Clickable(close,onClose);
        return panel.rectTransform;
    }

    public Button Command(Transform panel,string key,int x,int y,int width,bool primary,UnityAction action)
    {
        var image=Pic(panel,Art.Frame(width/2,39,primary ? "crimson" : "slate"),x,y,width,78,key);
        Caption(image.transform,key,0,1,width-44,58,36,primary ? Ivory : Gold);
        return Clickable(image,action);
    }

    void Shortcut(string icon,string key,int x,UnityAction action)
    {
        var back=Pic(Tools,Art.Frame(54,38),x,68,108,76,icon);
        back.rectTransform.anchorMin=back.rectTransform.anchorMax=Vector2.right;
        Pic(back.transform,Art.Symbol(icon),-19,0,44,44);
        Label(back.transform,key,23,0,44,36,21,Gold,TextAnchor.MiddleCenter,true);
        Clickable(back,action);
    }

    void Gauge(ValueBar bar)
    {
        bool right=bar.HighIsDanger;
        int toward=right ? -1 : 1;
        var holder=Node(Hud,right ? "Dread" : "Vitality",toward*305,-76,538,126);
        holder.anchorMin=holder.anchorMax=new Vector2(right ? 1 : 0,1);
        var rail=Pic(holder,Art.Rail(),0,0,538,114);
        rail.rectTransform.localScale=new Vector3(toward,1,1);
        var fill=Pic(holder,Art.Meter(right),toward*27,-6,400,24);
        fill.type=Image.Type.Filled;
        fill.fillMethod=Image.FillMethod.Horizontal;
        fill.fillOrigin=right ? 1 : 0;
        Pic(holder,Art.Ticks(),toward*27,-6,400,24);
        Pic(holder,Art.Badge(right),toward*-206,0,126,126);
        Caption(holder,right ? "Dread" : "Health",-toward*30,30,190,32,27,
                right ? 0xe2caff : 0xffdbaf,right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft);
        var counter=Label(holder,"",toward*128,28,127,31,20,Ivory,
            right ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight,true);
        bar.Bind(holder,fill,counter);
    }
}
