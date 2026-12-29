using UnityEngine;
using UnityEngine.InputSystem;

// After the player camera turns and before the guardians act. The hand's cosmetic sway
// must never make a stationary target fall out of the light.
[DefaultExecutionOrder(90)]
internal sealed class LanternFocus : MonoBehaviour
{
    const float Reach = 7f;
    public static bool Held { get; private set; }
    public float Strength { get; private set; }
    public float Range { get; private set; } = Reach;
    readonly RaycastHit[] hits = new RaycastHit[24];
    LanternHud hud;
    int interactable;
    bool waitForRelease;

    void Awake()
    {
        hud = gameObject.AddComponent<LanternHud>();
        interactable = LayerMask.GetMask("Interactable");
    }

    void OnDisable() => Held = false;

    void LateUpdate()
    {
        bool pressed = Mouse.current != null && Mouse.current.leftButton.isPressed;
        if (!pressed || !G.CanPlay) waitForRelease = pressed;
        Held = pressed && !waitForRelease && !G.Game.IsSurface;
        Strength = Mathf.MoveTowards(Strength, Held ? 1 : 0, Time.deltaTime * 6);
        if (!G.CanPlay || !G.PlayerStatManager)
        {
            hud.Show(null, -1, false, Color.white);
            return;
        }

        var eye = transform.position;
        var direction = transform.forward;
        if (G.Game.IsSurface)
        {
            hud.Show(G.Game.Yard.Interact(eye, direction), -1, false, Color.white);
            return;
        }
        var hall = HallOfScales.Active;
        var target = Sight(eye, direction);
        string hint = null;
        float progress = -1;
        Color tint = CryptMesh.ColorOf(0xffc45a);
        if (target && target.TryGetComponent(out EnemyAuraTrap spirit) && !spirit.Captured)
        {
            spirit.Illuminate(Held);
            if (spirit.Stunned || spirit.Retreating)
            {
                if (hall && hall.Knight == spirit && !hall.Open) hint = "Lantern/Turn";
                else if (!spirit.CanCapture) hint = "Lantern/Stunned";
            }
            else
            {
                hint = hall && hall.Knight == spirit && !hall.Open ? "Lantern/Push" : "Lantern/Focus";
                progress = spirit.FocusProgress;
            }
        }
        else if (hall && !hall.Open && target && target == hall.Crystal)
        {
            if (hall.Exposed)
            {
                if (Held) hall.Charge();
                progress = hall.Progress;
                tint = CryptMesh.ColorOf(0x6afff4);
                hint = "Lantern/Charge";
            }
            else hint = "Lantern/Locked";
        }
        else if (hall && !hall.Open && target && target == hall.Handle && !hall.Latched)
        {
            bool near = (eye - hall.Handle.bounds.center).sqrMagnitude < 2.6f * 2.6f;
            hint = near ? "Lantern/Chain" : "Lantern/Spare";
            if (near && G.Input && G.Input.Interaction.triggered) hall.Pull();
        }
        if (hall && hall.InRoom(eye))
        {
            if (hall.Celebrate) hint = "Lantern/Open";
            else if (hint == null && !hall.Open)
            {
                if (hall.Exposed) hint = "Lantern/Turn";
                else if (!hall.Knight || hall.Knight.Captured) hint = "Lantern/Spare";
            }
        }
        var alarm = PressureTrap.Alert;
        if (alarm && (alarm.transform.position-eye).sqrMagnitude < 13)
        {
            hint = alarm.IsBoulder ? "Traps/Boulder" : "Traps/Arrows";
            progress = alarm.Progress;
            tint = CryptMesh.ColorOf(0xff632e);
        }
        string text = hint != null && G.LocalizationManager ? G.LocalizationManager.LocalizationData.GetTranslation(hint) : null;
        hud.Show(text, progress, Held, tint);
    }

    Collider Sight(Vector3 eye, Vector3 direction)
    {
        // Ignore the larger proximity triggers on the very same layer as the ghosts.
        int count = Physics.SphereCastNonAlloc(eye, .13f, direction, hits, Reach, interactable,
            QueryTriggerInteraction.Collide);
        float distance = Physics.Raycast(eye, direction, out var wall, Reach, 1, QueryTriggerInteraction.Ignore)
            ? wall.distance : Reach;
        Collider nearest = null;
        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            if (!(hit.collider is BoxCollider) || hit.distance >= distance) continue;
            if (Physics.Linecast(eye, hit.point, 1, QueryTriggerInteraction.Ignore)) continue;
            nearest = hit.collider;
            distance = hit.distance;
        }
        Range = distance;
        return nearest;
    }
}
