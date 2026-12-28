#if LD58_GAME_AUDIT && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

[DefaultExecutionOrder(30000)]
public sealed class LD58GameAudit : MonoBehaviour
{
    static bool reload;
    static int runtimeErrors;
    static Keyboard testKeyboard;
    int failures, checks;
    float start;
    CharacterController player;
    PlayerStatManager stats;
    Inventory bag;
    CryptUI ui;
    ProceduralGeneration dungeon;
    Transform lobby;
    Collider aim;

    void LateUpdate()
    {
        if (aim) Camera.main.transform.LookAt(aim.bounds.center);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        var args = Environment.GetCommandLineArgs();
        if (!args.Contains("-ld58audit") || Application.productName != "LD58-GameAudit") return;
        reload = args.Contains("-resume-audit");
        if (!reload) PlayerPrefs.DeleteAll(); // Dedicated throwaway test product only.
        UnityEngine.Random.InitState(5837);
        Application.runInBackground = true;
        // The dedicated audit player may lose focus while it is sending key events.
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        foreach (var device in InputSystem.devices.ToArray())
            if (device is Keyboard || device is Mouse) InputSystem.DisableDevice(device);
        testKeyboard = InputSystem.AddDevice<Keyboard>();
        InputSystem.AddDevice<Mouse>();
        AudioListener.volume = 0;
        var go = new GameObject("Game audit");
        DontDestroyOnLoad(go);
        go.AddComponent<LD58GameAudit>();
        Application.logMessageReceived += (message, trace, type) =>
        {
            if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
                runtimeErrors++;
        };
    }

    void Check(bool ok, string name)
    {
        checks++;
        if (!ok) failures++;
        Debug.Log("[AUDIT] " + (ok ? "PASS " : "FAIL ") + name);
    }

    void Update()
    {
        if (Time.realtimeSinceStartup - start <= 160) return;
        Debug.LogError("[AUDIT] Timeout");
        Application.Quit(3);
    }

    void Move(Vector3 point)
    {
        player.enabled = false;
        point.y = .035f;
        player.transform.position = point;
        player.enabled = true;
        Physics.SyncTransforms();
    }

    static IEnumerator Keypress(Key key, float seconds = .06f)
    {
        InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(key));
        yield return new WaitForSecondsRealtime(seconds);
        InputSystem.QueueStateEvent(testKeyboard, new KeyboardState());
        yield return null;
        yield return null;
    }

    void Click(Transform root, string name)
    {
        var button = root.GetComponentsInChildren<Button>().First(b => b.name == name && b.interactable);
        button.onClick.Invoke();
    }

    void Resume()
    {
        Click(lobby, "Crypt/Shop");
        Click(lobby, "Crypt/Enter");
    }

    MarketItemData Good(ConsumableType kind) => bag.Consumables.Keys.Single(o => o.ConsumableType == kind);

    IEnumerator Start()
    {
        start = Time.realtimeSinceStartup;
        while (!G.PlayerStatManager || !Camera.main || !G.Inventory) yield return null;
        yield return new WaitForSecondsRealtime(.6f);
        stats = G.PlayerStatManager;
        bag = G.Inventory;
        player = stats.GetComponent<CharacterController>();
        dungeon = FindFirstObjectByType<ProceduralGeneration>();
        ui = FindFirstObjectByType<CryptUI>();
        lobby = FindFirstObjectByType<ResultUI>().transform;
        Check(player && ui && lobby && dungeon && bag.IsReady, "gameplay initialized");
        if (reload)
        {
            Check(Math.Abs(G.SoundManager.SoundVolume - .29f)<.001f && Math.Abs(G.SoundManager.MusicVolume - .74f)<.001f, "mixer after relaunch");
            Check(G.Currency.Coins == PlayerPrefs.GetInt("auditGold",-1), "coins after relaunch");
            Check(bag.Collected.Count == PlayerPrefs.GetInt("auditCollection",-1), "collection after relaunch");
            Check(bag.Consumables.All(p => p.Value == PlayerPrefs.GetInt("audit" + p.Key.name,-1)), "stock after relaunch");
            yield return Keypress(Key.Escape);
            var settings=ui.Menu.GetComponentsInChildren<Slider>();
            Check(settings.Length==2 && Mathf.Approximately(settings[0].value,.74f) &&
                Mathf.Approximately(settings[1].value,.29f),"menu shows saved volumes");
            Click(ui.Menu,"Resume");
            Check(G.CanPlay && Time.timeScale==1,"resume button");
            yield return Keypress(Key.Escape);
            bool requested=false;
            bool InterceptQuit() { requested=true; return false; }
            Application.wantsToQuit+=InterceptQuit;
            Click(ui.Menu,"QuitGame");
            yield return new WaitForSecondsRealtime(.2f);
            Application.wantsToQuit-=InterceptQuit;
            Check(requested,"quit button requests application exit");
            Finish();
            yield break;
        }
        Check(stats.Refuge && stats.Fear == 0 && stats.HP == 100, "spawn fire");
        Vector3 spawn = player.transform.position;
        yield return Keypress(Key.W,.27f);
        Check((player.transform.position-spawn).magnitude > .25f, "keyboard movement");
        float ground=player.transform.position.y;
        yield return Keypress(Key.Space,.16f);
        Check(player.transform.position.y>ground+.15f,"jump");
        yield return new WaitForSeconds(1.24f);
        Check(player.isGrounded,"land on cathedral floor");
        Move(new Vector3(0,0,-8));
        yield return new WaitForSecondsRealtime(.36f);
        Check(!stats.Refuge && stats.Fear > 0, "fear away from fire");
        yield return Keypress(Key.Escape);
        var sliders=ui.Menu.GetComponentsInChildren<Slider>();
        sliders[0].value=.74f;
        sliders[1].value=.29f;
        yield return Window();
        yield return Keypress(Key.Escape);
        yield return Keypress(Key.B);
        yield return Window();
        yield return Keypress(Key.Escape);
        Check(!G.Control.CursorActive && !G.IsPaused, "resume");
        var statAudio=stats.GetComponent<PlayerStatAudio>();
        var heart=Field<AudioSource>(statAudio,"_heartbeatSource");
        var breath=Field<AudioSource>(statAudio,"_breathingSource");
        bool pulse=false, breathing=false;
        stats.Fear=150;
        float until=Time.time+2.3f;
        while (Time.time<until)
        {
            pulse |= heart.isPlaying;
            breathing |= breath.isPlaying;
            yield return null;
        }
        Check(pulse && breathing,"heartbeat and breathing clips playing "+pulse+"/"+breathing);
        stats.Fear=0;
        var cemetery=dungeon.Plan.Wings.Single(w=>w.Room==CryptRoom.Cemetery);
        Vector3 inward=CryptArchitecture.Axes[cemetery.Side];
        var perch=CryptArchitecture.WingOrigin(dungeon.Plan,cemetery)+inward*5.1f;
        var ghost=FindObjectsByType<EnemyAuraTrap>(FindObjectsSortMode.None)
            .OrderBy(g=>(g.transform.position-perch).sqrMagnitude).First();
        var vault=CryptArchitecture.WingOrigin(dungeon.Plan, dungeon.Plan.Wings.Single(w=>w.Room==CryptRoom.Treasury));
        var chest=FindObjectsByType<Chest>(FindObjectsSortMode.None).OrderBy(c=>(c.transform.position-vault).sqrMagnitude).First();
        int n=bag.Consumables.Values.Sum();
        chest.Open();
        Check(!chest.GetComponentInChildren<CollectableItem>() && n==bag.Consumables.Values.Sum(), "no key no loot");
        var pick=Good(ConsumableType.Picklock);
        var trap=Good(ConsumableType.GhostTrap);
        var brave=Good(ConsumableType.FearPotion);
        var heal=Good(ConsumableType.HealPotion);
        var portal=Good(ConsumableType.Teleport);
        Check(Field<GameObject[]>(dungeon, "_treasures").All(t=>t.GetComponent<CollectableItem>().Data.Price>=pick.Price),
            "one loose find funds a picklock");
        var drops=Field<List<Reward>>(chest, "_rewards");
        Check(drops.Count>0 && drops.All(r=>r.item && r.item.Data.Price>pick.Price),
            "all chest rewards beat the picklock price");
        foreach(var good in bag.Consumables.Keys.ToArray())
        {
            bag.AddConsumable(good);
            bag.AddConsumable(good);
        }
        yield return Keypress(Key.B);
        yield return Keypress(Key.Digit3);
        Check(!G.IsPaused && bag.Consumables[portal]==2,"inventory blocks quick use");
        yield return Keypress(Key.B);
        Move(chest.transform.position+chest.transform.forward*1.45f);
        aim=chest.GetComponent<BoxCollider>();
        yield return new WaitForSeconds(.24f);
        Check(chest.GetComponentInChildren<InteractionPanel>(),"aim at chest");
        yield return Keypress(Key.Escape);
        yield return Keypress(Key.E,.35f);
        Check(bag.Consumables[pick]==2 && !chest.GetComponentInChildren<CollectableItem>(),"no chest interaction behind menu");
        yield return Keypress(Key.Escape);
        yield return Keypress(Key.E,.45f);
        var reward=chest.GetComponentInChildren<CollectableItem>();
        Check(reward && bag.Consumables[pick]==1, "open chest with E");
        string rewardName=reward ? reward.Data.Name : "";
        chest.Open();
        Check(chest.GetComponentsInChildren<CollectableItem>().Length==1 && bag.Consumables[pick]==1,"one reward per chest");
        if(reward)
        {
            aim=reward.GetComponent<Collider>();
            yield return new WaitForSeconds(.65f);
            Check(CollectableItem.Focused==reward, "aim at chest reward");
            yield return Keypress(Key.E,.5f);
            Check(bag.SafeItems.Contains(reward), "collect reward with E");
            if (bag.SafeItems.Contains(reward)) bag.Remove(reward);
        }
        Move(ghost.transform.position-inward*1.5f);
        aim=ghost.GetComponent<BoxCollider>();
        yield return new WaitForSeconds(.3f);
        Check(ghost.GetComponentInChildren<InteractionPanel>() && G.EffectsControllerTimedUI.frost.target>0,
            "gaze and ghost prompt at cemetery");
        ghost._Watching();
        ghost._Watching();
        stats.Fear=47;
        bag.TryUse(brave);
        Check(stats.Fear==0,"courage at ghost, fear="+stats.Fear);
        var initialLoot=FindObjectsByType<CollectableItem>(FindObjectsSortMode.None);
        yield return Keypress(Key.E,.45f);
        aim=null;
        Check(bag.Consumables[trap]==1 && G.EffectsControllerTimedUI.frost.target==0,"catch ghost with E");
        ghost._Gatcha();
        stats.Fear=0;
        stats.Damage(1, PlayerStats.Fear);
        Check(stats.Fear==1, "balanced ghost gaze");
        stats.Fear=0;
        Check(bag.Consumables[trap]==1,"one trap per ghost");
        var spiritDrops=FindObjectsByType<CollectableItem>(FindObjectsSortMode.None)
            .Except(initialLoot).ToArray();
        Check(spiritDrops.Length==1 && spiritDrops[0].transform.IsChildOf(dungeon.transform),"one spirit on current floor");
        Check(spiritDrops.Length==1 && spiritDrops[0].Data.Price>trap.Price &&
            spiritDrops[0].Data.Price<2*trap.Price, "one catch covers a trap, under two");
        var second=FindObjectsByType<Chest>(FindObjectsSortMode.None).First(c=>c!=chest);
        second.Open();
        var another=second.GetComponentInChildren<CollectableItem>();
        Check(another && another.Data.Name!=rewardName && bag.Consumables[pick]==0,
            "consecutive chests pay different rewards");
        var newItems=FindObjectsByType<CollectableItem>(FindObjectsSortMode.None)
            .Where(i=>i.transform.IsChildOf(dungeon.transform)).Take(6).ToArray();
        foreach(var item in newItems) item._Collect();
        Check(bag.SafeItems.Count==3 && bag.Items.Count==3,"safe and regular inventory");
        newItems[0]._Collect();
        bag.MoveToMain(bag.Items[0]);
        Check(bag.AllItems.Count==6,"no duplicate pickup or invalid transfer");
        bag.TryMoveToSafe(bag.Items[0]);
        Check(bag.SafeItems.Count==3 && bag.Items.Count==3,"full bag");
        bag.MoveToMain(bag.SafeItems[0]);
        bag.TryMoveToSafe(bag.Items[0]);
        Check(bag.SafeItems.Count==3 && bag.Items.Count==3,"swap items");
        int gold=G.Currency.Coins;
        int expected=bag.SafeItems.Sum(item=>item.Data.Price);
        var watcher=FindObjectsByType<EnemyAuraTrap>(FindObjectsSortMode.None).First(g=>g!=ghost);
        watcher._Watching();
        stats.Damage(100);
        yield return null;
        Check(G.IsPaused && dungeon.Plan.Floor==1 && G.Currency.Coins==gold+expected,"defeat pays only safe items");
        Check(!spiritDrops.Any(item=>item),"no orphan ghost rewards after defeat, old="+spiritDrops.Count(item=>item));
        G.Game.OnGameEnd(true);
        Check(G.Currency.Coins==gold+expected,"no duplicate reward");
        Resume();
        yield return new WaitForSecondsRealtime(.3f);
        Check(stats.HP==100 && stats.Fear==0 && bag.AllItems.Count==0,"fresh run");
        Check(stats.GetComponentsInChildren<ValueBar>().All(b=>b.Value==(b.HighIsDanger ? stats.Fear : stats.HP)),"HUD reset");
        Check(G.EffectsControllerTimedUI.frost.target==0 && G.EffectsControllerTimedUI.red.current==0,"clean overlays on restart");
        yield return CheckSpikes();
        stats.Damage(10);
        yield return Keypress(Key.Digit2);
        Check(stats.HP==100 && bag.Consumables[heal]==1,"healing hotkey");
        Move(new Vector3(0,0,-8));
        yield return new WaitForSecondsRealtime(.3f);
        stats.Fear=199;
        stats.Damage(1,PlayerStats.Fear);
        Check(stats.HP<100,"fear cap damages HP");
        int bottles=bag.Consumables[brave];
        yield return Keypress(Key.Digit1);
        Check(bag.Consumables[brave]==bottles-1 && stats.Fear<10,"courage hotkey");
        Move(spawn);
        yield return new WaitForSecondsRealtime(.26f);
        Check(stats.Fear==0,"return to fire");
        foreach(var item in FindObjectsByType<CollectableItem>(FindObjectsSortMode.None).Take(5)) item._Collect();
        expected=bag.AllItems.Sum(item=>item.Data.Price);
        gold=G.Currency.Coins;
        yield return Keypress(Key.Digit3);
        Check(G.IsPaused && dungeon.Plan.Floor==2 && G.Currency.Coins==gold+expected,"portal stone and full reward");
        Click(lobby,"Crypt/Collection");
        Click(lobby,"Crypt/Shop");
        int keys=bag.Consumables[pick];
        int balance=G.Currency.Coins;
        Click(lobby,pick.Name);
        Check(G.Currency.Coins==balance-pick.Price && bag.Consumables[pick]==keys+1,"shop purchase");
        Check(!G.Currency.RemoveCurrency(G.Currency.Coins+1) && G.Currency.Coins==balance-pick.Price,
            "overspending blocked");
        Click(lobby,"Crypt/Enter");
        yield return new WaitForSecondsRealtime(.36f);
        for(int i=0;i<3;i++) yield return PortalTest();
        // Capture expected values separately so the second process can detect lost data.
        PlayerPrefs.SetInt("auditGold",G.Currency.Coins);
        PlayerPrefs.SetInt("auditCollection",bag.Collected.Count);
        foreach(var kv in bag.Consumables) PlayerPrefs.SetInt("audit"+kv.Key.name,kv.Value);
        Finish();
    }

    IEnumerator Window()
    {
        string name=ui.InMenu?"menu":"inventory";
        float fear=stats.Fear;
        Vector3 p=player.transform.position;
        yield return Keypress(Key.W,.3f);
        Check(G.Control.CursorActive && stats.Fear==fear && Vector3.Distance(p,player.transform.position)<.01f,
            name+" blocks movement and fear, delta="+(stats.Fear-fear)+" walk="+Vector3.Distance(p,player.transform.position));
    }

    static T Field<T>(object obj, string name) =>
        (T)obj.GetType().GetField(name, System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic).GetValue(obj);

    IEnumerator CheckSpikes()
    {
        // Even short layouts without spikes exercise the actual prefab and its trigger.
        var spike = FindFirstObjectByType<SpikesTrap>();
        if (!spike)
        {
            var obj = Instantiate(Field<GameObject>(dungeon, "_spikes"), Vector3.zero,
                Quaternion.identity, dungeon.transform.GetChild(0));
            spike = obj.GetComponent<SpikesTrap>();
            spike.Activate();
        }
        Vector3 home = player.transform.position;
        float hp = stats.HP;
        int tile = Enumerable.Range(0,dungeon.Plan.Count)
            .OrderBy(i=>(CryptArchitecture.Center(dungeon.Plan,i)-spike.transform.position).sqrMagnitude).First();
        Vector3 away = CryptArchitecture.Axes[Enumerable.Range(0,4).First(d=>dungeon.Plan.Open(tile,d))];
        Move(spike.transform.position);
        yield return new WaitForSeconds(.25f);
        for (int i=0;i<8;i++)
        {
            player.Move(away*.23f);
            yield return null;
        }
        yield return new WaitForSeconds(2.95f);
        Check(stats.HP == hp, "walk off spikes in time");
        Move(spike.transform.position);
        yield return new WaitForSeconds(.25f);
        Move(home);
        yield return new WaitForSeconds(2.95f);
        Check(stats.HP == hp, "leave spikes before impact");
        Move(spike.transform.position);
        yield return new WaitForSeconds(2.35f);
        Check(stats.HP == hp - 10, "spike damage once, HP=" + stats.HP);
        Move(home);
        yield return new WaitForSeconds(.25f);
    }

    void CheckPassages()
    {
        var plan = dungeon.Plan;
        int tested = 0, blocked = 0;
        float scale = player.transform.lossyScale.x;
        float radius = player.radius * scale;
        float height = player.height * scale;
        Physics.SyncTransforms();
        void Walk(Vector3 foot, Vector3 axis, float distance)
        {
            tested++;
            if (Physics.CapsuleCast(foot + Vector3.up * (radius + .04f),
                foot + Vector3.up * (height - radius + .04f), radius,
                axis, out var hit, distance, 1, QueryTriggerInteraction.Ignore))
            {
                Debug.Log($"[AUDIT] Blocked at {hit.point} by {hit.collider} seed {dungeon.Seed}");
                blocked++;
            }
        }
        for (int i=0; i<plan.Count; i++)
        for (int d=0; d<2; d++)
        {
            if (!plan.Open(i,d)) continue;
            var axis = CryptArchitecture.Axes[d];
            Walk(CryptArchitecture.Center(plan,i) + axis*1.65f, axis, 2.7f);
        }
        foreach (var wing in plan.Wings)
        {
            var p = CryptArchitecture.WingOrigin(plan,wing);
            var axis = CryptArchitecture.Axes[wing.Side];
            var side = Vector3.Cross(Vector3.up,axis);
            Walk(p - axis*1.35f - side*(wing.Through ? 3 : 0), axis, 2.7f);
            if (!wing.Through) continue;
            Walk(p - axis*1.35f + side*3, axis, 2.7f);
            Walk(p + axis*1.25f - side*3, side, 6);
        }
        Check(blocked == 0, $"floor {plan.Floor}, {tested} corridors and wing passages, seed {dungeon.Seed}");

        var spikes = FindObjectsByType<SpikesTrap>(FindObjectsSortMode.None);
        var loot = FindObjectsByType<Chest>(FindObjectsSortMode.None).Cast<Component>()
            .Concat(FindObjectsByType<CollectableItem>(FindObjectsSortMode.None)).ToList();
        Check(!loot.Any(x => spikes.Any(s => Vector3.Distance(x.transform.position,s.transform.position)<3)),
            $"{loot.Count} treasures clear of {spikes.Length} spike traps");
    }

    IEnumerator Traverse()
    {
        var plan = dungeon.Plan;
        var route = plan.Route;
        int reached = 0;
        foreach (int cell in route)
        {
            var center = CryptArchitecture.Center(plan,cell);
            if (plan.Hearth[cell] && cell != plan.Start)
            {
                // Braziers have solid plinths. Skirt the central metre on the turn.
                Vector3 incoming = (center - CryptArchitecture.Center(plan,route[reached-1])).normalized;
                Vector3 outgoing = (CryptArchitecture.Center(plan,route[reached+1]) - center).normalized;
                Vector3 side = incoming == outgoing ? Vector3.Cross(Vector3.up,incoming) : outgoing;
                yield return WalkTo(center-incoming*1.4f);
                yield return WalkTo(center-incoming*1.2f+side*1.2f);
                if (side != outgoing) yield return WalkTo(center+incoming*1.2f+side*1.2f);
                yield return WalkTo(center+outgoing*1.4f);
                Check(stats.Refuge && stats.Fear==0,"refuge in cell "+cell);
            }
            else yield return WalkTo(center);
            if (G.IsPaused || stalled) break;
            reached++;
        }
        Check(reached == route.Count, $"controller from cathedral to exit {reached}/{route.Count} cells, position {player.transform.position}");
    }

    bool stalled;

    IEnumerator WalkTo(Vector3 goal)
    {
        int steps = 0;
        while (!G.IsPaused && !stalled && steps++ < 55)
        {
            var delta = goal - player.transform.position;
            delta.y = 0;
            if (delta.magnitude < .1f) yield break;
            player.Move(Vector3.ClampMagnitude(delta,.42f));
            yield return null;
        }
        stalled = true;
        Debug.Log("[AUDIT] Could not walk to " + goal);
    }

    IEnumerator PortalTest()
    {
        var plan=dungeon.Plan;
        var gate=FindFirstObjectByType<GameEndArea>().transform;
        CheckPassages();
        var home=player.transform.position;
        Move(new Vector3(0,0,-8));
        yield return new WaitForSeconds(.25f);
        float fear=stats.Fear, began=Time.time;
        yield return new WaitForSeconds(3f);
        float elapsed=Time.time-began;
        int seconds=plan.Floor==1 ? 30 : plan.Floor==2 ? 26 : 23;
        Check(!stats.Refuge && Mathf.Abs(stats.Fear-fear-elapsed*200/seconds)<=1,
            $"floor {plan.Floor} fear +{stats.Fear-fear} in {elapsed:F2}s");
        Move(home);
        yield return new WaitForSeconds(.25f);
        stalled=false;
        yield return Traverse();
        // On failure still test the gate independently so later floors also run.
        if (stalled && !G.IsPaused) Move(CryptArchitecture.Center(plan,plan.Exit));
        yield return new WaitForSecondsRealtime(.28f);
        for(int i=0;i<18 && !G.IsPaused;i++)
        {
            player.Move(gate.forward*.16f);
            yield return new WaitForFixedUpdate();
        }
        yield return new WaitForSecondsRealtime(.17f);
        Check(G.IsPaused && dungeon.Plan.Floor==plan.Floor%3+1,"gate "+plan.Floor+" to "+dungeon.Plan.Floor);
        if(G.IsPaused) Resume();
        yield return new WaitForSecondsRealtime(.25f);
    }

    void Finish()
    {
        Check(runtimeErrors == 0, "no runtime errors");
        Debug.Log($"[AUDIT] Checks {checks} failed {failures}");
        Application.Quit(failures==0 ? 0 : 2);
    }
}
#endif
