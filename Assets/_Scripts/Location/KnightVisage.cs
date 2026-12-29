using System.Collections.Generic;
using UnityEngine;

// Armour follows the original spirit, including its capture animation.
// Model coordinates below are in 4 cm voxels, facing local +Z.
[DefaultExecutionOrder(120)] // Animate after EnemyAuraTrap moves the root.
public sealed class KnightVisage : MonoBehaviour
{
    const float Unit = .04f;
    const int Iron = 0x37324d, Ink = 0x151325, Steel = 0x696784, Rim = 0xb1bdd7,
        Gold = 0xf0b955, Bronze = 0x97572e, Velvet = 0x752049, Wine = 0x390f2d,
        Amethyst = 0xad5bff, Flame = 0xf6dfff;

    EnemyAuraTrap spirit;
    Transform body, shield, leftBoot, rightBoot, blade;
    Vector3 lastPosition;
    float stride, motion, guard;

    public static void Dress(EnemyAuraTrap knight, Material stone, Material glow, List<Mesh> meshes)
    {
        foreach (var old in knight.GetComponentsInChildren<MeshRenderer>(true))
            old.enabled = false;

        // The original interaction volume ends below the new visor.
        if (knight.TryGetComponent(out BoxCollider target) && target.isTrigger)
        {
            target.center = Vector3.up * .975f;
            target.size = new Vector3(1.04f, 1.95f, .72f);
        }
        var canvas = knight.GetComponentInChildren<Canvas>(true);
        if (canvas) canvas.transform.localPosition = Vector3.up * 2.24f;

        var model = new GameObject("Knight armour");
        model.transform.SetParent(knight.transform, false);
        model.transform.localScale = Vector3.one * Unit;
        var rig = model.AddComponent<KnightVisage>();
        rig.spirit = knight;
        rig.lastPosition = knight.transform.position;
        rig.Build(stone, glow, meshes);
    }

    void Build(Material stone, Material glow, List<Mesh> meshes)
    {
        // Pivot on the hips. Each boot and the two weapons are rigid moving parts.
        CryptMesh Part(Transform parent, string name, Vector3 pivot, out Transform node)
        {
            node = new GameObject(name).transform;
            node.SetParent(parent, false);
            node.localPosition = pivot;
            var part = new CryptMesh(node);
            part.Frame(-pivot, Vector3.forward);
            return part;
        }

        var hips = Vector3.up * 18;
        var m = Part(transform, "Cuirass", hips, out body);
        var light = new CryptMesh(body);
        light.Frame(-hips, Vector3.forward);

        // Ragged mantle and split tabard, kept well clear of the stone floor.
        m.Box(0, 23, -5, 18, 22, 2, Wine);
        m.Box(0, 15, -7, 20, 12, 2, Velvet, .28f);
        for (int i = -3; i <= 3; i++)
        {
            float h = 3 + (i*i + 2) % 5;
            m.Box(3*i, 10-h/2, -7, 3, h, 1, i%2 == 0 ? Wine : Velvet, .24f);
        }
        m.Box(0, 22, 0, 13, 10, 9, Iron);
        m.Box(0, 17, 5, 8, 11, 1, Velvet, .34f);
        m.Box(0, 12, 5.55f, 8, 1, .5f, Gold, .5f);
        m.Box(0, 23, 0, 15, 2, 11, Bronze, .26f);
        m.Box(0, 23, 6, 4, 3, 1, Gold, .68f);
        m.Box(0, 23, 6.7f, 2, 1, .6f, Ink);

        // Layered breastplate, gorget and the clasp of the mantle.
        for (int i = 0; i < 3; i++)
        {
            m.Box(0, 25.5f+i*3, 0, 13+2*i, 3, 10+i, Steel, .21f);
            m.Box(0, 24.5f+i*3, 5.4f+.5f*i, 13+2*i, 1, 1, Iron, .3f);
        }
        m.Box(0, 34, 0, 17, 3, 12, Velvet, .35f);
        m.Box(0, 35.5f, -1, 15, 2, 11, Wine);
        m.Box(0, 31, 6.75f, 2, 7, 1, Bronze, .42f);
        m.Box(0, 33, 7, 6, 2, 1, Gold, .56f);
        m.Box(0, 33, 7.7f, 2, 2, 1, Flame, 1);

        // Hollow helm with an illuminated slit and stepped, swept-back wings.
        m.Box(0, 41, 0, 13, 11, 11, Iron, .22f);
        m.Box(0, 46.5f, 0, 11, 2, 9, Steel, .36f);
        m.Box(0, 42, 5.5f, 12, 4, 2, Ink);
        m.Box(0, 44.5f, 5.5f, 14, 2, 3, Steel, .35f);
        m.Box(0, 43.75f, 7, 14, .75f, 1, Gold, .62f);
        m.Box(0, 44, 7.5f, 2, 8, 1, Bronze, .55f);
        m.Box(0, 44.5f, 8.1f, 1, 7, .5f, Gold, .65f);
        m.Box(0, 38.5f, 6, 10, 4, 2, Steel, .29f);
        m.Box(0, 36.5f, 5.5f, 8, 1, 2, Iron);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Box(s*3.2f, 42, 6.7f, 4.4f, 2, .6f, Amethyst, 1);
            m.Box(s*2.8f, 42, 7.1f, 3, 1.15f, .5f, Flame, 1);
            light.Halo(light.Point(s*3, 42, 8), .23f, 0x9650ff);
            for (int j = 0; j < 2; j++)
                m.Box(s*(1+j*2), 38.5f, 7.1f, 1, 3-j, .5f, Ink);
            m.Box(s*6, 39.5f, 4, 2, 6, 4, Steel, .3f);
            m.Box(s*6, 40, 6.25f, 1, 5, 1, Rim, .43f);
            m.Box(s*7, 43, 0, 2, 5, 6, Bronze, .45f);
            for (int j = 0; j < 3; j++)
            {
                m.Box(s*(8+j), 45+j*2, -j, 2, 4, 4, Gold, .58f);
                m.Box(s*(8+j), 46.5f+j*2, -j, 2, 1, 4.1f, 0xffe6a7, .6f);
            }

            // Ridged pauldrons and arms.
            m.Box(s*10, 28, 0, 5, 10, 7, Iron, .23f);
            m.Box(s*10, 32, 0, 7, 5, 11, Steel, .3f);
            m.Box(s*10, 35, 0, 5, 1, 9, Rim, .47f);
            m.Box(s*10, 30, 0, 8, 1, 12, Gold, .54f);
            m.Box(s*10, 32, 6, 2, 2, 1, Bronze, .52f);
            m.Box(s*10, 26, 3, 5, 4, 8, Steel, .23f);

            var boot = Part(transform, "Sabatons", hips + Vector3.right * (s*4), out var foot);
            if (s < 0) leftBoot = foot;
            else rightBoot = foot;
            boot.Box(s*4, 11, 0, 5, 15, 6, Ink);
            boot.Box(s*4, 8, 0, 6, 8, 7, Iron, .28f);
            boot.Box(s*4, 10, 3, 5, 4, 3, Steel, .35f);
            boot.Box(s*4, 6, 4, 2, 4, 1, Rim, .32f);
            boot.Box(s*4, 2, 1, 6, 4, 10, Iron, .31f);
            boot.Box(s*4, 3, 5, 6, 2, 3, Steel, .28f);
            boot.Box(s*4, 1, 6, 6, 1, 1, Bronze, .48f);
            boot.Finish("Greave", stone, meshes);
        }
        m.Finish("Helm and mantle", stone, meshes);
        light.Finish("Visor fire", glow, meshes);

        var sword = Part(body, "Sword hand", new Vector3(10, 4, 8), out blade);
        sword.Box(10, 6, 6, 5, 2, 5, Bronze, .4f);
        sword.Box(10, 4, 7, 4, 3, 4, Iron);
        sword.Box(10, 4, 8, 2, 10, 2, Wine);
        sword.Box(10, 9, 8, 3, 2, 3, Gold, .56f);
        sword.Box(10, 0, 8, 10, 2, 3, Gold, .61f);
        sword.Box(10, 0, 10, 2, 2, 1, Amethyst, 1);
        sword.Box(10, -7, 8, 4, 12, 1, Steel, .35f);
        sword.Box(10, -14, 8, 2, 2, 1, Rim, .46f);
        sword.Box(10, -7, 8.6f, 1, 12, .5f, Rim, .62f);
        sword.Finish("Oathkeeper", stone, meshes);

        var crest = Part(body, "Shield arm", new Vector3(-10, 4, 10), out shield);
        crest.Box(-10, 6, 6, 5, 3, 5, Bronze, .4f);
        crest.Box(-10, 4, 7, 4, 4, 4, Iron);
        // A gold-edged heater shield bearing the same diamond as the mechanism.
        for (int row = 0; row < 10; row++)
        {
            int width = row == 0 ? 10 : 14 - Mathf.Max(0, row - 5)*3;
            int y = 12 - row*2;
            crest.Box(-10, y, 10, width, 2, 3, Gold, .58f);
            if (width > 2 && row > 0)
                crest.Box(-10, y, 11.5f, width-2, 2, 1, row < 3 ? Iron : Ink, .25f);
        }
        for (int i = -3; i <= 3; i++)
        {
            int x = 3 - Mathf.Abs(i);
            crest.Box(-10+x, 4+i*1.6f, 12.5f, 1.6f, 1.6f, 1, Gold, .83f);
            if (x != 0) crest.Box(-10-x, 4+i*1.6f, 12.5f, 1.6f, 1.6f, 1, Gold, .83f);
        }
        crest.Box(-10, 4, 12.5f, 2, 3, 1, Amethyst, 1);
        crest.Finish("Weight sigil", stone, meshes);
    }

    void LateUpdate()
    {
        if (!G.CanPlay || spirit.Captured) return;
        float dt = Time.deltaTime;
        var position = spirit.transform.position;
        float travel = Vector3.Distance(lastPosition, position);
        lastPosition = position;
        stride += travel * 7;
        motion = Mathf.MoveTowards(motion, travel > dt * .1f ? 1 : 0, dt * 8);
        float raise = spirit.Stunned || spirit.Retreating ? 1 :
            Mathf.Max(spirit.FocusProgress, spirit.Lit ? .25f : 0);
        guard = Mathf.MoveTowards(guard, raise, dt * 4);
        float step = motion * Mathf.Sin(stride);
        leftBoot.localRotation = Quaternion.Euler(19 * step, 0, 0);
        rightBoot.localRotation = Quaternion.Euler(-19 * step, 0, 0);
        body.localPosition = Vector3.up * (18 + .75f * Mathf.Abs(step) - guard);
        body.localRotation = Quaternion.Euler(-6 * guard, 0, 2 * step);
        shield.localPosition = new Vector3(-10 + 4*guard, 4 + 8*guard, 10 + guard);
        shield.localRotation = Quaternion.Euler(0, -10 + 10*guard, -9 * guard);
        blade.localRotation = Quaternion.Euler(-12 - 11 * step - 26 * spirit.AttackProgress, 0, 6);
    }
}
