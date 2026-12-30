using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

// Local +X is the launcher wall, +Z the far end of the gallery.
[DefaultExecutionOrder(60)]
internal sealed class PressureTrap : MonoBehaviour
{
    const float BallRadius = .62f, ChuteZ = 1.86f, Fall = .62f, Roll = 1.05f;
    const float ResetDelay = 2.4f, BurstTime = .42f;
    enum Phase { Ready, Warning, Flight, Spent }
    Phase phase;
    Transform tread, warning;
    Transform[] chips;
    PlateSounds sounds;
    CharacterController player;
    Vector3 lastCenter;
    float elapsed, delay, flight, wall;
    int damage;
    bool hit;

    internal static PressureTrap Alert { get; private set; }
    internal bool IsBoulder { get; private set; }
    internal bool Ready => phase == Phase.Ready;
    internal bool Flying => phase == Phase.Flight;
    internal Transform Projectile { get; private set; }
    internal float Progress => Mathf.Clamp01((Flying ? delay+elapsed : elapsed)/(delay+(IsBoulder ? Fall : 0)));

    // A side step along a crossing can put the player directly in the rolling lane.
    // Compare against the horizontal movement axes, independent of camera pitch.
    internal string DodgeHint(Vector3 viewRight)
    {
        Vector3 escape = IsBoulder ? transform.right : transform.forward;
        bool sideways = Mathf.Abs(Vector3.Dot(viewRight,escape)) >= .707107f;
        if (IsBoulder) return sideways ? "Traps/Boulder" : "Traps/BoulderAcross";
        return sideways ? "Traps/ArrowsSide" : "Traps/Arrows";
    }

    internal void Build(bool boulder, float radius, int floor, Material stone, List<Mesh> meshes, AudioMixerGroup mixer)
    {
        IsBoulder = boulder;
        wall = radius;
        // Let a steady walk clear the first drop on II. On III it takes a sidestep or sprint.
        delay = boulder ? (floor == 2 ? .60f : .50f) : .66f-.07f*(floor-1);
        damage = boulder ? 22+4*(floor-2) : 12+2*(floor-1);
        flight = boulder ? Fall+Roll : (2*wall-.36f)/8f;
        sounds = new PlateSounds(gameObject, mixer);
        tread = PlateArt.Plate(transform, boulder, stone, meshes);
        warning = PlateArt.Warning(transform, boulder, ChuteZ, stone, meshes);
        warning.gameObject.SetActive(false);
        if (boulder)
        {
            PlateArt.Chute(transform, ChuteZ, stone, meshes);
            Projectile = PlateArt.Boulder(transform, stone, meshes);
            var m = new CryptMesh(transform);
            m.Frame(Vector3.zero, Vector3.forward);
            m.Box(0,0,0,.15f,.14f,.18f,0x5e5062,.32f);
            m.Box(0,.03f,0,.16f,.042f,.19f,0xff8f34,.81f);
            chips = new Transform[10];
            chips[0] = m.Finish("Reliquary fragments",stone,meshes).transform;
            chips[0].gameObject.SetActive(false);
            for (int i=1; i<chips.Length; i++) chips[i] = Instantiate(chips[0],transform,false);
        }
        else
        {
            WallArrows.Mount(transform,wall,stone,meshes);
            Projectile = WallArrows.Volley(transform,stone,meshes);
        }
        Projectile.gameObject.SetActive(false);
    }

    void ClearAlert()
    {
        if (Alert == this) Alert = null;
    }
    void OnDisable() => ClearAlert();

    void LateUpdate()
    {
        bool paused = !G.CanPlay || !G.PlayerStatManager;
        sounds.Pause(paused);
        if (paused || Time.deltaTime <= 0) return;
        if (!player) player = G.PlayerStatManager.GetComponent<CharacterController>();
        var feet = transform.InverseTransformPoint(player.transform.position);
        bool pressed = Mathf.Abs(feet.x)<=.65f && Mathf.Abs(feet.z)<=.61f && feet.y<=.14f;
        var center = transform.InverseTransformPoint(player.transform.TransformPoint(player.center));
        float dt = Time.deltaTime;
        float previous = elapsed;
        elapsed += dt;
        switch (phase)
        {
            case Phase.Ready:
                if (!pressed) break;
                phase = Phase.Warning;
                elapsed = 0;
                hit = false;
                Alert = this;
                sounds.Click(IsBoulder);
                warning.gameObject.SetActive(true);
                break;
            case Phase.Warning:
                if (elapsed < delay) break;
                phase = Phase.Flight;
                elapsed = 0;
                Projectile.localPosition = Position(0);
                Projectile.localRotation = Quaternion.identity;
                Projectile.gameObject.SetActive(true);
                if (!IsBoulder)
                {
                    ClearAlert();
                    sounds.Shoot();
                }
                break;
            case Phase.Flight:
                Advance(center, previous, dt);
                break;
            case Phase.Spent:
                if (IsBoulder && previous < BurstTime) Scatter();
                if (!pressed && elapsed >= ResetDelay) phase = Phase.Ready;
                break;
        }
        lastCenter = center;
        tread.localPosition = Vector3.MoveTowards(tread.localPosition, Ready ? Vector3.zero : Vector3.down*.055f, dt*.65f);
    }

    Vector3 Position(float t)
    {
        if (!IsBoulder) return Vector3.right*(wall-.29f-8*t);
        if (t < Fall) return new Vector3(0,BallRadius+10*(Fall*Fall-t*t),ChuteZ);
        float u = (t-Fall)/Roll;
        return new Vector3(0,BallRadius,ChuteZ-4.05f*u*(.55f+.45f*u));
    }

    void Advance(Vector3 center, float start, float dt)
    {
        float end = Mathf.Min(elapsed,flight);
        var from = Projectile.localPosition;
        var to = Position(end);
        Projectile.localPosition = to;
        // Work in the moving player's frame so fast bolts cannot tunnel between frames.
        var a = from-lastCenter;
        var b = to-Vector3.Lerp(lastCenter,center,(end-start)/dt);
        bool contact = false;
        if (IsBoulder)
        {
            Projectile.localRotation = Quaternion.Euler((to.z-ChuteZ)*Mathf.Rad2Deg/BallRadius,0,0);
            if (start < Fall && end >= Fall)
            {
                sounds.Drop();
                ClearAlert();
                // A long frame can contain both the fall and the first part of the roll.
                var floor = Position(Fall)-Vector3.Lerp(lastCenter,center,(Fall-start)/dt);
                contact = Touches(a,floor,BallRadius);
                a = floor;
            }
            contact |= Touches(a,b,BallRadius);
        }
        else
        {
            for (int lane=-1; lane<=1; lane++)
            {
                var port = WallArrows.Port(lane);
                contact |= Touches(a+port,b+port,.055f);
            }
        }
        if (end >= flight)
        {
            phase = Phase.Spent;
            elapsed = 0;
            warning.gameObject.SetActive(false);
            Projectile.gameObject.SetActive(false);
            if (IsBoulder)
            {
                sounds.Smash();
                Scatter();
            }
        }
        if (hit || !contact) return;
        hit = true;
        G.PlayerStatManager.Damage(damage);
    }

    // Minimum distance to a vertical capsule: test its cylindrical span and both caps.
    bool Touches(Vector3 a, Vector3 b, float size)
    {
        var scale = player.transform.lossyScale;
        float radius = player.radius*Mathf.Max(scale.x,scale.z);
        float half = Mathf.Max(0,player.height*scale.y*.5f-radius);
        float reach = radius+size;
        var v = b-a;
        var flat = new Vector3(v.x,0,v.z);
        var p = a+v*Mathf.Clamp01(-Vector3.Dot(a,flat)/Mathf.Max(flat.sqrMagnitude,1e-8f));
        p.y -= Mathf.Clamp(p.y,-half,half);
        if (p.sqrMagnitude <= reach*reach) return true;
        for (int side=-1; side<=1; side+=2)
        {
            var offset = a-Vector3.up*(side*half);
            var near = offset+v*Mathf.Clamp01(-Vector3.Dot(offset,v)/Mathf.Max(v.sqrMagnitude,1e-8f));
            if (near.sqrMagnitude <= reach*reach) return true;
        }
        return false;
    }

    void Scatter()
    {
        float u = elapsed/BurstTime;
        for (int i=0; i<chips.Length; i++)
        {
            var chip = chips[i];
            if (u >= 1) { chip.gameObject.SetActive(false); continue; }
            if (!chip.gameObject.activeSelf) chip.gameObject.SetActive(true);
            float x = Mathf.Cos(i*2.4f), z = Mathf.Sin(i*2.4f);
            float y = .4f*(1-u)+(1+i%3*.45f)*u*(1-u);
            chip.localPosition = Projectile.localPosition + new Vector3(x*u,y-BallRadius,z*u*.64f);
            chip.localRotation = Quaternion.Euler(460*u*x,i*23,380*u*z);
            chip.localScale = Vector3.one*((1-u)*(1.5f+i%4*.4f));
        }
    }
}
