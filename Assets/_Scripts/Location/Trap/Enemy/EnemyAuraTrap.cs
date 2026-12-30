using System.Collections;
using UnityEngine;

// LanternFocus samples the camera before we resolve movement and the attack for this frame.
[DefaultExecutionOrder(110)]
public class EnemyAuraTrap : DungeonTrap
{
    [SerializeField] bool _autoArmOnStart = true;
    [SerializeField] MarketItemData _cons;
    [SerializeField] InteractionPanel _interactionPanel;
    [SerializeField] CollectableItem _item;
    [SerializeField] GameObject _itemTrap;

    const float AttackTime = 1.2f, StunTime = 4f;
    const float Reach = 2.3f, Leash = 2.55f;
    const int Stone = 1 << 0;
    enum Mode { Patrol, Retreat, Stun, Recover }

    public static EnemyAuraTrap Threat { get; private set; }
    public float AttackProgress { get; private set; }
    public float FocusProgress { get; private set; }
    public bool Stunned => mode == Mode.Stun && !Captured;
    public bool Retreating => mode == Mode.Retreat && !Captured;
    public bool Captured { get; private set; }
    public bool CanCapture => Stunned && _interactionPanel && _interactionPanel.gameObject.activeInHierarchy;
    public bool Lit => lightFrame == Time.frameCount;

    Mode mode;
    Vector3 home, plate, approach, destination;
    bool guarding, armed, watching, focused;
    int lightFrame = -1, patrolSide = 1;
    float remaining, lostLight, gazeTime, stride;
    AudioSource footsteps;
    static AudioClip knock;
    static readonly Collider[] nearby = new Collider[16];

    void Awake()
    {
        home = transform.position;
        // The old aura trigger is no longer a damage source or an aim target.
        if (TryGetComponent<SphereCollider>(out var aura)) aura.enabled = false;
        if (TryGetComponent<LookAtPlayer>(out var turn)) turn.enabled = false;
    }

    void Start()
    {
        if (_autoArmOnStart) Activate();
    }

    public override void Activate() => armed = !Captured;

    // The room reserves a clear lane. Only a deliberate retreat visits the pressure plate.
    public void GuardPlate(Vector3 plateCenter, Vector3 approach)
    {
        guarding = true;
        this.approach = approach;
        plate = plateCenter;
        plate.y = this.approach.y = home.y;
    }

    public void Illuminate(bool focused)
    {
        if (!G.CanPlay || !armed || Captured) return;
        lightFrame = Time.frameCount;
        this.focused = focused;
    }

    void LateUpdate()
    {
        var player = G.PlayerStatManager;
        if (!armed || !G.CanPlay || !player)
        {
            // A menu freezes the swing. Opening the backpack cannot parry it.
            if (!armed || !player || G.IsPaused) CancelAttack();
            FocusProgress = 0;
            return;
        }

        float dt = Time.deltaTime;
        if (dt <= 0) return;
        Vector3 offset = player.transform.position - transform.position;
        offset.y = 0;
        float distance = offset.magnitude;
        bool visible = distance < 7.5f && CanSee(player);
        bool hunting = visible && !player.Refuge;
        if (visible || guarding) Face(visible ? offset : approach - home, dt);

        if (mode == Mode.Retreat)
        {
            if (!Move(destination, 2.6f, dt) || (transform.position - destination).sqrMagnitude < .0001f)
            {
                mode = Mode.Stun;
                remaining = StunTime;
                Knock(1.05f, .7f);
                RefreshPrompt();
            }
            return;
        }
        if (mode == Mode.Stun)
        {
            remaining -= dt;
            if (remaining <= 0)
            {
                mode = Mode.Recover;
                remaining = 1f;
                RefreshPrompt();
            }
            else if (remaining <= .55f && remaining + dt > .55f) Knock(1.36f, .4f);
            return;
        }
        if (mode == Mode.Recover)
        {
            // Step clear before another flash can pin the knight to the same plate.
            Move(home, 2f, dt);
            remaining -= dt;
            if (remaining <= 0) mode = Mode.Patrol;
            return;
        }

        bool lit = Lit && visible;
        if (lit && focused)
        {
            lostLight = 0;
            FocusProgress = Mathf.Min(1f, FocusProgress + dt / player.RepelSeconds);
            if (FocusProgress >= 1f)
            {
                CancelAttack();
                mode = Mode.Retreat;
                destination = guarding ? plate : ClampToLair(transform.position - offset.normalized * 1.9f);
                FocusProgress = 0;
                Knock(.88f, .75f);
                return;
            }
        }
        else if ((lostLight += dt) > .15f || !visible)
        {
            FocusProgress = 0;
        }

        // An ordinary glance always cancels a swing. A lingering gaze makes free spirits flank.
        gazeTime = lit ? gazeTime + dt : 0;
        if (!hunting || lit || distance > Reach) CancelAttack();
        else if (!Threat || Threat == this)
        {
            if (!Threat)
            {
                Threat = this;
                Knock(.72f, .95f);
            }
            AttackProgress += dt / AttackTime;
            if (AttackProgress >= 1f)
            {
                CancelAttack();
                mode = Mode.Recover;
                remaining = 1f;
                Knock(.55f, 1f);
                player.Damage(25, PlayerStats.Fear);
            }
            return;
        }

        if (distance > 12f || FocusProgress > 0 || (lit && gazeTime < .8f)) return;
        if (hunting && !lit)
        {
            var target = transform.position + offset;
            if (guarding)
            {
                Vector3 lane = home - approach;
                float travel = Mathf.Clamp(Vector3.Dot(target - approach, lane.normalized), 0, lane.magnitude);
                target = approach + lane.normalized * travel;
            }
            else target = ClampToLair(target);
            if (distance > 1.1f) Move(target, 1.45f, dt);
        }
        else
        {
            Vector3 target;
            if (guarding) target = patrolSide > 0 ? approach : home;
            else
            {
                var side = lit ? Vector3.Cross(Vector3.up, offset.normalized) : Vector3.forward;
                target = home + side * (.85f * patrolSide);
            }
            if (!Move(target, .78f, dt)) patrolSide = -patrolSide;
        }
    }

    Vector3 ClampToLair(Vector3 point) => home + Vector3.ClampMagnitude(point - home, Leash);

    bool CanSee(PlayerStatManager player)
    {
        Vector3 eye = Vector3.up * .95f;
        return !Physics.Linecast(transform.position + eye, player.transform.position + eye,
            out var hit, Stone, QueryTriggerInteraction.Ignore) || hit.transform == player.transform;
    }

    void Face(Vector3 direction, float dt)
    {
        if (direction.sqrMagnitude > .001f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), 440f * dt);
    }

    bool Move(Vector3 target, float speed, float dt)
    {
        var next = Vector3.MoveTowards(transform.position, target, speed * dt);
        float moved = Vector3.Distance(transform.position, next);
        if (moved < .00001f || (!guarding && !Clear(next))) return false;
        transform.position = next;
        stride += moved;
        if (stride > .79f)
        {
            stride = 0;
            Knock(guarding ? .95f : 1.25f, guarding ? .5f : .18f);
        }
        return true;
    }

    // All normal patrols stay on the same flat bay or its doors. Reserve landing space for
    // the collectible too, so catching a moving spirit cannot leave its trophy on spikes.
    static bool Clear(Vector3 feet)
    {
        int count = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * .53f, feet + Vector3.up * 1.14f,
            .39f, nearby, Stone, QueryTriggerInteraction.Collide);
        if (count == nearby.Length) return false;
        for (int i = 0; i < count; i++)
        {
            var other = nearby[i];
            if (!other.isTrigger || other.TryGetComponent<Fire>(out _) || other.GetComponentInParent<SpikesTrap>())
                return false;
        }
        // Patrols and their dropped trophies belong on the flat landing.
        return Physics.Raycast(feet + Vector3.up * .15f, Vector3.down, out var floor,
            .3f, Stone, QueryTriggerInteraction.Ignore) && floor.normal.y > .99f;
    }

    void CancelAttack()
    {
        if (Threat == this) Threat = null;
        AttackProgress = 0;
    }

    void OnDisable()
    {
        CancelAttack();
        _DontWatching();
    }

    // Wired by the four guardian prefabs through InteractionRaycastListener and InteractionPanel.
    public void _Watching()
    {
        watching = true;
        RefreshPrompt();
    }

    public void _DontWatching()
    {
        watching = false;
        RefreshPrompt();
    }

    void RefreshPrompt()
    {
        if (_interactionPanel)
            _interactionPanel.gameObject.SetActive(watching && Stunned && G.CanPlay &&
                G.Inventory.Consumables.TryGetValue(_cons, out var count) && count > 0);
    }

    public void _Gatcha()
    {
        if (!CanCapture || !watching || !G.CanPlay || !CanSee(G.PlayerStatManager) ||
            !G.Inventory.RemoveConsumable(_cons)) return;
        Captured = true;
        armed = false;
        _DontWatching();
        foreach (var hitbox in GetComponentsInChildren<Collider>()) hitbox.enabled = false;

        var trap = Instantiate(_itemTrap, transform.position, _itemTrap.transform.rotation, transform.parent);
        // Leave the pressure plate free for the backup weight, even after a capture.
        Vector3 drop = guarding ? plate + Vector3.Cross(Vector3.up, plate - approach).normalized * 1.25f
            : transform.position;
        var item = Instantiate(_item, drop, _item.transform.rotation, transform.parent);
        Vector3 away = drop - G.PlayerStatManager.transform.position;
        away.y = 0;
        if (away.sqrMagnitude > .0001f) item.transform.rotation = Quaternion.LookRotation(away);
        StartCoroutine(Shrink(trap));
    }

    IEnumerator Shrink(GameObject trap)
    {
        while (transform.localScale.y > .1f)
        {
            transform.localScale *= 1f - Time.deltaTime * 3f;
            yield return null;
        }
        Destroy(trap);
        Destroy(gameObject);
    }

    // A short impact with two inharmonic rings. Reuse one clip for all guardians.
    void Knock(float pitch, float gain)
    {
        if (!footsteps)
        {
            footsteps = gameObject.AddComponent<AudioSource>();
            footsteps.outputAudioMixerGroup = GetComponent<AudioSource>().outputAudioMixerGroup;
            footsteps.spatialBlend = 1;
            footsteps.dopplerLevel = 0;
            footsteps.minDistance = 2;
            footsteps.maxDistance = 8;
            footsteps.rolloffMode = AudioRolloffMode.Linear;
        }
        if (!knock)
        {
            const int hz = 22050;
            var samples = new float[hz / 3];
            var noise = new System.Random(58);
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / hz;
                samples[i] = .46f * Mathf.Exp(-24*t) * Mathf.Sin(540*t)
                           + .35f * Mathf.Exp(-95*t) * ((float)noise.NextDouble()*2 - 1)
                           + .17f * Mathf.Exp(-18*t) * Mathf.Sin(4820*t)
                           + .08f * Mathf.Exp(-23*t) * Mathf.Sin(8230*t);
            }
            knock = AudioClip.Create("Iron tread", samples.Length, 1, hz, false);
            knock.SetData(samples, 0);
        }
        footsteps.pitch = pitch;
        footsteps.PlayOneShot(knock, gain);
    }
}
