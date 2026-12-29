using System.Collections.Generic;
using UnityEngine;

internal static class WallArrows
{
    const int Recess = 0x100e1b, Iron = 0x38354b, Slate = 0x635968, Bone = 0xd5b385;
    const int Bronze = 0xa76436, Brass = 0xf4bb56, Cinder = 0xe4431b, Fire = 0xffaf32;

    // The centre bolt flies just above the others. All three muzzles share one wall mesh.
    internal static Vector3 Port(int lane) => new(0, lane == 0 ? .84f : .65f, lane * .49f);

    internal static void Mount(Transform root, float radius, Material stone, List<Mesh> meshes)
    {
        var m = new CryptMesh(root);
        var wall = Vector3.right * radius;
        m.Frame(wall, Vector3.right);
        m.Box(0, .86f, -.084f, 1.93f, .99f, .10f, Recess);
        m.Box(0, .86f, -.133f, 1.83f, .91f, .045f, Iron, .19f);
        m.Box(0, .39f, -.144f, 1.98f, .07f, .09f, Bronze, .44f);
        m.Box(0, .43f, -.175f, 1.90f, .022f, .05f, Brass, .64f);

        // These stepped red slits wrap onto the outer faces, visible along the passage.
        for (int s = -1; s <= 1; s += 2)
        {
            m.Box(s*.86f, .91f, -.16f, .13f, 1.12f, .14f, Slate, .31f);
            m.Box(s*.86f, .91f, -.21f, .074f, .96f, .078f, Bronze, .52f);
            for (int i = 0; i < 3; i++)
            {
                float y = .61f + i*.27f;
                m.Box(s*.87f, y, -.18f, .16f, .12f, .16f, Recess);
                m.Box(s*.87f, y, -.19f, .17f, .058f, .164f, Cinder, 1);
                m.Box(s*.87f, y, -.274f, .066f, .034f, .012f, Fire, 1);
            }
        }

        for (int lane = -1; lane <= 1; lane++)
        {
            m.Frame(wall + Port(lane), Vector3.right);
            // The pointed niche frames a horned death mask. Its mouth is the arrow slot.
            m.Box(0, .25f, -.16f, .46f, .89f, .05f, Recess);
            for (int i = 0; i < 5; i++)
            {
                float w = .47f - i*.09f;
                m.Box(0, .55f+i*.066f, -.145f, w, .068f, .12f, Bronze, .55f);
                if (i < 4)
                    m.Box(0, .55f+i*.066f, -.20f, w-.073f, .066f, .018f, Iron, .36f);
            }
            m.Box(0, .55f, -.216f, .037f, .22f, .028f, Brass, .72f);
            m.Box(0, .55f, -.22f, .097f, .094f, .032f, Bronze, .65f);
            m.Box(0, .55f, -.238f, .057f, .054f, .02f, Cinder, 1);

            m.Box(0, .186f, -.203f, .394f, .354f, .075f, Slate, .43f);
            m.Box(0, .369f, -.211f, .314f, .085f, .082f, Bone, .46f);
            m.Box(0, -.049f, -.214f, .306f, .22f, .084f, Bone, .49f);
            m.Box(0, 0, -.25f, .228f, .202f, .045f, Bronze, .59f);
            m.Box(0, 0, -.271f, .166f, .145f, .026f, Recess);
            m.Box(0, .178f, -.25f, .066f, .18f, .074f, Bone, .55f);
            m.Box(0, .128f, -.29f, .039f, .065f, .015f, Recess);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Box(s*.183f, .398f, -.208f, .065f, .19f, .079f, Bronze, .56f);
                m.Box(s*.205f, .52f, -.212f, .042f, .084f, .060f, Brass, .7f);
                m.Box(s*.117f, .238f, -.251f, .14f, .136f, .041f, Recess);
                m.Box(s*.12f, .232f, -.274f, .101f, .056f, .018f, Cinder, 1);
                m.Box(s*.107f, .227f, -.285f, .048f, .03f, .012f, 0xffe273, 1);
                m.Box(s*.137f, .323f, -.25f, .137f, .063f, .065f, Bone, .56f);
                m.Box(s*.065f, .292f, -.262f, .08f, .053f, .049f, Bone, .55f);
                m.Box(s*.152f, .103f, -.238f, .097f, .09f, .071f, Bone, .48f);
                m.Box(s*.095f, .048f, -.279f, .042f, .093f, .039f, 0xffd899, .64f);
            }
        }
        m.Finish("The three mouths", stone, meshes);
    }

    // The transform's local X is the leading point for all three arrows, moving toward -X.
    internal static Transform Volley(Transform root, Material stone, List<Mesh> meshes)
    {
        var m = new CryptMesh(root);
        for (int lane = -1; lane <= 1; lane++)
        {
            m.Frame(Port(lane), Vector3.forward);
            m.Box(.465f, 0, 0, .73f, .036f, .036f, Bronze, .69f);
            m.Box(.455f, .017f, 0, .57f, .009f, .024f, Brass, .93f);
            for (int i = 0; i < 4; i++)
            {
                float x = .02f + .04f*i;
                float span = .035f + .032f*i;
                m.Box(x, 0, 0, .04f, span, span, Slate, .58f);
                m.Box(x, 0, 0, .04f, span+.008f, .022f, 0xffdf90, 1);
                m.Box(x, 0, 0, .04f, .022f, span+.008f, Fire, 1);
            }
            m.Box(.183f, 0, 0, .046f, .071f, .071f, Brass, .84f);
            m.Box(.225f, 0, 0, .029f, .051f, .051f, Recess);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Box(.702f, .028f*s, 0, .155f, .042f, .016f, Cinder, .96f);
                m.Box(.779f, .056f*s, 0, .127f, .035f, .016f, Fire, 1);
                m.Box(.714f, 0, .036f*s, .135f, .016f, .048f, Cinder, .97f);
                m.Box(.792f, 0, .058f*s, .094f, .016f, .024f, Fire, 1);
            }
            m.Box(.83f, 0, 0, .036f, .044f, .044f, 0xffe790, 1);
            m.Box(.959f, 0, 0, .222f, .012f, .012f, Cinder, .92f);
            m.Box(1.14f, 0, 0, .066f, .009f, .009f, Fire, .84f);
        }
        return m.Finish("Ember bolts", stone, meshes).transform;
    }
}
