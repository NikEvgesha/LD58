using UnityEngine;
using UnityEngine.UI;

// Kept under Equipment so the bag, pause menu and results all hide it together.
[RequireComponent(typeof(Camera))]
internal sealed class LanternHud : MonoBehaviour
{
    Camera view;
    RectTransform root, dial;
    Image plaque, fill, warning;
    CryptArt art;
    Text label;

    void Start()
    {
        view = GetComponent<Camera>();
        var ui = FindFirstObjectByType<CryptUI>();
        if (!ui || !ui.Tools) return;
        art = ui.Art;
        root = ui.Stretch(ui.Tools, "Lantern");
        dial = ui.Node(root, "Focus", 0, 0, 78, 78);
        ui.Pic(dial, ui.Art.FocusDial(false), 0, 0, 78, 78);
        fill = ui.Pic(dial, ui.Art.FocusDial(true), 0, 0, 78, 78);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Radial360;
        fill.fillOrigin = (int)Image.Origin360.Top;
        fill.fillClockwise = true;

        // Usually just above the belt. Make room for the pickup card when it is visible.
        plaque = ui.Pic(root, null, 0, 186, 680, 64, "Light hint");
        plaque.rectTransform.anchorMin = plaque.rectTransform.anchorMax = new Vector2(.5f, 0);
        label = ui.Label(plaque.transform, "", 0, 1, 606, 48, 29);
        warning = ui.Pic(root, ui.Art.ThreatArrow(), 0, 0, 62, 46);
        root.gameObject.SetActive(false);
    }

    public void Show(string hint, float progress, bool focused, Color color)
    {
        if (!root) return;
        bool show = G.CanPlay && isActiveAndEnabled;
        if (root.gameObject.activeSelf != show) root.gameObject.SetActive(show);
        if (!show) return;

        bool hasText = !string.IsNullOrEmpty(hint);
        if (hasText) plaque.rectTransform.anchoredPosition = new Vector2(0, CollectableItem.Focused ? 324 : 186);
        if (plaque.gameObject.activeSelf != hasText) plaque.gameObject.SetActive(hasText);
        if (hasText && label.text != hint)
        {
            label.text = hint;
            // Reuse a few widths so both short and translated instructions fit the same frame.
            int width = Mathf.Clamp(Mathf.CeilToInt((label.preferredWidth + 80) / 96), 3, 9) * 96;
            plaque.sprite = art.FocusHint(width/2);
            plaque.rectTransform.sizeDelta = new Vector2(width, 64);
            label.rectTransform.sizeDelta = new Vector2(width-72, 48);
        }
        bool hasMeter = progress >= 0;
        if (dial.gameObject.activeSelf != hasMeter) dial.gameObject.SetActive(hasMeter);
        if (hasMeter)
        {
            dial.localScale = focused ? Vector3.one : Vector3.one * .8f;
            fill.color = color;
            fill.fillAmount = Mathf.Clamp01(progress);
        }
        UpdateWarning(EnemyAuraTrap.Threat);
    }

    void UpdateWarning(EnemyAuraTrap threat)
    {
        if (!threat || threat.AttackProgress <= 0)
        {
            warning.enabled = false;
            return;
        }
        var source = threat.transform.position + Vector3.up;
        var viewport = view.WorldToViewportPoint(source);
        bool behind = viewport.z <= 0;
        warning.enabled = behind || viewport.x < 0 || viewport.x > 1 || viewport.y < 0 || viewport.y > 1;
        if (!warning.enabled) return;

        // Project onto the horizontal plane for sources behind the camera.
        // Perspective projection would otherwise suggest the opposite turn.
        Vector3 local = transform.InverseTransformDirection(source - transform.position);
        Vector2 direction = behind ? new Vector2(local.x, local.z) : new Vector2(local.x, local.y);
        if (direction.sqrMagnitude < .001f) direction = Vector2.down;
        float urgency = Mathf.Clamp01(threat.AttackProgress);
        float radius = Mathf.Clamp(root.rect.height * .5f - 388, 92, 150);
        warning.rectTransform.anchoredPosition = direction.normalized * Mathf.Lerp(radius, 82, urgency);
        warning.rectTransform.localRotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.up, direction));
        warning.color = Color.Lerp(CryptArt.Tint(0xffd987), CryptArt.Tint(0xff4947), urgency);
    }

    void OnDisable()
    {
        if (root) root.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (root) Destroy(root.gameObject);
    }
}

internal sealed partial class CryptArt
{
    public Sprite FocusDial(bool charged) => Get(charged ? "Focus charge" : "Focus ring", 39, 39, () =>
    {
        for (int y = -17; y <= 17; y++)
        for (int x = -17; x <= 17; x++)
        {
            int r = x*x + y*y;
            if (r < 144 || r > 289) continue;
            bool band = r >= 169 && r <= 240;
            if (!charged) Dot(19+x, 19+y, band ? Steel : Ink, 196);
            else if (band) Dot(19+x, 19+y, r < 204 ? 0xffffff : 0xcccccc);
        }
        if (charged) return;
        Gem(19, 19, 1, Shine);
        for (int s = -1; s <= 1; s += 2)
        {
            Gem(19+s*16, 19, 1, Light);
            Gem(19, 19+s*16, 1, Light);
        }
    });

    public Sprite FocusHint(int width) => Get("Light hint " + width, width, 32, () =>
    {
        Plate(12, 0x242135, 0x100e1b);
        Bevel(1, 11, Gold, Bronze);
        Bevel(3, 10, Iron, Steel);
        Gem(11, 16, 3, Gold);
        Gem(w-12, 16, 3, Gold);
    });

    public Sprite ThreatArrow() => Get("Warning chevron", 31, 23, () =>
    {
        for (int x = -15; x <= 15; x++)
        {
            int y = Mathf.Abs(x)*2/3;
            Box(15+x, y, 1, 12, Ink);
            Box(15+x, y+1, 1, 5, 0xffffff);
            Box(15+x, y+8, 1, 2, 0xd9d9d9);
        }
    });
}
