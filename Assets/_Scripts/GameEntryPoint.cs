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
        dungeon.Init();

        var lobby = Instantiate(_lobbyUI).GetComponent<ResultUI>();
        Transform spawn = GameObject.FindWithTag("SpawnPoint").transform;
        var player = Instantiate(_player, spawn.position, spawn.rotation);
        player.GetComponent<FearTimer>().Init(dungeon);
        
        Instantiate(_gameUI).GetComponent<CryptUI>().Build(lobby);

        G.GameLoader.ShowLoadingImage(false);
        G.Game.OnGameStart();
    }
}
