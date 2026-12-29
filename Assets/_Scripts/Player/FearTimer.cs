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
        if (_dungeon.Plan == null || stats.Refuge)
        {
            _ticks = 0;
            stats.Fear = 0;
            return;
        }

        // Use the original limit. Raising the cap must buy time, not speed up the timer.
        int secondsToLimit = _dungeon.Plan.Floor switch { 1 => 30, 2 => 26, _ => 23 };
        _ticks += (double)Time.deltaTime * stats.BaseFearLimit / secondsToLimit;
        while (_ticks >= 1 && G.CanPlay && _dungeon.Plan != null)
        {
            _ticks -= 1;
            stats.Damage(_damage, PlayerStats.Fear);
        }
    }
}
