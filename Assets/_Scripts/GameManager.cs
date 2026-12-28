using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<bool> GameEnd;
    public UnityEvent GameStart;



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

    public void OnGameStart()
    {
        GameStart?.Invoke();
        G.IsPaused = false;
        G.Control.CursorActive = false;
    }

    public void OnGameEnd(bool win = false)
    {
        if (G.IsPaused) return;
        G.IsPaused = true;
        G.GameLoader.ShowGameEndImage(true);
        GameEnd?.Invoke(win);
        Transform spawnPoint = GameObject.FindWithTag("SpawnPoint").transform;
        G.PlayerStatManager.GetComponent<PlayerController>().Respawn(spawnPoint);
        G.SaveManager.SaveCollection(G.Inventory.Collected);
        G.GameLoader.ShowGameEndImage(false);
    }


}
