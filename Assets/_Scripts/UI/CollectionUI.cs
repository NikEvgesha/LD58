using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CollectionUI : MonoBehaviour
{
    [SerializeField] List<CollectionCategoryData> _categories;
    readonly List<(CollectableItem item, Image icon, Image lockIcon)> slots=new();
    public RectTransform Panel { get; private set; }
    Text counter;

    void Start()
    {
        var saved=G.SaveManager.LoadCollection();
        G.Inventory.SetCollected(_categories.SelectMany(c=>c.Items)
            .Select(item=>item.Data).Where(data=>saved.Contains(data.Name)).ToList());
    }

    public void Build(CryptUI ui,Transform parent,UnityAction back,UnityAction shop)
    {
        Panel=ui.Panel(parent,"Crypt/Collection",1350,854,back);
        Panel.gameObject.SetActive(false);
        for(int i=0;i<_categories.Count;i++)
        {
            var category=_categories[i];
            int x=(i%3-1)*394, y=173-i/3*195;
            ui.Caption(Panel,"Crypt/"+category.Name,x,y,362,50,31,CryptUI.Gold);
            for(int j=0;j<category.Items.Count;j++)
            {
                int offset=(j*2-category.Items.Count+1)*46;
                var item=category.Items[j];
                var tile=ui.Pic(Panel,ui.Art.Frame(43,53),x+offset,y-90,86,106);
                var icon=ui.Pic(tile.transform,item.Data.Icon,0,0,67,78);
                icon.preserveAspect=true;
                var locked=ui.Pic(tile.transform,ui.Art.Symbol("lock"),0,-19,31,31);
                slots.Add((item,icon,locked));
            }
        }
        counter=ui.Label(Panel,"",0,-228,240,55,29,CryptUI.Gold,TextAnchor.MiddleCenter,true);
        ui.Command(Panel,"Crypt/Result",-268,-312,510,false,back);
        ui.Command(Panel,"Crypt/Shop",268,-312,510,true,shop);
    }

    public void Refresh()
    {
        int owned=0;
        foreach(var slot in slots)
        {
            bool collected=G.Inventory.Collected.Contains(slot.item.Data);
            slot.icon.color=collected ? Color.white : CryptArt.Tint(0x282537);
            slot.lockIcon.enabled=!collected;
            if(collected) owned++;
        }
        counter.text=owned+" / "+slots.Count;
    }
}
