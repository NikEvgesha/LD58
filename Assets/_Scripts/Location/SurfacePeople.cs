using System.Collections.Generic;
using UnityEngine;

internal sealed partial class CryptArchitecture
{
    public void SurfacePeople(Vector3 front, Vector3 inward, Material stone, List<Mesh> meshes)
    {
        void Person(string name, Vector3 feet, Vector3 facing, global::SurfacePeople.Role role)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(feet, Quaternion.LookRotation(-facing));
            if (role != global::SurfacePeople.Role.Merchant)
            {
                var collider = go.AddComponent<BoxCollider>();
                collider.center = new Vector3(0, .84f, -.035f);
                collider.size = new Vector3(.77f, 1.68f, .96f);
            }
            var figure = go.AddComponent<global::SurfacePeople>();
            figure.Build(role, stone, meshes);
            foreach (var renderer in go.GetComponentsInChildren<MeshRenderer>())
                bays.Add((renderer, feet));
        }

        Person("Keeper of the bell", front + inward * .86f, -inward, global::SurfacePeople.Role.Merchant);
        Person("Ash the pathfinder", SurfaceYard.Ranger, new Vector3(.89f, 0, -.55f), global::SurfacePeople.Role.Ranger);
        Person("Rowan the surveyor", SurfaceYard.Surveyor, new Vector3(-.26f, 0, -1), global::SurfacePeople.Role.Surveyor);
    }
}

// Each figure faces local -Z. The head turns independently of the shoulders,
// so the merchant can greet a visitor without sliding her hands off the counter.
internal sealed class SurfacePeople : MonoBehaviour
{
    internal enum Role { Merchant, Ranger, Surveyor }
    const int Cream = 0xffe2b8, Gold = 0xffb72e, Leather = 0x6d3520, Strap = 0x41202a,
        Boot = 0x381f28, Buckskin = 0xa35425, Ruby = 0xb22141, Wine = 0x721636,
        Skin = 0xffae79, Shade = 0xc76544, Ink = 0x221522;
    Role role;
    Transform head, chart;
    float phase;

    internal void Build(Role person, Material stone, List<Mesh> meshes)
    {
        role = person;
        phase = (int)role * 2.15f;
        var puppet = new GameObject("Travel clothes").transform;
        puppet.SetParent(transform, false);
        puppet.localScale = Vector3.one * .04f;
        var clothes = new CryptMesh(puppet);
        clothes.Frame(Vector3.zero, Vector3.forward);
        if (role == Role.Merchant) Keeper(clothes);
        else
        {
            Traveller(clothes, role == Role.Surveyor);
            chart = new GameObject("Parchment").transform;
            chart.SetParent(puppet, false);
            chart.localPosition = new Vector3(0, 23.6f, -10.6f);
            var map = new CryptMesh(chart);
            map.Frame(Vector3.zero, Vector3.forward);
            Chart(map, role == Role.Surveyor);
            map.Finish("A different labyrinth", stone, meshes);
        }
        clothes.Finish("Outfit", stone, meshes);

        head = new GameObject("Head").transform;
        head.SetParent(puppet, false);
        head.localPosition = new Vector3(0, role == Role.Merchant ? 36.5f : role == Role.Ranger ? 35.7f : 35, -.8f);
        var portrait = new CryptMesh(head);
        portrait.Frame(Vector3.zero, Vector3.forward);
        Face(portrait, role);
        portrait.Finish("Portrait", stone, meshes);
        Pose();
    }

    static void Keeper(CryptMesh m)
    {
        m.Box(0, 11, 0, 14, 22, 9, Wine, .38f);
        m.Box(0, 24, 0, 13, 10, 8, Cream, .6f);
        m.Box(0, 24, -3.1f, 14, 5, 3, Wine, .62f);
        m.Box(0, 29.5f, -.5f, 5, 4.4f, 5, Shade, .62f);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Box(s*4.7f, 27, -3, 3.1f, 6.5f, 3.6f, Wine, .7f);
            m.Box(s*3.65f, 27, -4.88f, .52f, 5.2f, .4f, Ruby, .69f);
            m.Box(s*7.65f, 26, -1.5f, 4.6f, 6.2f, 7, 0xe4af8e, .61f);
            m.Box(s*8.2f, 25.7f, -5.7f, 5.18f, 5.4f, 5, Cream, .62f);
            m.Box(s*8.15f, 25.15f, -8.45f, 5.5f, 4.7f, 2.3f, 0xffc995, .63f);
            m.Box(s*7.56f, 24.68f, -12, 4.3f, 3.65f, 6.8f, 0xea855e, .72f);
            m.Box(s*6.3f, 24.47f, -14.6f, 5.4f, 3.42f, 3.9f, Skin, .78f);
            m.Box(s*2.6f, 24.42f, -14.97f, 4.42f, 3.29f, 4.4f, Skin, .83f);
            m.Box(s*3.22f, 25.85f, -13.71f, 2.24f, 1.37f, 2.3f, 0xffc38f, .8f);
            m.Box(s*5.1f, 24.52f, -14.7f, .87f, 3.65f, 4.1f, s<0 ? Gold : Shade, .75f);
        }
        m.Box(0, 26.3f, -5, 3.12f, 3.08f, 1, Gold, .84f);
        m.Box(0, 26.3f, -5.6f, 1.65f, 1.65f, .45f, 0x306b69, .9f);
        m.Box(-.41f, 26.7f, -5.9f, .48f, .48f, .24f, 0xe8ffdd, 1);
    }

    static void Traveller(CryptMesh m, bool blue)
    {
        int cloth = blue ? 0x3558b3 : 0x275448;
        int seam = blue ? 0x6694dd : 0x5e9268;
        int cloak = blue ? 0x202957 : 0x173440;
        int blanket = blue ? 0xf0cba5 : 0xa5a8ce;
        m.Box(0, 19.55f, 0, 11, 18.2f, 7.5f, cloth, .65f);
        m.Box(0, 12.2f, 0, 12.2f, 5, 8, cloth, .68f);
        m.Box(0, 10.35f, 0, 12.6f, 1.6f, 8.4f, blue ? Cream : Buckskin, .66f);
        m.Box(0, 10.35f, -4.43f, 1.8f, 7, .72f, cloak, .43f);
        m.Box(0, 15.9f, 0, 12.4f, 2.32f, 8.2f, Strap, .45f);
        m.Box(0, 15.9f, -4.3f, 3, 2.63f, .86f, Gold, .74f);
        m.Box(0, 15.9f, -4.8f, 1.5f, 1.18f, .38f, Leather, .5f);
        m.Box(0, 29.4f, -.3f, 5, 3.7f, 5, Shade, .69f);
        // Full rucksack with flapped pockets and a tightly rolled bedroll.
        m.Box(0, 21, 7.5f, 14.65f, 14, 7.6f, Leather, .55f);
        m.Box(0, 25.2f, 7.8f, 15.1f, 5.5f, 8.1f, Buckskin, .65f);
        m.Box(0, 29.6f, 8, 19.8f, 6.3f, 6.3f, blanket, .57f);
        for (int s=-1;s<=1;s+=2)
        {
            m.Box(s*5.2f, 29.55f, 8, 1.42f, 6.76f, 6.8f, Strap, .55f);
            m.Box(s*9.98f, 29.65f, 8, .36f, 4.1f, 4.1f, 0x725263, .59f);
            m.Box(s*10.2f, 29.5f, 7.8f, .22f, 2.7f, 2.48f, blanket, .62f);
            m.Box(s*10.36f, 30.1f, 7.14f, .24f, 1.46f, 1.6f, 0x725263, .58f);
            m.Box(s*8.3f, 18.6f, 7.8f, 3.5f, 5.9f, 6.3f, Buckskin, .49f);
            m.Box(s*8.43f, 20.25f, 7.8f, 3.7f, 2.4f, 6.66f, 0xbe6a39, .61f);
            m.Box(s*10.35f, 19.56f, 7.8f, .39f, 1, 1.17f, Gold, .79f);
            m.Box(s*4, 22.1f, -4, 1.67f, 11.5f, 1.3f, Leather, .58f);
            m.Box(s*4, 23, -4.8f, 1.92f, 1.18f, .53f, Gold, .74f);

            float z = s*(blue ? -.9f : 1.1f);
            m.Box(s*3.25f, 8, z, 4.3f, 10, 4.6f, blue ? 0xffd5b0 : Strap, .62f);
            m.Box(s*3.25f, 4.4f, z, 4.53f, 7.45f, 5, Leather, .48f);
            m.Box(s*3.25f, 7.6f, z, 5, 1.65f, 5.46f, Buckskin, .52f);
            m.Box(s*3.25f, 1.88f, z-1.2f, 5.1f, 2.85f, 7.57f, Leather, .54f);
            m.Box(s*3.25f, .52f, z-1.2f, 5.3f, .95f, 7.8f, Boot, .36f);
            m.Box(s*7.13f, 24.54f, -.4f, 4.1f, 7, 6.4f, cloth, .59f);
            m.Box(s*7.13f, 26.6f, -.6f, 4.51f, 3.48f, 6.6f, seam, .68f);
            m.Box(s*7.3f, 21.46f, -2, 4.4f, 5.5f, 6.2f, blue ? Cream : Buckskin, .6f);
            m.Box(s*7.3f, 21.5f, -6, 3.97f, 3.96f, 5.5f, blue ? Cream : Leather, .64f);
            m.Box(s*7.25f, 22.1f, -8.13f, 4.29f, 4.34f, 2.54f, Strap, .62f);
        }
        m.Box(-6.34f, 14.72f, -1, 3.75f, 5.25f, 4.92f, Leather, .57f);
        m.Box(-6.34f, 15.71f, -3.42f, 4.1f, 2.32f, .73f, Buckskin, .63f);
        m.Box(-6.34f, 14.94f, -3.9f, .85f, .89f, .44f, Gold, .93f);
        int scarf = blue ? 0x40b09d : Ruby;
        m.Box(0, 28.69f, -.5f, 14, 3.11f, 9.6f, scarf, .72f);
        m.Box(0, 27.1f, -3, 10, 2, 5, blue ? 0x1e807b : Wine, .65f);
        m.Box(-3, 25.2f, -4.86f, 2.7f, 4.5f, 1.9f, scarf, .69f);
        m.Box(-3, 23.4f, -5.85f, 2.77f, .84f, .38f, Gold, .7f);
    }

    static void Chart(CryptMesh m, bool blue)
    {
        m.Box(0, 0, 0, 14.3f, 10.7f, .49f, 0xffcf78, .83f);
        m.Box(0, 0, -.27f, 12.48f, 9.1f, .28f, blue ? 0x39878d : 0xb56b32, .93f);
        // Different rooms and paths, the same gilt compass rose.
        int paper = blue ? 0xffdfa1 : 0xffcf75;
        for(int i=0;i<4;i++)
        {
            float x=(blue ? -1 : 1)*(i*2.88f-4.32f);
            float y= i%2==0 ? 1.65f : -1.6f;
            m.Box(x,y,-.47f,2.18f,2.22f,.23f,paper,.87f);
            if(i==3) break;
            float dx=blue ? -1 : 1;
            m.Box(x+dx*1.46f,y,-.45f,2.9f,.64f,.21f,paper,.88f);
            m.Box(x+dx*2.88f,0,-.45f,.65f,3.87f,.21f,paper,.88f);
        }
        m.Box(-4,-2.62f,-.51f,2.36f,.64f,.27f,Ruby,.75f);
        m.Box(-4,-2.62f,-.51f,.64f,2.36f,.29f,Ruby,.75f);
        for(int s=-1;s<=1;s+=2)
        {
            m.Box(s*6.93f, -.48f, 0, 2.54f, 3.52f, 2.86f, Skin, .78f);
            m.Box(s*6, -.28f, -1.19f, 1.42f, 2, 1.21f, 0xffbd84, .84f);
        }
    }

    static void Face(CryptMesh m, Role role)
    {
        bool silver = role == Role.Merchant;
        bool copper = role == Role.Surveyor;
        int hair = silver ? 0xbaaac3 : copper ? 0xe65a28 : 0x53282b;
        int shadow = silver ? 0x92809e : copper ? 0xa13026 : 0x311c2b;
        int shine = silver ? 0xe1d1cc : copper ? 0xff8936 : 0x824433;
        int tone = role == Role.Ranger ? 0xe99660 : Skin;
        m.Box(0, .5f, 0, 12.7f, 10.35f, 10.1f, tone, .82f);
        m.Box(0, -4.53f, -.36f, 10.54f, 1.24f, 8.72f, tone, .76f);
        m.Box(0, 1.73f, 3.6f, 14.4f, 11.1f, 6.14f, shadow, .56f);
        m.Box(0, 5.37f, .18f, 14.14f, 4.64f, 12.39f, hair, .7f);
        m.Box(-.3f, 7.62f, .3f, 10.9f, 1.66f, 10.2f, shine, .72f);
        for(int s=-1;s<=1;s+=2)
        {
            m.Box(s*6.52f,-.82f,-1,1.54f,3.11f,2.2f,tone,.84f);
            m.Box(s*6.15f,2.35f,-.47f,2.07f,7.42f,7.05f,hair,.66f);
            m.Box(s*5.91f,1.2f,-4.13f,1.42f,4.57f,2.76f,shadow,.73f);
            m.Box(s*2.84f,0,-5.17f,1.41f,2.26f,.42f,Ink,.87f);
            m.Box(s*2.71f-.29f,.56f,-5.44f,.43f,.51f,.2f,0xffedcf,1);
            m.Box(s*2.96f,2.18f,-5.29f,2.2f,.52f,.45f,shadow,.76f);
            m.Box(s*4.28f,-1.61f,-5.13f,1.6f,.78f,.34f,0xed7755,.75f);
            if (silver)
            {
                m.Box(s*6.94f,-2.79f,-2.14f,1.21f,1.9f,1.15f,Gold,.9f);
                m.Box(s*6.87f,-2.39f,-2.8f,.61f,.72f,.27f,Cream,1);
                m.Box(s*7.31f,1.8f,.3f,2.75f,4.3f,6.2f,hair,.73f);
                m.Box(s*6.83f,3.34f,-3.72f,2.81f,3.2f,4.42f,0xc2adc7,.74f);
                m.Box(s*5.32f,4.54f,-5.15f,3.45f,3.4f,3.4f,hair,.72f);
                m.Box(s*3.13f,5.93f,-5.41f,3.4f,4.16f,2.97f,shine,.78f);
                m.Box(s*1.29f,-2.48f,-5.28f,.69f,.63f,.27f,Wine,.8f);
            }
        }
        m.Box(0,-2.88f,-5.27f,silver ? 2.36f : 1.64f,silver ? .85f : .53f,.32f,0x902f31,.78f);
        if (silver)
        {
            m.Box(0,-3.13f,-5.5f,1.56f,.46f,.23f,0xff6550,.85f);
            m.Box(2.72f,7.73f,5.49f,7.95f,4.66f,6.13f,Ruby,.75f);
            m.Box(2.72f,9.46f,5.63f,7.12f,4.79f,6.7f,hair,.73f);
            m.Box(2.5f,11.84f,5.64f,4.5f,1.9f,4.64f,shine,.79f);
            m.Box(5.86f,7.47f,2.5f,3.03f,2.5f,4.91f,Ruby,.81f);
            m.Box(6.92f,6.04f,.87f,1.4f,1.3f,1.69f,Gold,.87f);
        }
        else
        {
            for(int i=-2;i<=2;i++)
            {
                float y=4.8f+(i%2)*.46f;
                m.Box(i*2.78f,y,-5.76f,2.98f,3.84f,2.47f,hair,.7f);
                m.Box(i*2.78f,y+1.42f,-6.93f,2.96f,.94f,.54f,shine,.69f);
            }
            if (copper)
            {
                m.Box(2,8,4.58f,5.68f,2.74f,4.85f,0x20b69c,.88f);
                m.Box(2.47f,10.09f,4.81f,6.5f,3.72f,6.36f,hair,.76f);
                m.Box(1.98f,11.82f,4.42f,4.54f,1.58f,4.9f,shine,.73f);
                m.Box(-6.6f,4,-4,3.78f,3.03f,5.7f,hair,.69f);
                m.Box(-4.97f,2.26f,-5.8f,1.72f,2.46f,1.94f,shine,.68f);
            }
            else
            {
                m.Box(-2.8f,7.72f,-2.1f,6.18f,2.96f,7.65f,hair,.67f);
                m.Box(-4.51f,8.61f,-3.2f,4.7f,1.66f,4.46f,shine,.53f);
                m.Box(6.45f,5.06f,-2,3.42f,4.56f,6.04f,shadow,.59f);
            }
        }
    }

    void LateUpdate()
    {
        if (G.CanPlay) Pose();
    }

    void Pose()
    {
        float t = Time.time * 1.34f + phase;
        bool merchant = role == Role.Merchant;
        float pitch = merchant ? -3 : -13 + 7 * Mathf.SmoothStep(0,1,Mathf.Sin(t*.77f));
        float yaw = Mathf.Sin(t*.63f) * (merchant ? 4 : 7);
        if (G.PlayerStatManager)
        {
            var hero = G.PlayerStatManager.transform.position - transform.position;
            float turn = 1 - Mathf.SmoothStep(0,1,(hero.magnitude-1.8f)/2.5f);
            float angle = Vector3.SignedAngle(-transform.forward, new Vector3(hero.x, 0, hero.z), Vector3.up);
            if (Mathf.Abs(angle)<95)
            {
                yaw = Mathf.Lerp(yaw, Mathf.Clamp(angle,-35,35), turn);
                pitch = Mathf.Lerp(pitch,-5,turn);
            }
        }
        head.localRotation = Quaternion.Euler(pitch+Mathf.Sin(t)*1.65f,yaw,Mathf.Cos(t*.67f)*2.37f);
        if (chart) chart.localRotation = Quaternion.Euler(-21+Mathf.Sin(t)*2.2f,0,Mathf.Cos(t)*2.62f);
    }
}
