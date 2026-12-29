using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// First-person prop. The grip is the pivot, and local -Z faces the player.
internal sealed class LanternModel : MonoBehaviour
{
    const int Black = 0x211a26, Iron = 0x403345, Brass = 0xad5c28, Gold = 0xffb749,
        Edge = 0xffdf80, Wine = 0x651335, Red = 0x982549;
    readonly List<Mesh> meshes = new();
    Camera view;
    Transform left, right;
    readonly Transform[] inlays = new Transform[PermanentUpgrades.MaxRank];
    float depth;
    MeshRenderer shaft;
    Mesh ribbon;
    const int Strips = 32;
    readonly Vector3[] corners = new Vector3[(Strips+1)*2];
    Material lightMaterial;

    public static LanternModel Dress(Transform camera, Material stone)
    {
        var prop = new GameObject("Witch's lantern");
        prop.transform.SetParent(camera, false);
        var model = prop.AddComponent<LanternModel>();
        model.view = camera.GetComponent<Camera>();
        model.depth = .16f / camera.lossyScale.z;
        model.Build(stone);
        model.BuildShaft();
        model.Pose(0, 0, 0);
        return model;
    }

    void Build(Material stone)
    {
        Transform Finish(CryptMesh mesh, string name)
        {
            var part = mesh.Finish(name, stone, meshes);
            part.gameObject.layer = LayerMask.NameToLayer("TransparentFX");
            part.shadowCastingMode = ShadowCastingMode.Off;
            part.receiveShadows = false;
            return part.transform;
        }

        var m = new CryptMesh(transform);
        m.Frame(Vector3.zero, Vector3.forward);

        // Folded velvet sleeve, gold thread and a stiff brocade cuff.
        for (int i = 0; i < 8; i++)
        {
            float x = -17 - i*4, y = -4 - i*2.25f, z = -5 - i*1.25f;
            m.Box(x,y,z,5,13+i,12+i,Wine,.74f);
            m.Box(x,y+4,z-4,5,4+i,5,Red,.69f);
            m.Box(x,y-4,z-5,5,3,4,0x460e29,.72f);
        }
        m.Box(-14,-2,-4,6,12,12,Wine,.86f);
        m.Box(-11,-2,-4,1.5f,12.4f,12.5f,Gold,.93f);
        m.Box(-16,-2,-4,1,12.4f,12.5f,Brass,.85f);
        for (int i = -2; i <= 2; i++)
        {
            float y = 2 - Mathf.Abs(i);
            m.Box(-20+i,-6+y,-12.2f,1,1,1,Gold,.95f);
            if (y > 0) m.Box(-20+i,-6-y,-12.2f,1,1,1,Gold,.95f);
        }
        m.Box(-13,-1,-10.2f,3,3,1,Brass,.9f);
        m.Box(-13,-1,-11,1.8f,1.8f,1,0xff6646,1);

        // Palm behind the bail. Fingers wrap forward and the thumb crosses them.
        m.Box(-9,0,-2,6,8,8,0xc95e4a,.82f);
        m.Box(-6,1,1,8,8,5,0xe88560,.9f);
        m.Box(0,0,0,13,1.7f,2,Black,.72f);
        m.Box(0,.6f,-1,13,.65f,.5f,Iron,.81f);
        for (int i = 0; i < 4; i++)
        {
            float x = -7 + 1.95f*i, h = i == 0 ? 3 : i == 3 ? 4 : 5;
            m.Box(x,h*.5f,0,2,h,5,0xf6a072,.91f);
            m.Box(x,.55f,-2,1.85f,4,2,0xec8762,.91f);
            m.Box(x,-1.4f,-2,1.85f,1.4f,2,0xffaf71,.96f);
        }
        m.Box(-7,-1.5f,-4,6,3,3,0xe87e58,.9f);
        m.Box(-5,-.55f,-4,4,2,3.2f,0xffab77,.96f);

        // Stepped crown, handle and the four dark mullions of the amber glass.
        foreach (int s in new[] {-1,1})
        {
            m.Box(s*6,-3,0,1.5f,6,2,Black,.7f);
            m.Box(s*6,-5.25f,0,2.5f,2.5f,3,Brass,.8f);
            m.Box(s*6,-5.25f,-1.6f,1.3f,1.3f,1,Edge,.97f);
            for (int b = -1; b <= 1; b += 2)
                m.Box(s*6.5f,-16,b*6.5f,1.7f,13,1.7f,Black,.76f);
        }
        m.Box(0,-6.5f,0,10,2,9,Iron,.74f);
        m.Box(0,-7.7f,0,13,1,12,Brass,.93f);
        m.Box(0,-9,0,16,2,16,Black,.75f);
        m.Box(0,-10.25f,0,15,1,15,Gold,.94f);
        m.Box(0,-16.5f,0,12,12,12,0xff7d11,1);
        m.Box(0,-16.5f,0,12.3f,9,12.3f,0xffc533,1);
        m.Box(0,-16.5f,0,12.5f,6,12.5f,0xffed86,1);
        for (int i = -4; i <= 4; i++)
        {
            float w = 1 + (4-Mathf.Abs(i))*1.5f;
            m.Box(0,-16.5f+i,-6.5f,w,1,.4f,0xfffee5,1);
            m.Box(6.5f,-16.5f+i,0,.4f,1,w,0xfffee5,1);
        }
        m.Box(0,-23,0,15,1.5f,15,Brass,.92f);
        m.Box(0,-24.5f,0,16,2,16,Black,.78f);
        m.Box(0,-26,0,13,1,13,Gold,.94f);
        m.Box(0,-27,0,10,1,10,Iron,.68f);
        Finish(m, "Lantern and sleeve");

        // One piece of turquoise glass is set into the crown for each permanent rank.
        for (int i = 0; i < inlays.Length; i++)
        {
            var gem = new CryptMesh(transform);
            gem.Frame(new Vector3((i - 1) * 4.35f, -9, -8.1f), Vector3.forward);
            for (int j = -2; j <= 2; j++)
            {
                float width = (3 - Mathf.Abs(j)) * .85f;
                gem.Box(0, j*.55f, 0, width+.5f, .57f, .48f, Brass, .89f);
                gem.Box(0, j*.55f, -.35f, width, .56f, .4f, j>0 ? 0x82fff7 : 0x15b4dd, 1);
            }
            gem.Box(0, 0, -.63f, .87f, .87f, .24f, 0xffffff, 1);
            inlays[i] = Finish(gem, "Lantern inlay " + (i + 1));
        }
        G.SaveManager.Upgrades.Purchased += RefreshInlays;
        RefreshInlays(UpgradeTrack.Lantern);

        // A stepped opening between the two shutters leaves a single bright diamond.
        Transform Shutter(int side)
        {
            var petal = new CryptMesh(transform);
            petal.Frame(Vector3.zero, Vector3.forward);
            for (int i = -3; i <= 3; i++)
            {
                float width = 2 + Mathf.Abs(i);
                petal.Box(side*(6-width*.5f),-16.5f+i*1.6f,-7,width,1.6f,1,Iron,.76f);
                petal.Box(side*(6.5f-width),-16.5f+i*1.6f,-7.6f,1,1.6f,.5f,Gold,.97f);
            }
            return Finish(petal, "Brass shutter");
        }
        left = Shutter(-1);
        right = Shutter(1);
    }

    void RefreshInlays(UpgradeTrack track)
    {
        if (track != UpgradeTrack.Lantern) return;
        int rank = G.SaveManager.Upgrades.Rank(track);
        for (int i = 0; i < inlays.Length; i++) inlays[i].gameObject.SetActive(i < rank);
    }

    public void Pose(float focus, float sway, float rise)
    {
        float span = 2 * depth * Mathf.Tan(view.fieldOfView * .5f * Mathf.Deg2Rad);
        float x = -.5f * view.aspect + .30f + .076f * focus + .012f * sway;
        transform.localPosition = new Vector3(span*x, span*(-.177f + .047f*focus + .007f*rise), depth);
        transform.localScale = Vector3.one * (span * (.0088f + .0006f * focus));
        transform.localRotation = Quaternion.Euler(6, -10 - 8*focus, 1.5f*sway);
        left.localScale = right.localScale = new Vector3(.38f + .62f*focus,1,1);
        left.localPosition = Vector3.left * (3.72f * (1-focus));
        right.localPosition = -left.localPosition;
    }

    // A soft ribbon connects the opening in the brass shutters to the actual sight
    // hit. The world-space geometry is depth-tested against pillars and the hand.
    void BuildShaft()
    {
        var ray = new GameObject("Focused light");
        ray.transform.SetParent(view.transform, false);
        ribbon = new Mesh { name = "Light cone" };
        ribbon.MarkDynamic();
        ribbon.vertices = corners;
        // Sample the falloff across the shaft. A single quad would distort a narrow
        // streak across its diagonal when one end is right next to the eye.
        var colors = new Color[corners.Length];
        var indices = new int[Strips*6];
        for(int i=0;i<=Strips;i++)
        {
            float d = 2f*i/Strips - 1;
            float a = .22f*Mathf.Exp(-5*d*d) + .27f*Mathf.Exp(-90*d*d);
            int v=i*2;
            colors[v]=colors[v+1]=new Color(1,1,1,a);
            if (i == Strips) break;
            int t=i*6;
            indices[t]=v; indices[t+1]=v+2; indices[t+2]=v+1;
            indices[t+3]=v+1; indices[t+4]=v+2; indices[t+5]=v+3;
        }
        ribbon.colors = colors;
        ribbon.triangles = indices;
        meshes.Add(ribbon);
        ray.AddComponent<MeshFilter>().sharedMesh = ribbon;
        shaft = ray.AddComponent<MeshRenderer>();
        shaft.shadowCastingMode = ShadowCastingMode.Off;
        shaft.receiveShadows = false;
        shaft.enabled = false;
        lightMaterial = new Material(Shader.Find("Sprites/Default"));
        shaft.sharedMaterial = lightMaterial;
    }

    public void Shine(float charge, float range)
    {
        shaft.enabled = charge > .02f && range > .25f;
        if (!shaft.enabled) return;
        var camera = view.transform;
        Vector3 start = camera.InverseTransformPoint(transform.TransformPoint(0,-16.5f,0));
        Vector3 end = Vector3.forward * (range / camera.lossyScale.z);
        var side = Vector3.Cross(Vector3.forward,start).normalized;
        for (int i=0;i<=Strips;i++)
        {
            Vector3 offset = side * (2f*i/Strips - 1);
            corners[2*i] = start + offset * (.053f * start.z);
            corners[2*i+1] = end + offset * (.083f * end.z);
        }
        ribbon.vertices = corners;
        ribbon.RecalculateBounds();
        lightMaterial.color = new Color(1,.83f,.4f,charge);
    }

    void OnDestroy()
    {
        if (G.SaveManager) G.SaveManager.Upgrades.Purchased -= RefreshInlays;
        if (shaft) Destroy(shaft.gameObject);
        if (lightMaterial) Destroy(lightMaterial);
        foreach (var mesh in meshes) Destroy(mesh);
    }
}
