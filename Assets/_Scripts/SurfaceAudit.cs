#if LD58_GAME_AUDIT && !UNITY_EDITOR
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

public sealed partial class LD58GameAudit
{
    Vector3? lookAt;

    IEnumerator SurfaceAudit()
    {
        IEnumerator Capture(string name)
        {
            yield return new WaitForSecondsRealtime(.32f);
            yield return Shot(name, "Surface");
        }
        void Stand(Vector3 position, Vector3 facing)
        {
            Move(position);
            player.transform.rotation = Quaternion.LookRotation(facing);
        }
        bool Hint(string key) => ui.Tools.GetComponentsInChildren<Text>().Any(t=>t.text==ui.Tr(key));
        IEnumerator WalkToCave()
        {
            InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.W));
            float timeout=Time.time+6;
            while (G.Game.IsSurface && Time.time<timeout) yield return null;
            InputSystem.QueueStateEvent(testKeyboard,new KeyboardState());
            yield return new WaitForSecondsRealtime(.4f);
        }

        Check(G.CanPlay && stats.Fear==0 && !FindFirstObjectByType<EnemyAuraTrap>(), "safe surface");
        var arrival=player.transform.position;
        Check(FindObjectsByType<SurfacePeople>(FindObjectsSortMode.None).Length==3,"merchant and two explorers");
        yield return Capture("01-courtyard");
        yield return Keypress(Key.E);
        Check(!G.IsPaused,"no remote trading");
        var camp=new Vector3(-3.24f,0,2.86f);
        Stand(camp,SurfaceYard.Ranger-camp);
        yield return null;
        yield return Keypress(Key.E);
        Check(Hint("Surface/Maps"),"Ash talks about different maps");
        lookAt = new Vector3(-3.24f, 1.03f, 5.52f);
        player.transform.rotation=Quaternion.identity;
        yield return Capture("02-camp");
        lookAt = null;
        player.transform.rotation=Quaternion.LookRotation(SurfaceYard.Surveyor-camp);
        yield return Keypress(Key.E);
        Check(Hint("Surface/Scales"),"Rowan's clue");
        Check(stats.HP==100 && stats.Fear==0,"no ambient fear in the courtyard");
        Stand(new Vector3(-1.2f,0,-1.7f),SurfaceYard.Front-new Vector3(-1.2f,0,-1.7f));
        lookAt = SurfaceYard.Front + Vector3.up * 2.35f;
        yield return Capture("03-house");
        lookAt = null;
        Stand(SurfaceYard.Front-SurfaceYard.Inward*1.75f,SurfaceYard.Inward);
        lookAt = SurfaceYard.Front + Vector3.up * 1.23f;
        yield return Capture("04-counter");
        lookAt = null;
        Check(Hint("Surface/Trade"),"counter trade hint");
        var pick=Good(ConsumableType.Picklock);
        G.Currency.AddCurrency(pick.Price+19);
        int stock=bag.Consumables[pick], coins=G.Currency.Coins;
        yield return Keypress(Key.E);
        var market=lobby.GetComponent<MarketUI>().Panel;
        Check(G.IsPaused && G.Control.CursorActive && market && market.gameObject.activeInHierarchy,"open shop with E");
        if(!market || !market.gameObject.activeInHierarchy) yield break;
        yield return MouseClick(market.GetComponentsInChildren<Button>().Single(b=>b.name==pick.Name).transform);
        Check(G.Currency.Coins==coins-pick.Price && bag.Consumables[pick]==stock+1,"buy one lockpick");
        yield return Capture("05-market");
        yield return Keypress(Key.Escape);
        Check(G.Game.IsSurface && G.CanPlay && !ui.InMenu && !market.gameObject.activeInHierarchy,"Escape leaves shop");
        var portal=Good(ConsumableType.Teleport);
        bag.AddConsumable(portal);
        int count=bag.Consumables[portal];
        yield return Keypress(Key.Digit3);
        Check(bag.Consumables[portal]==count && G.Game.IsSurface,"cannot spend a portal on the surface");
        Stand(new Vector3(0,0,1.95f),Vector3.forward);
        yield return Capture("06-cave");
        Stand(new Vector3(0,0,7.38f),Vector3.forward);
        lookAt = new Vector3(0,1,11);
        yield return Capture("07-threshold");
        lookAt = null;
        Check(Hint("Surface/First"),"cave hint");
        Stand(arrival,Vector3.forward);
        yield return WalkToCave();
        Check(G.CanPlay && dungeon.Plan?.Floor==1 && stats.Refuge && !dungeon.Yard.gameObject.activeInHierarchy,
            "walk from spawn into cave to first floor");
        if (G.Game.IsSurface) yield break;
        int seed=dungeon.Seed;
        yield return Capture("08-first-floor");
        foreach (var find in FindObjectsByType<CollectableItem>(FindObjectsSortMode.None).Take(3)) find._Collect();
        G.Game.OnGameEnd(true);
        yield return Capture("09-descent");
        Click(lobby,"Surface/Descend");
        yield return new WaitForSecondsRealtime(.35f);
        Check(dungeon.Plan?.Floor==2 && G.CanPlay,"descend to floor II");
        var loot=FindObjectsByType<CollectableItem>(FindObjectsSortMode.None).Take(2).ToArray();
        loot[0]._Collect();
        bag.Add(loot[1],false);
        Check(bag.Items.Count==1 && bag.SafeItems.Count==1,"one secured and one unprotected item");
        int balance=G.Currency.Coins+bag.SafeItems.Single().Data.Price;
        stats.Damage(100);
        yield return Capture("10-return");
        Check(!FindFirstObjectByType<ItemNotification>(),"no old pickup notification at the counter");
        Check(G.Game.IsSurface && G.CanPlay && dungeon.Plan==null && stats.HP==100 && stats.Fear==0,
            "floor II death returns alive to surface without a modal");
        Check(Vector3.Distance(player.transform.position,SurfaceYard.Front)<2.7f &&
            !FindFirstObjectByType<GameEndArea>(),"respawn at counter with crypt removed");
        Check(bag.Consumables[pick]==stock+1 && bag.AllItems.Count==0 && G.Currency.Coins==balance,
            "secured loot paid, purchases retained, ordinary loot lost");
        yield return Keypress(Key.E);
        Check(market.gameObject.activeInHierarchy,"merchant accessible immediately after death");
        yield return Keypress(Key.Escape);
        yield return WalkTo(new Vector3(0,0,4.2f));
        Check(!stalled && Mathf.Abs(player.transform.position.x)<.12f,"walk from counter to central path");
        player.transform.rotation=Quaternion.identity;
        yield return WalkToCave();
        Check(G.CanPlay && dungeon.Plan?.Floor==1 && dungeon.Seed!=seed && stats.Refuge,
            "second cave crossing generates a fresh floor I");
        Check(bag.Consumables[pick]==stock+1 && G.Currency.Coins==balance,"no second payout on reentry");
    }
}
#endif
