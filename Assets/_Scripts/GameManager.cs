using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<bool> GameEnd;
    public UnityEvent GameStart;
    ProceduralGeneration dungeon;
    public bool IsSurface => dungeon && dungeon.Plan == null;
    internal SurfaceYard Yard => dungeon.Yard;
    public int Floor => dungeon.Plan?.Floor ?? 0;
    public int Reward { get; private set; }
    public IReadOnlyList<KeyValuePair<CollectableItemData, int>> Recovered { get; private set; }

    private void Awake()
    {
        if (G.Game == null)
        {
            G.Game = this;
            DontDestroyOnLoad(gameObject);
        } else
        {
            Destroy(gameObject);
        }
    }

    public void Init(ProceduralGeneration world, ResultUI lobby)
    {
        dungeon = world;
        dungeon.Init(lobby);
    }

    public void OnGameStart()
    {
        GameStart?.Invoke();
        G.IsPaused = false;
        G.Control.CursorActive = false;
    }

    public void OnGameEnd(bool win = false)
    {
        if (G.IsPaused || IsSurface) return;
        G.IsPaused = true;
        G.GameLoader.ShowGameEndImage(true);
        Recovered = G.Inventory.GetResultItems(win);
        Reward = Recovered.Sum(item => item.Key.Price * item.Value);
        G.Currency.AddCurrency(Reward);
        GameEnd?.Invoke(win);
        G.SaveManager.SaveCollection(G.Inventory.Collected);
        if (!win) ReturnToShop(true);
        G.GameLoader.ShowGameEndImage(false);
    }

    public void EnterCave()
    {
        if (!IsSurface || !G.CanPlay) return;
        dungeon.EnterFloor(1);
        Respawn();
    }

    public void Descend()
    {
        if (IsSurface || !G.IsPaused || Floor >= 3) return;
        dungeon.EnterFloor(Floor + 1);
        Respawn();
    }

    public void ReturnToShop(bool defeated = false)
    {
        if (IsSurface || !G.IsPaused) return;
        dungeon.ReturnToSurface();
        Yard.AtCounter(defeated, Reward);
        Respawn();
    }

    void Respawn()
    {
        var spawn = GameObject.FindWithTag("SpawnPoint").transform;
        G.PlayerStatManager.GetComponent<PlayerController>().Respawn(spawn);
        OnGameStart();
    }
}
