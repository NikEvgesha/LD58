using UnityEngine;
using UnityEngine.Events;
public enum PlayerStats
{
    HP,
    Fear,
}
public class PlayerStatManager : MonoBehaviour
{
    [SerializeField] private float _hpMax = 100;
    [SerializeField] private float _fearLimit = 100;

    [Header("Ёфекты")]
    [Header("”рон HP")]
    [SerializeField] private float _damageShakePower = 0.3f;
    [SerializeField] private float _damageShakeTime = 0.25f;
    [SerializeField] private float _damageRednessPower = 0.7f;
    [SerializeField] private float _damageRednessTime = 0.3f;

    [Header("”рон ћенталки")]
    [SerializeField] private float _damageFreezePower = 0.8f;
    [SerializeField] private float _damageFreezeTime = 0.8f;


    private Fire _refuge;
    public Fire Refuge
    {
        get => _refuge && _refuge.Contains(transform.position) ? _refuge : null;
        set => _refuge = value;
    }
    public float BaseHP => _hpMax;
    public float BaseFearLimit => _fearLimit;
    public float MaxHP => BaseHP + PermanentUpgrades.HealthBonus(G.SaveManager.Upgrades.Rank(UpgradeTrack.Health));
    public float FearLimit => BaseFearLimit + PermanentUpgrades.ResolveBonus(G.SaveManager.Upgrades.Rank(UpgradeTrack.Resolve));
    public float RepelSeconds => PermanentUpgrades.FocusSeconds(G.SaveManager.Upgrades.Rank(UpgradeTrack.Lantern));
    private float _fearAdd = 0;
    private float _fear = -1;
    public float Fear
    {
        get { return _fear; }
        set
        {
            value = Refuge ? 0 : Mathf.Max(0, value);
            if (_fear == value) return;
            if (value >= FearLimit)
            {
                _fear = FearLimit;
                DeadFear();
            }
            else
            {
                _fear = value;
            }
            ChangeFear?.Invoke(_fear);
        }
    }

    private float _hp;
    public float HP
    {
        get { return _hp; }
        set
        {
            if (_hp == value) return;
            if (_hp > value)
            {
                if (G.EffectsControllerTimedUI.red.current == 0)
                {
                    G.EffectsControllerTimedUI.AddRedImpulse(_damageRednessPower);
                    G.EffectsControllerTimedUI.Shake(_damageShakePower, _damageShakeTime);
                    ChangeHPOne?.Invoke();
                }
            }

            if (value <= 0)
            {
                _hp = 0;
                Dead();
            }
            else
            {
                _hp = value;
            }
            ChangeHP?.Invoke(_hp);

        }
    }
    public UnityEvent<float> ChangeHP;
    public UnityEvent ChangeHPOne;
    public UnityEvent<float> ChangeFear;
    public UnityEvent ChangeFearOne;

    private void Awake()
    {
        if (G.PlayerStatManager == null)
            G.PlayerStatManager = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        HP = MaxHP;
        Fear = 0;
        G.SaveManager.Upgrades.Purchased += UpgradePurchased;
        G.Game.GameStart.AddListener(StartNew);
        G.Inventory.ItemUsed.AddListener(UseItem);
    }
    private void StartNew()
    {
        _fearAdd = 0;
        if (G.EffectsControllerTimedUI) G.EffectsControllerTimedUI.ResetDamage();
        HP = MaxHP;
        Fear = 0;
        SyncGauges();
    }

    private void UpgradePurchased(UpgradeTrack track)
    {
        if (track == UpgradeTrack.Lantern) return;
        if (track == UpgradeTrack.Health) HP = MaxHP;
        SyncGauges();
    }

    private void SyncGauges()
    {
        // A prefab gauge can still have its original limit when a save is loaded.
        foreach (var bar in GetComponentsInChildren<ValueBar>())
        {
            bar.SetRange(0, bar.HighIsDanger ? FearLimit : MaxHP);
            bar.Value = bar.HighIsDanger ? Fear : HP;
            bar.SnapToTarget();
        }
    }

    private void OnDestroy()
    {
        if (G.SaveManager) G.SaveManager.Upgrades.Purchased -= UpgradePurchased;
        if (G.Game) G.Game.GameStart.RemoveListener(StartNew);
        if (G.Inventory) G.Inventory.ItemUsed.RemoveListener(UseItem);
        if (G.PlayerStatManager == this)
            G.PlayerStatManager = null;
    }
    private void UseItem(MarketItemData useItem)
    {
        switch (useItem.ConsumableType)
        {
            case ConsumableType.Picklock:
                break;
            case ConsumableType.GhostTrap:
                break;
            case ConsumableType.HealPotion:
                HP = MaxHP;
                break;
            case ConsumableType.FearPotion:
                Fear = 0;
                break;
            case ConsumableType.Teleport:
                G.Game.OnGameEnd(true);
                break;
            default:
                break;
        }
    }
    public void Damage(int damage,PlayerStats stat = PlayerStats.HP)
    {
        if (!G.CanPlay || damage <= 0) return;
        switch (stat)
        {
            case PlayerStats.HP:
                HP -= damage;
                break;
            case PlayerStats.Fear:
                Fear += damage + _fearAdd;
                break;
        }
    }
    public void FearDamage(int damage)
    {
        Fear -= damage;
    }
    private void Dead()
    {
        G.Game.OnGameEnd();
    }
    private void DeadFear()
    {
        Damage(1);
    }
    public void AddMultipliFear()
    {
        G.EffectsControllerTimedUI.SetFreezeTarget(_damageFreezePower);
        _fearAdd++;
        ChangeFearOne?.Invoke();
    }
    public void RemoveMultipliFear()
    {
        _fearAdd = Mathf.Max(0, _fearAdd - 1);
        if (_fearAdd == 0 && G.EffectsControllerTimedUI)
            G.EffectsControllerTimedUI.SetFreezeTarget(0);
    }
}

