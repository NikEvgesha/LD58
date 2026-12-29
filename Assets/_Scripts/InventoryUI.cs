using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryUI : ManagedBehaviour
{
    [SerializeField] InputAction _inventoryAction, _usable1, _usable2, _usable3;
    [SerializeField] MarketItemsList _marketList;
    const int Columns=4,Rows=2,StepX=270,StepY=262,Gap=14;
    const int GridWidth=Columns*StepX-Gap,GridHeight=Rows*StepY-Gap;
    RectTransform loot,supplies;
    Image lootTab,stockTab;
    Text description;
    Cell inspected;
    SupplyRow stock;
    CryptUI ui;
    RectTransform content;
    Text worth, capacity, hint;
    ScrollRect scroll;
    float warningUntil;
    readonly List<Cell> main=new();
    readonly List<Cell> safe=new();
    readonly Dictionary<MarketItemData,Text> counters=new();
    readonly List<Quick> quick=new();

    sealed class Cell
    {
        public CollectableItem item;
        public Button button;
        public Image icon,coin,empty,setting;
        public Sprite normal,selected;
        public Text title,price;
    }

    sealed class Quick
    {
        public MarketItemData item;
        public Button button;
        public Image icon;
        public Text amount;
    }

    void Awake()
    {
        if (_inventoryAction == null || _inventoryAction.bindings.Count == 0)
            _inventoryAction=new InputAction("Inventory",InputActionType.Button,"<Keyboard>/b");
    }

    void OnEnable()
    {
        _inventoryAction.Enable();
        _usable1?.Enable(); _usable2?.Enable(); _usable3?.Enable();
    }

    void OnDisable()
    {
        _inventoryAction.Disable();
        _usable1?.Disable(); _usable2?.Disable(); _usable3?.Disable();
    }

    void OnDestroy()
    {
        if(!G.Inventory) return;
        G.Inventory.ItemsUpdated.RemoveListener(RefreshItems);
        G.Inventory.SafeItemsUpdated.RemoveListener(RefreshItems);
        G.Inventory.ConsumablesUpdated.RemoveListener(UpdateConsumables);
        G.Inventory.NoSpaceInSafeBag.RemoveListener(Full);
        G.Inventory.NoConsumable.RemoveListener(Missing);
    }

    public void Build(CryptUI screen)
    {
        ui=screen;
        BuildBelt();
        lootTab=ui.Command(ui.Bag,"Bag/Loot",-531,333,336,false,()=>ShowSupplies(false)).image;
        stockTab=ui.Command(ui.Bag,"Bag/Supplies",531,333,336,false,()=>ShowSupplies(true)).image;
        supplies=ui.Stretch(ui.Bag,"Supplies");
        stock=new SupplyRow(ui,supplies,_marketList);
        ui.Caption(supplies,"Bag/Use",0,-369,1472,66,32,CryptUI.Muted);
        loot=ui.Stretch(ui.Bag,"Loot");
        BuildLoot();
        ShowSupplies(false);
        G.Inventory.ItemsUpdated.AddListener(RefreshItems);
        G.Inventory.SafeItemsUpdated.AddListener(RefreshItems);
        G.Inventory.ConsumablesUpdated.AddListener(UpdateConsumables);
        G.Inventory.NoSpaceInSafeBag.AddListener(Full);
        G.Inventory.NoConsumable.AddListener(Missing);
        RefreshBag();
    }

    void ShowSupplies(bool show)
    {
        loot.gameObject.SetActive(!show);
        supplies.gameObject.SetActive(show);
        lootTab.sprite=ui.Art.Frame(168,39,show ? "slate" : "crimson");
        stockTab.sprite=ui.Art.Frame(168,39,show ? "crimson" : "slate");
        lootTab.GetComponentInChildren<Text>().color=CryptArt.Tint(show ? CryptUI.Gold : CryptUI.Ivory);
        stockTab.GetComponentInChildren<Text>().color=CryptArt.Tint(show ? CryptUI.Ivory : CryptUI.Gold);
    }

    public void OpenBag()
    {
        ShowSupplies(false);
        RefreshBag();
    }

    void BuildLoot()
    {
        ui.Pic(loot,ui.Art.Symbol("bag"),-782,231,52,52);
        ui.Caption(loot,"Pack",-540,230,410,58,40,CryptUI.Ivory,TextAnchor.MiddleLeft);
        ui.Pic(loot,ui.Art.Symbol("coin"),137,232,38,38);
        worth=ui.Label(loot,"",218,230,108,44,30,CryptUI.Gold,TextAnchor.MiddleLeft,true);
        ui.Pic(loot,ui.Art.Symbol("lock"),343,231,46,46);
        ui.Caption(loot,"SecureBag",518,230,280,56,38,CryptUI.Gold,TextAnchor.MiddleLeft);
        capacity=ui.Label(loot,"",748,230,124,48,28,CryptUI.Ivory,TextAnchor.MiddleRight,true);
        var spine=ui.Pic(loot,ui.Art.Rule(290),287,-35,580,26);
        spine.transform.localRotation=Quaternion.Euler(0,0,90);

        var view=ui.Node(loot,"Pack viewport",-277,-68,GridWidth,GridHeight);
        view.gameObject.AddComponent<RectMask2D>();
        view.gameObject.AddComponent<Image>().color=Color.clear;
        content=ui.Node(view,"Relics",0,0,GridWidth,GridHeight);
        content.pivot=content.anchorMin=content.anchorMax=new Vector2(.5f,1);
        scroll=view.gameObject.AddComponent<ScrollRect>();
        scroll.viewport=view;
        scroll.content=content;
        scroll.horizontal=false;
        scroll.scrollSensitivity=90;
        scroll.movementType=ScrollRect.MovementType.Clamped;

        for(int i=0;i<G.Inventory.SafeBagCapacity;i++)
            safe.Add(CreateCell(loot,564,107-175*i,true));
        description=ui.Label(loot,"",0,-366,1570,66,39);
        description.name="Relic description";
        hint=ui.Label(loot,"",-422,-413,788,42,28,CryptUI.Muted);
        ui.Caption(loot,"Bag/Protected",414,-413,786,42,28,CryptUI.Gold);
    }

    Cell CreateCell(Transform parent,int x,int y,bool secured)
    {
        int width=secured ? 492 : StepX-Gap,height=secured ? 160 : StepY-Gap;
        var c=new Cell {
            normal=ui.Art.Frame(width/2,height/2,secured ? "safe" : "slot"),
            selected=ui.Art.Frame(width/2,height/2,"crimson")
        };
        var back=ui.Pic(parent,c.normal,x,y,width,height,secured ? "Secured relic" : "Relic");
        if(!secured)
            back.rectTransform.anchorMin=back.rectTransform.anchorMax=new Vector2(.5f,1);
        back.gameObject.AddComponent<CardPreview>().show=()=>{ if(c.item) Inspect(c); };
        c.button=ui.Clickable(back,()=>
        {
            if(!c.item) return;
            if(secured) G.Inventory.MoveToMain(c.item);
            else G.Inventory.TryMoveToSafe(c.item);
        });
        var row=back.transform;
        c.empty=ui.Pic(row,ui.Art.Symbol(secured ? "lock" : "empty"),0,0,58,58);
        c.empty.color=CryptArt.Tint(0xffffff,secured ? (byte)74 : (byte)95);
        int cx=secured ? -147 : 0,cy=secured ? 0 : 26;
        c.setting=ui.Pic(row,ui.Art.RelicSetting(secured),cx,cy,
            secured ? 164 : 208,secured ? 154 : 194);
        int size=secured ? 128 : 154;
        c.icon=ui.Pic(row,null,cx,cy,size,size,"Icon");
        c.icon.preserveAspect=true;
        c.title=ui.Label(row,"",secured ? 80 : 0,secured ? 22 : -82,secured ? 284 : 228,
            secured ? 80 : 54,secured ? 34 : 29,CryptUI.Ivory,secured ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter);
        c.title.lineSpacing=.9f;
        int coin=secured ? 36 : 28;
        c.coin=ui.Pic(row,ui.Art.Symbol("coin"),secured ? -43 : 66,secured ? -34 : 97,coin,coin);
        c.price=ui.Label(row,"",secured ? 39 : 99,secured ? -34 : 97,secured ? 109 : 34,36,
            secured ? 27 : 21,CryptUI.Gold,TextAnchor.MiddleLeft,true);
        return c;
    }

    void Inspect(Cell cell)
    {
        if(inspected!=null) inspected.button.image.sprite=inspected.normal;
        inspected=cell;
        if(inspected==null)
        {
            description.text=ui.Tr(G.Inventory.Items.Count+G.Inventory.SafeItems.Count==0 ? "Bag/Empty" : "Bag/Inspect");
            return;
        }
        cell.button.image.sprite=cell.selected;
        description.text=ui.Tr("Lore/"+cell.item.Data.Name);
    }

    void Fill(Cell c,CollectableItem item)
    {
        c.item=item;
        c.empty.enabled=!item;
        c.button.interactable=item;
        c.setting.enabled=c.icon.enabled=c.coin.enabled=item;
        c.title.enabled=c.price.enabled=item;
        if(!item) return;
        var data=item.Data;
        c.icon.sprite=data.Icon;
        c.title.text=ui.RelicName(data.Name);
        c.price.text=data.Price.ToString();
    }

    public void RefreshBag() => RefreshItems(null);

    void RefreshItems(ReadOnlyCollection<CollectableItem> unused)
    {
        var items=G.Inventory.Items;
        var secure=G.Inventory.SafeItems;
        int rows=Mathf.Max(Rows,(items.Count+Columns-1)/Columns);
        int count=rows*Columns;
        while(main.Count<count)
        {
            int i=main.Count;
            int x=StepX*(2*(i%Columns)+1-Columns)/2;
            main.Add(CreateCell(content,x,-(StepY-Gap)/2-StepY*(i/Columns),false));
        }
        content.sizeDelta=new Vector2(GridWidth,rows*StepY-Gap);
        content.anchoredPosition=new Vector2(0,Mathf.Clamp(content.anchoredPosition.y,0,(rows-Rows)*StepY));
        scroll.vertical=rows>Rows;
        for(int i=0;i<main.Count;i++)
        {
            main[i].button.gameObject.SetActive(i<count);
            Fill(main[i],i<items.Count ? items[i] : null);
        }
        for(int i=0;i<safe.Count;i++) Fill(safe[i],i<secure.Count ? secure[i] : null);
        // The coin total is the value of the backpack section only.
        worth.text=items.Where(item=>item).Sum(item=>item.Data.Price).ToString();
        capacity.text=secure.Count+" / "+safe.Count;
        Inspect(inspected!=null && inspected.item ? inspected : null);
        RestoreHint();
    }

    void Full()
    {
        hint.text=ui.Tr("FullBag");
        hint.color=CryptArt.Tint(0xff8891);
        warningUntil=Time.unscaledTime+2.2f;
    }

    void RestoreHint()
    {
        hint.text=ui.Tr(G.Inventory.Items.Count>Columns*Rows ? "ScrollRelics" : "MoveRelic");
        hint.color=CryptArt.Tint(CryptUI.Muted);
        warningUntil=0;
    }

    void BuildBelt()
    {
        var tools=ui.Pic(ui.Tools,ui.Art.Frame(133,33),0,-58,266,66,"Tools");
        tools.rectTransform.anchorMin=tools.rectTransform.anchorMax=new Vector2(.5f,1);
        ui.Pic(tools.transform,ui.Art.Symbol("jewel"),0,0,26,26);
        var belt=ui.Node(ui.Tools,"Quick access",0,82,358,114);
        belt.anchorMin=belt.anchorMax=new Vector2(.5f,0);
        foreach(var item in _marketList.Values)
        {
            if(item.ItemType==ItemType.Consumable)
            {
                int x=counters.Count==0 ? -62 : 62;
                var icon=ui.Pic(tools.transform,item.Icon,x-21,0,45,45);
                icon.preserveAspect=true;
                counters[item]=ui.Label(tools.transform,G.Inventory.Consumables[item].ToString(),
                    x+21,0,48,38,24,CryptUI.Ivory,TextAnchor.MiddleCenter,true);
            }
            else if(item.ItemType==ItemType.Usable)
            {
                int index=quick.Count+1;
                var slot=new Quick();
                var back=ui.Pic(belt,ui.Art.Frame(49,49),112*(index-2),0,98,98,"Quick "+index);
                slot.button=ui.Clickable(back,()=>UsableClicked(index));
                slot.icon=ui.Pic(back.transform,ui.Art.Symbol("empty"),0,3,64,64);
                slot.icon.preserveAspect=true;
                slot.amount=ui.Label(back.transform,"",27,-21,40,27,18,CryptUI.Ivory,TextAnchor.MiddleCenter,true);
                var key=ui.Pic(back.transform,ui.Art.Frame(16,14,"key"),0,-44,32,28);
                ui.Label(key.transform,index.ToString(),0,0,26,24,17,CryptUI.Gold,TextAnchor.MiddleCenter,true);
                quick.Add(slot);
                SetQuick(slot,item,G.Inventory.Consumables[item]);
            }
        }
    }

    void SetQuick(Quick slot,MarketItemData item,int amount)
    {
        // A key keeps the same meaning across purchases, depletion and reloads.
        slot.item=item;
        slot.button.interactable=amount>0;
        slot.icon.sprite=amount>0 ? item.Icon : ui.Art.Symbol("empty");
        slot.icon.color=CryptArt.Tint(0xffffff,amount>0 ? (byte)255 : (byte)145);
        slot.amount.text=amount>0 ? amount.ToString() : "";
    }

    public void UpdateConsumables(MarketItemData item,int amount)
    {
        stock.SetAmount(item,amount);
        if(counters.TryGetValue(item,out var counter))
        {
            counter.text=amount.ToString();
            return;
        }
        var slot=quick.Find(s=>s.item==item);
        if(slot!=null) SetQuick(slot,item,amount);
    }

    void Missing(MarketItemData item)
    {
        if(counters.TryGetValue(item,out var number))
        {
            number.CrossFadeColor(CryptArt.Tint(0xff3540),0,true,false);
            number.CrossFadeColor(Color.white,.8f,true,false);
        }
    }

    public void UsableClicked(int index)
    {
        if(index<1 || index>quick.Count || !G.CanPlay) return;
        var item=quick[index-1].item;
        if(item) G.Inventory.TryUse(item);
    }

    public void _ToggleOpen() => ui.ToggleBag();

    protected override void PausableUpdate()
    {
        if(warningUntil>0 && Time.unscaledTime>=warningUntil) RestoreHint();
        if(_inventoryAction.triggered) _ToggleOpen();
        if(_usable1.triggered) UsableClicked(1);
        if(_usable2.triggered) UsableClicked(2);
        if(_usable3.triggered) UsableClicked(3);
    }
}
