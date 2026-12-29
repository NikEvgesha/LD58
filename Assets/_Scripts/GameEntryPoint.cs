using UnityEngine;

public class GameEntryPoint : MonoBehaviour
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private Inventory _inventory;
    [SerializeField] private GameObject _gameUI;
    [SerializeField] private GameObject _lobbyUI;
    //[SerializeField] private PlayerManager _player;
    //[SerializeField] private UI _ui;
    [SerializeField] private ProceduralGeneration _proceduralGeneration;


    private void Start()
    {
        Instantiate(_inventory).Init();
        var dungeon = Instantiate(_proceduralGeneration);
        var lobby = Instantiate(_lobbyUI).GetComponent<ResultUI>();
        G.Game.Init(dungeon, lobby);
        Transform spawn = GameObject.FindWithTag("SpawnPoint").transform;
#if LD58_SCALES_PREVIEW
        // The optional encounter preview bypasses the courtyard.
        spawn.position = HallOfScales.Active.Entrance + new Vector3(-.25f,.055f,.42f);
#endif
        var player = Instantiate(_player, spawn.position, spawn.rotation);
        player.Respawn(spawn);
        player.GetComponentInChildren<CryptLantern>().Equip(dungeon.Stone);
        player.GetComponent<FearTimer>().Init(dungeon);
        
        Instantiate(_gameUI).GetComponent<CryptUI>().Build(lobby);

        G.GameLoader.ShowLoadingImage(false);
        G.Game.OnGameStart();
    }
}
