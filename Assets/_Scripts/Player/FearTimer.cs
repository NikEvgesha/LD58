using UnityEngine;

public class FearTimer : ManagedBehaviour
{
    [SerializeField] private int _damage;
    private ProceduralGeneration _dungeon;
    private double _ticks;

    public void Init(ProceduralGeneration dungeon) => _dungeon = dungeon;

    protected override void PausableUpdate()
    {
        if (!G.CanPlay || !_dungeon) return;
        var stats = G.PlayerStatManager;
        if (stats.Refuge)
        {
            _ticks = 0;
            stats.Fear = 0;
            return;
        }

        // Accumulate scaled game time so a tick never costs an extra render frame.
        int secondsToLimit = _dungeon.Plan.Floor switch { 1 => 30, 2 => 26, _ => 23 };
        _ticks += (double)Time.deltaTime * stats.FearLimit / secondsToLimit;
        while (_ticks >= 1 && G.CanPlay)
        {
            _ticks -= 1;
            stats.Damage(_damage, PlayerStats.Fear);
        }
    }
}
