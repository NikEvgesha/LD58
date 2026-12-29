using UnityEngine;

// The optional antechamber is generated once per floor. Its gate never blocks the portal.
internal sealed class HallOfScales : MonoBehaviour
{
    internal const float Length = 10.5f;
    internal static HallOfScales Active { get; private set; }
    internal EnemyAuraTrap Knight { get; private set; }
    internal Collider Crystal, Handle;
    internal Transform Gate, Plate, Shutter, Weight, Seal;
    internal bool Exposed => shutterLift > .86f;
    internal bool Latched { get; private set; }
    internal bool Open { get; private set; }
    internal bool Celebrate => Open && announcement > 0;
    internal float Progress { get; private set; }
    internal Vector3 Entrance { get; private set; }
    internal Vector3 PlateCenter => Entrance + Vector3.forward * 6.2f;

    float shutterLift, gateLift, descent, announcement, lostLight;
    int lastLitFrame = -1;
    bool pressed;
    AudioSource mechanism;
    AudioClip strike;

    void OnEnable() => Active = this;
    void OnDisable() { if (Active == this) Active = null; }

    internal void Bind(EnemyAuraTrap knight, Vector3 entrance)
    {
        Entrance = entrance;
        Knight = knight;
        knight.GuardPlate(PlateCenter, entrance + Vector3.forward * 3);
        mechanism = gameObject.AddComponent<AudioSource>();
        mechanism.playOnAwake = false;
        var voice = knight.GetComponent<AudioSource>();
        if (voice) mechanism.outputAudioMixerGroup = voice.outputAudioMixerGroup;
        const int rate = 22050;
        var data = new float[rate];
        for (int i=0; i<data.Length; i++)
        {
            float t = i / (float)rate;
            data[i] = .34f * Mathf.Exp(-6*t) * Mathf.Sin(t*2673)
                + .16f * Mathf.Exp(-8*t) * Mathf.Sin(t*5571)
                + .3f * Mathf.Exp(-28*t) * Mathf.Sin(t*589);
        }
        strike = AudioClip.Create("Vault mechanism", rate, 1, rate, false);
        strike.SetData(data, 0);
    }

    void OnDestroy() { if (strike) Destroy(strike); }

    void Ring(float pitch)
    {
        mechanism.pitch = pitch;
        mechanism.PlayOneShot(strike, .72f);
    }

    internal bool InRoom(Vector3 eye)
    {
        var v = eye - Entrance;
        return Mathf.Abs(v.x) < 5.6f && v.z > -.4f && v.z < Length + .5f;
    }

    bool OnPlate(Vector3 feet)
    {
        var p = feet - PlateCenter;
        return Mathf.Abs(p.x) < .79f && Mathf.Abs(p.z) < .79f && p.y < .3f;
    }

    internal void Pull()
    {
        if (!G.CanPlay || Open || Latched) return;
        Latched = true;
        Handle.enabled = false;
        Ring(.73f);
    }

    internal void Charge()
    {
        if (!G.CanPlay || Open || !Exposed || OnPlate(G.PlayerStatManager.transform.position)) return;
        lastLitFrame = Time.frameCount;
        lostLight = 0;
        Progress = Mathf.Min(1, Progress + Time.deltaTime / .8f);
        if (Progress < 1) return;
        Open = true;
        announcement = 2.6f;
        Crystal.enabled = Handle.enabled = false;
        Ring(1.48f);
    }

    void Update()
    {
        if (!G.CanPlay || !G.PlayerStatManager) return;
        float dt = Time.deltaTime;
        announcement -= dt;
        if (Latched)
        {
            descent = Mathf.Min(1, descent + dt * 1.5f);
            Weight.localPosition = Vector3.down * (descent * 2.7f);
        }
        bool loaded = Open || descent >= 1 || OnPlate(G.PlayerStatManager.transform.position)
            || (Knight && !Knight.Captured && OnPlate(Knight.transform.position));
        if (pressed != loaded)
        {
            pressed = loaded;
            Ring(pressed ? 1.04f : .58f);
        }
        shutterLift = Mathf.MoveTowards(shutterLift, pressed ? 1 : 0, dt * 3.4f);
        Shutter.localPosition = Vector3.up * (1.72f * shutterLift);
        Plate.localPosition = Vector3.down * (.075f * shutterLift);
        // Focus is sampled later, after camera motion. A slow frame during a held
        // beam is still continuous light, not a gap in the input.
        if (!Open && (!pressed || (lastLitFrame < Time.frameCount-1 && (lostLight += dt) > .15f)))
            Progress = 0;
        Seal.localScale = Vector3.one * (1 + .23f * Progress);
        if (Open)
        {
            gateLift = Mathf.MoveTowards(gateLift, 1, dt * .85f);
            Gate.localPosition = Vector3.up * (3.32f * Mathf.SmoothStep(0, 1, gateLift));
        }
    }
}
