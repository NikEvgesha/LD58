using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

// Same wallet as the supplies. Each card shows the actual values used in play.
internal sealed class UpgradeShelf
{
    sealed class Card
    {
        public UpgradeTrack track;
        public Text level, current, next, price, action;
        public Image arrow, cost, pips;
        public Button buy;
        public GameObject purchase, complete;
    }

    readonly CryptUI ui;
    readonly Card[] cards;

    public UpgradeShelf(CryptUI ui, Transform parent, Action refresh)
    {
        this.ui = ui;
        var tracks = (UpgradeTrack[])Enum.GetValues(typeof(UpgradeTrack));
        cards = new Card[tracks.Length];
        foreach (var track in tracks)
        {
            int index = (int)track;
            var card = cards[index] = new Card { track = track };
            string key = "Upgrade/" + track;
            Transform root = ui.Pic(parent, ui.Art.UpgradeCard(index), (index - 1)*532, 6,
                504, 502, key + " card").transform;
            ui.Pic(root, ui.Art.UpgradeEmblem(index), 0, 143, 184, 184, "Emblem");
            card.level = ui.Label(root, "", 164, 198, 132, 42, 27, CryptUI.Gold);
            ui.Caption(root, key, 0, 31, 442, 61, 46);
            ui.Caption(root, key + "/Stat", 0, -19, 446, 44, 30, CryptUI.Muted);

            card.current = ui.Label(root, "", -86, -68, 130, 56, 39);
            card.arrow = ui.Pic(root, ui.Art.UpgradeArrow(), 0, -68, 52, 30);
            card.next = ui.Label(root, "", 86, -68, 130, 56, 39, 0x81f4d1);
            card.pips = ui.Pic(root, null, 0, -116, 308, 38, "Rank");

            card.cost = ui.Pic(root, null, 0, -181, 398, 80, key + " purchase");
            card.buy = ui.Clickable(card.cost, () =>
            {
                if (card.buy.isActiveAndEnabled && card.buy.interactable && G.SaveManager.Upgrades.TryBuy(track))
                    refresh();
            });
            card.purchase = ui.Stretch(card.cost.transform, "Offer").gameObject;
            card.action = ui.Label(card.purchase.transform, "", -61, 1, 238, 52, 34);
            ui.Pic(card.purchase.transform, ui.Art.Symbol("coin"), 82, 0, 38, 38);
            card.price = ui.Label(card.purchase.transform, "", 139, 1, 72, 52, 32,
                CryptUI.Gold, TextAnchor.MiddleCenter, true);
            card.complete = ui.Caption(card.cost.transform, "Upgrade/Full", 0, 0, 350, 52, 35, CryptUI.Gold).gameObject;
        }
        ui.Caption(parent, "Upgrade/Keep", 0, -287, 1500, 64, 36, CryptUI.Gold);
    }

    string Stat(UpgradeTrack track, int rank)
    {
        var stats = G.PlayerStatManager;
        if (track == UpgradeTrack.Health) return (stats.BaseHP + PermanentUpgrades.HealthBonus(rank)).ToString("0");
        if (track == UpgradeTrack.Resolve) return (stats.BaseFearLimit + PermanentUpgrades.ResolveBonus(rank)).ToString("0");
        var culture = G.LocalizationManager.CurrentLanguage == "Ru" ? CultureInfo.GetCultureInfo("ru-RU") : CultureInfo.InvariantCulture;
        return string.Format(ui.Tr("Upgrade/Seconds"), PermanentUpgrades.FocusSeconds(rank).ToString("0.0", culture));
    }

    public void Refresh(int coins)
    {
        var upgrades = G.SaveManager.Upgrades;
        foreach (var card in cards)
        {
            int rank = upgrades.Rank(card.track);
            int price = upgrades.Price(card.track);
            bool full = rank == PermanentUpgrades.MaxRank;
            bool enough = coins >= price;
            card.level.text = string.Format(ui.Tr("Upgrade/Rank"), rank, PermanentUpgrades.MaxRank);
            card.current.text = Stat(card.track, rank);
            card.current.rectTransform.anchoredPosition = new Vector2(full ? 0 : -86, -68);
            card.current.color = CryptArt.Tint(full ? 0x81f4d1 : CryptUI.Ivory);
            card.arrow.gameObject.SetActive(!full);
            card.next.gameObject.SetActive(!full);
            if (!full) card.next.text = Stat(card.track, rank + 1);
            card.pips.sprite = ui.Art.UpgradeRank(rank);
            card.cost.sprite = ui.Art.Frame(199,40,full ? "safe" : enough ? "crimson" : "slate");
            card.buy.interactable = !full && enough;
            card.purchase.SetActive(!full);
            card.complete.SetActive(full);
            card.price.text = price.ToString();
            card.price.color = CryptArt.Tint(enough ? CryptUI.Gold : 0xff8797);
            card.action.text = ui.Tr(enough ? "Upgrade/Buy" : "Upgrade/Lack");
            card.action.color = CryptArt.Tint(enough ? CryptUI.Ivory : CryptUI.Muted);
        }
    }
}

internal sealed partial class CryptArt
{
    public Sprite UpgradeCard(int kind) => Get("Reliquary " + kind, 252, 251, () =>
    {
        Plate(14, 0x2e273e, 0x131221);
        int hue = kind == 0 ? 0xd8752d : kind == 1 ? 0xc82753 : 0x8453c5;
        for (int y = 8; y <= 106; y++)
        for (int x = 12; x < w-12; x++)
        {
            float r = Mathf.Sqrt((x-126)*(x-126) + (y-52)*(y-52)*2.6f);
            float light = .32f * Mathf.Pow(Mathf.Clamp01(1-r/105f),2);
            int pixel = (h-1-y)*w+x;
            pixels[pixel] = Color32.Lerp(pixels[pixel], Tint(hue), light);
        }
        Bevel(1,14,Gold,Dark);
        Bevel(2,14,Bronze,Iron);
        Bevel(5,12,Steel,Iron);
        for (int s = -1; s <= 1; s += 2)
        {
            int a = 126+s*103, b = 126+s*53;
            Line(a,54,b,54,Bronze);
            Line(a,55,b,55,Ink);
            Gem(a,54,3,hue);
            Diamond(b,54,2,Light);
            for (int t = 0; t < 3; t++) Diamond(a-s*(10+t*6),54,1,Gold);
            for (int j = 0; j < 2; j++)
            {
                int y = j == 0 ? 16 : h-17;
                Gem(126+s*110,y,3,hue);
                Line(126+s*102,y,126+s*89,y,Dark);
            }
        }
    });

    public Sprite UpgradeArrow() => Get("Upgrade arrow",26,15,() =>
    {
        Box(2,6,20,3,Gold);
        for (int j = -6; j <= 6; j++)
            Box(20-Math.Abs(j),7+j,4,1,Light);
    });

    public Sprite UpgradeRank(int rank) => Get("Upgrade rank " + rank,154,19,() =>
    {
        Line(4,9,149,9,Bronze);
        Diamond(4,9,2,Gold);
        Diamond(149,9,2,Gold);
        for (int i = 0; i < PermanentUpgrades.MaxRank; i++)
        {
            int x = w/2+(i-1)*31;
            if (i < rank) Gem(x,9,7,0x26e7ce);
            else
            {
                Diamond(x,9,9,Ink);
                Diamond(x,9,8,Bronze);
                Diamond(x,9,6,Iron);
                Diamond(x,9,5,0x141327);
            }
        }
    });
}
