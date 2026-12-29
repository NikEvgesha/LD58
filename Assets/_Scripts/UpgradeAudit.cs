#if LD58_GAME_AUDIT && !UNITY_EDITOR
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed partial class LD58GameAudit
{
    IEnumerator UpgradeAudit()
    {
        var upgrades=G.SaveManager.Upgrades;
        var market=lobby.GetComponent<MarketUI>();
        const UpgradeTrack lamp=UpgradeTrack.Lantern, health=UpgradeTrack.Health, courage=UpgradeTrack.Resolve;
        bool Ranks(int a,int b,int c) => upgrades.Rank(lamp)==a && upgrades.Rank(health)==b && upgrades.Rank(courage)==c;
        int Inlays() => Camera.main.GetComponentsInChildren<MeshRenderer>().Count(m=>m.name.StartsWith("Lantern inlay "));
        Button ShopButton(string name) => market.Panel.GetComponentsInChildren<Button>().Single(b=>b.name==name);
        Button Buy(UpgradeTrack track) => ShopButton("Upgrade/"+track+" purchase");
        IEnumerator Trade()
        {
            Move(SurfaceYard.Front-SurfaceYard.Inward*2.22f);
            player.transform.rotation=Quaternion.LookRotation(SurfaceYard.Inward);
            yield return null;
            yield return Keypress(Key.E);
            Check(market.Panel && market.Panel.gameObject.activeInHierarchy && G.IsPaused,"E opens shop");
        }
        IEnumerator Capture(string name)
        {
            yield return new WaitForSecondsRealtime(.2f);
            yield return Shot(name,"Upgrades");
        }
        bool Gauges(int hp,int limit)
        {
            var bars=player.GetComponentsInChildren<ValueBar>();
            var hpBar=bars.Single(b=>!b.HighIsDanger);
            var fearBar=bars.Single(b=>b.HighIsDanger);
            var labels=ui.Hud.GetComponentsInChildren<Text>(true);
            return stats.HP==hp && stats.MaxHP==hp && stats.Fear==0 && stats.FearLimit==limit &&
                hpBar.Max==hp && hpBar.Value==hp && fearBar.Max==limit && fearBar.Value==0 &&
                labels.Any(t=>t.text==hp+" / "+hp) && labels.Any(t=>t.text=="0 / "+limit);
        }
        IEnumerator Purchase(UpgradeTrack track,int expected)
        {
            int wallet=G.Currency.Coins, old=upgrades.Rank(track);
            Check(upgrades.Price(track)==expected && Buy(track).interactable,track+" available for "+expected);
            yield return MouseClick(Buy(track).transform);
            Check(upgrades.Rank(track)==old+1 && G.Currency.Coins==wallet-expected,
                track+" rank "+(old+1)+" charged exactly once");
        }
        if(reload)
        {
            Check(G.Currency.Coins==130 && Ranks(3,2,2),"wallet and distinct levels restored on relaunch");
            Check(Inlays()==3,"lantern trim matches restored rank");
            Check(Gauges(120,240) && Mathf.Approximately(stats.RepelSeconds,.9f),"actual bonuses restored on relaunch");
            yield return Trade();
            yield return MouseClick(ShopButton("Upgrade/Tabs").transform);
            Check(!Buy(lamp).interactable && !Buy(health).interactable,"max and unaffordable upgrades disabled after relaunch");
            G.LocalizationManager.ChangeLanguage("En");
            yield return null;
            Check(market.Panel.GetComponentsInChildren<Text>().Any(t=>t.text=="Max level") &&
                  market.Panel.GetComponentsInChildren<Text>().Any(t=>t.text=="0.9 s"),"English values and max status");
            yield return Capture("07-reload-en");
            G.LocalizationManager.ChangeLanguage("Ru");
            G.Currency.AddCurrency(270);
            market.Refresh();
            yield return Purchase(health,200);
            yield return Purchase(courage,200);
            Check(Ranks(3,3,3) && G.Currency.Coins==0 && Gauges(130,260),"exact last coin for final upgrades");
            yield return Capture("08-max");
            yield return Keypress(Key.Escape);
            G.Game.EnterCave();
            yield return new WaitForSeconds(.35f);
            Check(Gauges(130,260),"max health and resolve after entering a new expedition");
            Move(new Vector3(0,0,-8));
            float leftFire=Time.time;
            while (stats.HP==130 && Time.time-leftFire<42) yield return null;
            float seconds=Time.time-leftFire;
            Check(stats.Fear==260 && Mathf.Abs(seconds-39)<.35f,$"max resolve lasts {seconds:F2}s away from fire");
            stats.Damage(130);
            yield return new WaitForSeconds(.42f);
            Check(G.Game.IsSurface && Gauges(130,260) && Ranks(3,3,3),"all maxed upgrades survive lethal damage");
            yield return Capture("09-return-max");
            yield return ThirdFloorExposure(130,260,29.9f,44.74f);
            yield break;
        }

        Check(Ranks(0,0,0) && Gauges(100,200) && Mathf.Approximately(stats.RepelSeconds,1.2f),
            "no rank keys gives original gameplay");
        G.Game.EnterCave();
        yield return new WaitForSeconds(.4f);
        Check(Inlays()==0,"original lamp has no purchased stones");
        yield return TimeRepel(1.2f,false);
        stats.Damage(100);
        yield return new WaitForSeconds(.3f);
        Check(G.Game.IsSurface && G.CanPlay && G.Currency.Coins==0,"back at merchant before first purchase");
        yield return ThirdFloorExposure(100,200,23f,34.385f);
        G.Currency.AddCurrency(810);
        yield return Trade();
        yield return Capture("01-supplies");
        yield return MouseClick(ShopButton("Upgrade/Tabs").transform);
        yield return Capture("02-before");
        Check(Buy(lamp).interactable && Buy(health).interactable && Buy(courage).interactable,
            "three starting offers");
        yield return Purchase(lamp,50);
        yield return Purchase(health,50);
        yield return Purchase(courage,50);
        yield return Purchase(lamp,110);
        Check(G.Currency.Coins==550 && Ranks(2,1,1) && Gauges(110,220) && Inlays()==2,"three independent ranks and HUD refresh");
        yield return Capture("03-improved");
        yield return Purchase(lamp,200);
        Check(!Buy(lamp).interactable && !upgrades.TryBuy(lamp) && G.Currency.Coins==350,
            "no fourth lantern rank even with coins");
        yield return Purchase(health,110);
        yield return Purchase(courage,110);
        Check(!Buy(health).interactable && !upgrades.TryBuy(health) && G.Currency.Coins==130,
            "unaffordable level rejected without a charge");
        yield return Capture("04-limits");
        yield return MouseClick(ShopButton("Bag/Supplies").transform);
        Check(!market.Panel.GetComponentsInChildren<Button>().Any(b=>b.name=="Upgrade/Health purchase"),
            "supplies and upgrades switch independently");
        yield return Keypress(Key.Escape);
        Check(G.CanPlay && !upgrades.TryBuy(courage) && G.Currency.Coins==130,"no out-of-shop purchase");
        G.Game.EnterCave();
        yield return new WaitForSeconds(.38f);
        Check(Ranks(3,2,2) && Gauges(120,240),"upgrades active on floor I");
        var heal=Good(ConsumableType.HealPotion);
        var brave=Good(ConsumableType.FearPotion);
        bag.AddConsumable(heal);
        bag.AddConsumable(brave);
        yield return Keypress(Key.Digit1);
        Check(stats.Refuge && stats.Fear==0 && bag.Consumables[brave]==1,"keep courage potion at zero fear by spawn fire");
        yield return Keypress(Key.Digit2);
        Check(stats.HP==120 && bag.Consumables[heal]==1,"keep healing potion at full upgraded health");
        yield return TimeRepel(.9f,true);
        stats.Damage(47);
        Check(stats.HP==73,"damage uses upgraded HP");
        yield return Keypress(Key.Digit2);
        Check(stats.HP==120 && bag.Consumables[heal]==0,"healing potion restores upgraded maximum");
        Move(new Vector3(0,0,-8));
        yield return new WaitForSeconds(.32f);
        float began=Time.time, before=stats.Fear;
        yield return new WaitForSeconds(3);
        float gain=stats.Fear-before;
        Check(!stats.Refuge && Mathf.Abs(gain-(Time.time-began)*200/30)<=1,"higher threshold keeps old ambient rate, delta "+gain);
        stats.Fear=199;
        stats.Damage(25,PlayerStats.Fear);
        Check(stats.HP==120 && stats.Fear==224,"cross old fear cap without losing HP");
        yield return Keypress(Key.Digit1);
        Check(stats.Fear<10 && bag.Consumables[brave]==0,"courage potion clears fear above original limit");
        stats.Fear=239;
        stats.Damage(1,PlayerStats.Fear);
        Check(stats.HP==119,"new fear cap causes damage");
        stats.Damage(119);
        yield return new WaitForSeconds(.4f);
        Check(G.Game.IsSurface && G.CanPlay && Gauges(120,240) && Ranks(3,2,2) && G.Currency.Coins==130,
            "upgrades and wallet survive death");
        yield return Capture("06-return");
        yield return Keypress(Key.E);
        yield return MouseClick(ShopButton("Upgrade/Tabs").transform);
        Check(G.Currency.Coins==130 && !Buy(lamp).interactable && !Buy(health).interactable,"returning to shop does not rebuy");
        yield return Keypress(Key.Escape);
        G.Game.EnterCave();
        yield return new WaitForSeconds(.36f);
        Check(G.Game.Floor==1 && Gauges(120,240) && Ranks(3,2,2),"no stacking on repeated entry");
        G.Game.OnGameEnd(true);
        Click(lobby,"Surface/Descend");
        yield return new WaitForSeconds(.42f);
        Check(G.Game.Floor==2 && Gauges(120,240),"upgrades on next floor");
        stats.Damage(120);
        yield return new WaitForSeconds(.35f);
        Check(G.Game.IsSurface && Gauges(120,240) && Ranks(3,2,2),"floor II death keeps permanent upgrades");
    }

    // Isolate passive fear from route choice, spirits, traps and potions.
    IEnumerator ThirdFloorExposure(int hp, int limit, float firstDamage, float lethal)
    {
        G.Game.EnterCave();
        for (int i=1; i<3; i++)
        {
            yield return new WaitForSeconds(.3f);
            G.Game.OnGameEnd(true);
            Click(lobby,"Surface/Descend");
        }
        yield return new WaitForSeconds(.4f);
        Check(G.Game.Floor==3 && stats.HP==hp && stats.Fear==0 && stats.FearLimit==limit,
            $"floor III starts at {hp} HP and {limit} fear limit");
        Move(new Vector3(0,0,-8));
        float began=Time.time;
        while (stats.HP==hp && Time.time-began<firstDamage+2) yield return null;
        float elapsed=Time.time-began;
        Check(stats.Fear==limit && Mathf.Abs(elapsed-firstDamage)<.35f,
            $"floor III first damage at {elapsed:F2}s with {limit} fear limit");
        while (!G.Game.IsSurface && Time.time-began<lethal+2) yield return null;
        elapsed=Time.time-began;
        Check(G.Game.IsSurface && Mathf.Abs(elapsed-lethal)<.35f,
            $"floor III lethal exposure at {elapsed:F2}s with {hp} HP");
    }

    IEnumerator TimeRepel(float target,bool capture)
    {
        var hall=HallOfScales.Active;
        var knight=hall.Knight;
        Move(hall.Entrance+new Vector3(-.45f,0,.45f));
        player.transform.rotation=Quaternion.identity;
        aim=knight.GetComponent<BoxCollider>();
        yield return new WaitForSeconds(.37f);
        // Lit is stamped in LanternFocus.LateUpdate and only valid for this frame.
        yield return new WaitForEndOfFrame();
        Check(knight.Lit && !knight.Stunned && !knight.Retreating,"knight visible before timing");
        float elapsed=0;
        bool saved=false;
        float deadline=Time.time+3;
        Focus(true);
        while (Time.time<deadline && !knight.Retreating && !knight.Stunned)
        {
            yield return new WaitForEndOfFrame();
            if (LanternFocus.Held) elapsed+=Time.deltaTime;
            if (!saved && knight.FocusProgress>.52f)
            {
                saved=true;
                yield return Shot(capture ? "05-lantern" : "00-unmodified","Upgrades");
                elapsed+=Time.deltaTime;
            }
        }
        Focus(false);
        Check(knight.Retreating && Mathf.Abs(elapsed-target)<.09f,$"repelled in {elapsed:F3}s (target {target:F1})");
        aim=null;
        yield return new WaitForSeconds(.1f);
    }
}
#endif
