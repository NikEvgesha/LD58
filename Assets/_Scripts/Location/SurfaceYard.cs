using System.Collections.Generic;
using UnityEngine;

// A single persistent courtyard. Only its colliders and residents on the active side
// of the cave should ever participate in physics or player interaction.
internal sealed class SurfaceYard : MonoBehaviour
{
    internal static readonly Vector3 Front = new(4.08f, 0, 4.52f);
    internal static readonly Vector3 Inward = new Vector3(.736f, 0, .677f).normalized;
    internal static readonly Vector3 Ranger = new(-4.19f, 0, 5.48f);
    internal static readonly Vector3 Surveyor = new(-2.37f, 0, 5.62f);
    internal static readonly Vector3 Fire = new(-3.1f, 0, 4.62f);
    internal float ArrivalPitch { get; private set; } = -4.5f;

    readonly List<Mesh> meshes = new();
    Transform spawn;
    Material moonlit;
    ResultUI lobby;
    float until;
    string line;
    int saved;
    bool rangerSpoke, surveyorSpoke;

    internal void Build(Material stone, Material glow, ResultUI shop)
    {
        lobby = shop;
        spawn = new GameObject("Courtyard arrival").transform;
        spawn.SetParent(transform, false);
        spawn.tag = "SpawnPoint";
        spawn.position = new Vector3(0, .055f, -2.05f);
        moonlit = new Material(stone);
        moonlit.SetFloat("_Outside", 1);
        moonlit.SetVector("_Campfire", Fire + .75f * Vector3.up);
        moonlit.SetVector("_ShopLamp", Front - 1.76f * Vector3.Cross(Vector3.up, Inward)
            - .16f * Inward + 1.115f * Vector3.up);
        var architecture = new CryptArchitecture(transform, 1, new System.Random(58), null);
        architecture.Courtyard(moonlit, meshes);
        architecture.SurfaceCave(moonlit, meshes);
        architecture.SurfaceShop(Front, Inward, moonlit, meshes);
        architecture.SurfacePeople(Front, Inward, moonlit, meshes);
        architecture.Finish(glow, meshes);
    }

    internal void AtCounter(bool defeated, int reward)
    {
        ArrivalPitch = 2f;
        spawn.SetPositionAndRotation(Front - Inward * 2.5f + Vector3.up * .055f, Quaternion.LookRotation(Inward));
        saved = reward;
        line = defeated ? "Surface/Rescue" : null;
        until = Time.time + 3.2f;
    }

    void Update()
    {
        if (!G.CanPlay || !G.PlayerStatManager) return;
        var feet = G.PlayerStatManager.transform.position;
        if (Mathf.Abs(feet.x) < 1.52f && feet.z >= 10.72f) G.Game.EnterCave();
    }

    internal string Interact(Vector3 eye, Vector3 forward)
    {
        var p = new Vector3(eye.x, 0, eye.z);
        var offset = Front - p;
        float gap = Vector3.Dot(offset, Inward);
        bool use = G.Input.Interaction.triggered;
        string key = null;
        if (gap > .2f && gap < 2.85f && Mathf.Abs(Vector3.Dot(offset, Vector3.Cross(Vector3.up, Inward))) < 2.12f
            && Vector3.Dot(forward, Inward) > .38f)
        {
            if (use)
            {
                line = null;
                lobby.OpenShop();
                return null;
            }
            key = "Surface/Trade";
        }
        else if (p.z > 7.2f && Mathf.Abs(p.x) < 2 && forward.z > .2f)
            key = "Surface/First";
        else
        {
            float Facing(Vector3 feet)
            {
                var delta = feet + Vector3.up * 1.25f - eye;
                return delta.sqrMagnitude < 3.15f * 3.15f ? Vector3.Dot(delta.normalized, forward) : 0;
            }
            float a = Facing(Ranger), b = Facing(Surveyor);
            if (Mathf.Max(a,b) > .68f)
            {
                bool ranger = a > b;
                key = ranger ? "Surface/Ash" : "Surface/Rowan";
                if (use)
                {
                    line = ranger ? (rangerSpoke ? "Surface/Watch" : "Surface/Maps")
                                  : (surveyorSpoke ? "Surface/Fire" : "Surface/Scales");
                    if (ranger) rangerSpoke = !rangerSpoke;
                    else surveyorSpoke = !surveyorSpoke;
                    until = Time.time + 4;
                }
            }
        }
        bool message = line != null && Time.time < until &&
            (line == "Surface/Rescue" ? key != "Surface/First" : key == "Surface/Ash" || key == "Surface/Rowan");
        if (message) key = line;
        if (key == null) return null;
        var text = G.LocalizationManager.LocalizationData.GetTranslation(key);
        return key == "Surface/Rescue" ? string.Format(text, saved) : text;
    }

    void OnDestroy()
    {
        foreach (var mesh in meshes) Destroy(mesh);
        Destroy(moonlit);
    }
}
