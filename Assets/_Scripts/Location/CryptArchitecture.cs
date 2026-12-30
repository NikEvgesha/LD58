using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

internal sealed partial class CryptArchitecture
{
    public const float Pitch = 6;
    const float Hall = 1.5f;
    const int Stone = 0x444557, Edge = 0x666176, Black = 0x171721, Brass = 0xb68447;
    static readonly int[] Masonry = { 0x333343,0x2a2b38,0x393847,0x30303d,0x403d48,0x292b38 };
    static readonly int[] Paving = { 0x494552,0x413e4c,0x524d59,0x4c4654,0x41414f };
    static readonly int[][] Glass =
    {
        new[] { 0x271956,0x52309a,0x2554b8,0x328de8,0x89e3ff,0xffc971,0xe9455f },
        new[] { 0x411032,0x731d50,0xb6234a,0xe94b60,0xff966f,0xffde90,0x75bfff },
        new[] { 0x341556,0x4e2686,0x783cd4,0xb963ff,0xf4baff,0xffdb80,0x59caff }
    };
    static readonly int[] FloorLight = { 0x437bea, 0xe33767, 0x9453fa };
    public static readonly Vector3[] Axes = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };
    readonly List<(Vector3 p, float range, Vector4 tint)> lights = new();
    readonly List<(MeshRenderer renderer,Vector3 center)> bays = new();
    readonly CryptMesh halos;
    readonly CryptAir air;
    readonly Random dust = new Random(5281);
    readonly Transform root;
    readonly Random random;
    readonly int style;
    CryptMesh m;
    Vector3 center;

    public CryptArchitecture(Transform root, int floor, Random random, CryptAir air)
    {
        this.root = root;
        this.random = random;
        this.air = air;
        style = floor - 1;
        halos = new CryptMesh(root);
    }

    public static Vector3 Center(CryptPlan plan, int i) =>
        new Vector3((i % plan.Width - plan.Start)*Pitch + plan.ExtraX(i)*StairRun,
            plan.Level(i)*StairRise, i / plan.Width * Pitch + plan.ExtraZ(i)*StairRun);

    // The atmosphere has its own random stream so it never changes loot or hazards.
    void Motes(Vector3 p, float width, float height, float depth, int count)
    {
        float Unit() => (float)dust.NextDouble();
        for (int i=0; i<count; i++)
        {
            var pos=p+new Vector3((Unit()-.5f)*width,.2f+Unit()*height,(Unit()-.5f)*depth);
            halos.Halo(pos,.007f+Unit()*.014f,i%3==0 ? 0xffd594 : 0xbddcff);
        }
    }

    void Lamp(Vector3 p, int color, float range, float intensity, float flicker = 0)
    {
        Color c = CryptMesh.ColorOf(color);
        lights.Add((p,range,new Vector4(c.r*intensity,c.g*intensity,c.b*intensity,flicker)));
    }

    public void Finish(Material glow, List<Mesh> meshes)
    {
        // Feed nearby sources to the stone shader, without spawning a Unity Light for each candle.
        var props = new MaterialPropertyBlock();
        var sources = new Vector4[8];
        var tints = new Vector4[8];
        foreach (var bay in bays)
        {
            var p = bay.center + Vector3.up;
            lights.Sort((a,b) => ((a.p-p).sqrMagnitude/a.range).CompareTo((b.p-p).sqrMagnitude/b.range));
            for (int i = 0; i < sources.Length; i++)
            {
                if (i >= lights.Count) { sources[i] = tints[i] = Vector4.zero; continue; }
                var l = lights[i];
                sources[i] = new Vector4(l.p.x,l.p.y,l.p.z,1/l.range);
                tints[i] = l.tint;
            }
            props.SetVectorArray("_Sources", sources);
            props.SetVectorArray("_Tints", tints);
            bay.renderer.SetPropertyBlock(props);
        }
        halos.Finish("Candlelight",glow,meshes);
    }

    public static float Radius(CryptPlan plan, int i)
    {
        // Keep space for both backing walls when two chapels share a boundary.
        if (plan.Hearth[i] || i == plan.Exit) return 2.72f;
        if (plan.Degree(i) != 2) return 2.25f;
        return Hall;
    }

    public void Build(CryptPlan plan, int i, Material stone, List<Mesh> meshes)
    {
        var cell = new GameObject($"Bay {i}").transform;
        cell.SetParent(root,false);
        center = Center(plan,i);
        m = new CryptMesh(cell);
        m.Frame(center,Vector3.forward);
        bool start = i == plan.Start, exit = i == plan.Exit;
        float h = Radius(plan,i);
        bool grand = h > 2.5f;
        Motes(center,h*2,3.3f,h*2,grand ? 178 : 68);
        Pave(grand);
        int altar = 0;
        while (altar < 4 && plan.Open(i,altar)) altar++;
        for (int d = 0; d < 4; d++)
        {
            Vector3 dir = Axes[d], tangent = Axes[(d+1)%4];
            var wing = plan.Entrance(i,d);
            if (!plan.Open(i,d) && wing == CryptRoom.None)
            {
                m.Frame(center+dir*h,dir);
                Wall(h*2);
                if (plan.Plates[i] is PlateSite site && !site.Boulder && site.Right == d) continue;
                if (exit && d == altar) Portal();
                else if (grand || (d == altar && plan.Degree(i) != 2) || (i+d)%5 == 0)
                    Window(style,h*1.84f,(i%2==0 ? 1 : -1)*(h-.96f),grand ? .93f : .77f);
                else if (style == 2 || (i+d)%3 == 0) Ossuary();
                else if (style == 1) Banner();
                else if ((i+d)%2 == 0) Sconce(0);
                continue;
            }

            for (int side = -1; side <= 1; side += 2)
            {
                // Recessed shoulders of a chapel, then the narrow gallery to the next bay.
                if (h > Hall)
                {
                    m.Frame(center+dir*h+tangent*(side*(Hall+h)*.5f),dir);
                    Wall(h-Hall);
                }
                if (h < Pitch/2)
                {
                    m.Frame(center+dir*((h+Pitch/2)*.5f)+tangent*(side*Hall),tangent*side);
                    Wall(Pitch/2-h);
                }
            }
            m.Frame(center+dir*(Pitch/2),dir);
            if (wing != CryptRoom.None)
            {
                Arch();
                Emblem(wing);
                if (start)
                {
                    m.Frame(center+dir*(Pitch/2),-dir);
                    Inscription(plan.Floor,2.99f);
                }
                continue;
            }
            // A flight has a second arch at the far landing.
            if (d < 2)
            {
                Arch();
                if (start || plan.Hearth[plan.Next(i,d)] || (i+d)%3 == 0)
                {
                    Sconce(-1.31f);
                    Sconce(1.31f);
                }
                if (start) Inscription(plan.Floor,2.99f);
            }
            else if (plan.Level(i) != plan.Level(plan.Next(i,d))) Arch();

            m.Frame(center,dir);
            if (grand || (style == 1 && plan.Degree(i) >= 3)) Runner(1.5f,3);
            if (plan.Hearth[plan.Next(i,d)]) ThresholdMark(0xffac4a,2.48f);
            if (plan.LeadsToExit(i,d)) PortalRunes();
        }
        m.Frame(center,Vector3.forward);
        if (grand)
        {
            for (int x=-1;x<=1;x+=2)
            for (int z=-1;z<=1;z+=2)
            {
                Pillar(x*2.31f,z*2.31f,.58f);
                Candles(x*1.98f,0,z*1.94f,3);
                m.Solid(x*2.31f,2,z*2.31f,.66f,4,.66f);
            }
            if (start) Runner(-1.48f,2.95f);
        }
        if (plan.Hearth[i]) Brazier(start);
        bays.Add((m.Finish("Blackstone",stone,meshes),center));
    }

    void Pave(bool grand)
    {
        m.Box(0,-.12f,0,6,.18f,6,Black);
        m.Solid(0,-.13f,0,6,.26f,6);
        m.Box(0,4.55f,0,6,.1f,6,0x232335);
        for (int x=0;x<8;x++)
        for (int z=0;z<8;z++)
        {
            float px = (x-3.5f)*.75f, pz = (z-3.5f)*.75f;
            int tile = Paving[random.Next(Paving.Length)];
            m.Box(px,-.025f,pz,.739f,.05f,.739f,tile);
            if (grand && (x==1 || x==6 || z==1 || z==6))
                m.Box(px,.002f,pz,.12f,.006f,.12f,Brass);
        }
    }

    void Runner(float z, float length)
    {
        int cloth = style == 0 ? 0x50162a : style == 1 ? 0x76172a : 0x361850;
        m.Box(0,.009f,z,1.35f,.012f,length,cloth);
        for (int s=-1;s<=1;s+=2)
        {
            m.Box(.615f*s,.017f,z,.032f,.006f,length,Brass);
            m.Box(.53f*s,.017f,z,.026f,.006f,length,0xd79153);
            for (int k=-3;k<=3;k++)
                m.Box(.57f*s,.019f,z+k*.4f,.06f,.01f,.07f,0xf7c47c);
        }
    }

    // Mark only the approach side. A brazier can hide the floor from a distance.
    void PortalRunes()
    {
        const int jade = 0x55edaa;
        ThresholdMark(jade,2.05f);
        for (int s=-1;s<=1;s+=2)
        {
            float x = s*1.33f;
            m.Box(x,1.25f,2.75f,.23f,.49f,.08f,Brass);
            m.Box(x,1.25f,2.70f,.19f,.43f,.03f,Stone);
            for (int i=-2;i<=2;i++)
                m.Box(x,1.25f+i*.07f,2.67f,.17f-.055f*Mathf.Abs(i),.07f,.04f,jade,1f);
        }
    }

    void ThresholdMark(int color,float z)
    {
        for (int i=-2;i<=2;i++)
            m.Box(i*.105f,.028f,z-.09f*Mathf.Abs(i),.105f,.012f,.105f,color,.85f);
    }

    void Wall(float width)
    {
        m.Solid(0,2.25f,.11f,width+.02f,4.5f,.32f);
        m.Box(0,2.25f,.13f,width,4.5f,.24f,Black);
        for (int row=0;row<12;row++)
        {
            float x = -width/2;
            while (x < width/2-.01f)
            {
                float size = Mathf.Min(width/2-x, row%2==0 && x==-width/2 ? .375f : .75f);
                float depth = random.Next(3,8)*.01f;
                m.Box(x+size/2,(row+.5f)*.375f,-depth/2,size-.012f,.361f,depth+.03f,
                    Masonry[random.Next(Masonry.Length)]);
                x += size;
            }
        }
        m.Box(0,.13f,-.082f,width,.26f,.16f,Stone);
        m.Box(0,.274f,-.09f,width,.04f,.19f,Edge);
        m.Box(0,3.85f,-.14f,width,.21f,.28f,Stone);
        m.Box(0,4.24f,-.23f,width,.54f,.44f,Black);
    }

    void Pillar(float x, float z, float w)
    {
        m.Box(x,2.25f,z,w*.76f,4.5f,w*.76f,Stone);
        for (int side=-1;side<=1;side+=2)
        {
            m.Box(x+side*w*.32f,1.37f,z,w*.24f,2.22f,w*.92f,Edge);
            m.Box(x,1.37f,z+side*w*.32f,w*.24f,2.22f,w*.36f,0x535369);
        }
        m.Box(x,.14f,z,w*1.28f,.28f,w*1.28f,Stone);
        m.Box(x,.315f,z,w*1.1f,.09f,w*1.1f,Edge);
        m.Box(x,.395f,z,w,.05f,w,Brass);
        m.Box(x,2.26f,z,w*1.12f,.12f,w*1.12f,Brass);
        m.Box(x,2.4f,z,w*1.27f,.18f,w*1.27f,Edge);
    }

    void Arch()
    {
        for (int s=-1;s<=1;s+=2)
        {
            Pillar(s*1.35f,0,.42f);
            m.Solid(s*1.35f,2,0,.5f,4,.46f);
            for (int i=0;i<9;i++)
            {
                float x = s*(1.12f-i*.13f);
                float bottom = 2.25f + .19f*i - .005f*i*i;
                m.Box(x,(4.5f+bottom)/2,0,.131f,4.5f-bottom,.48f,Stone);
                m.Box(x,bottom,0,.132f,.16f,.57f,i%2==0 ? Edge : 0x575369);
                m.Box(x,bottom+.22f,0,.131f,.045f,.54f,Brass);
            }
        }
        m.Box(0,3.96f,0,.22f,1.08f,.6f,Edge);
        m.Box(0,3.53f,0,.115f,.26f,.65f,Brass);
    }

    void Window(int palette,float reach=5.4f,float drift=.84f,float power=.82f)
    {
        // A stepped lancet of individual glass pieces, separated by dark lead.
        const float step = .0875f;
        var glass = Glass[palette];
        var pixels=new Color32[19*35];
        m.Box(0,.52f,-.18f,2.12f,.14f,.36f,Edge);
        m.Box(0,.61f,-.17f,1.98f,.05f,.32f,Brass);
        for (int y=0;y<35;y++)
        {
            int width = 9 - Mathf.Max(0, y-23)*Mathf.Max(0,y-23)/14;
            float py = .68f + y*step;
            for (int x=-width;x<=width;x++)
            {
                int ax = Mathf.Abs(x);
                int dy = y-19;
                float r = Mathf.Sqrt(x*x+dy*dy);
                int index = 1+(ax/3+y/3+((y+ax)%4==0 ? 1 : 0))%3;
                if (ax==width) index = 5;
                else if (ax==width-1) index = 0;
                else if (r <= 7.5f)
                {
                    // Radial tracery with a sun, eight petals and a gilt rim.
                    float petal = Mathf.Cos(8*Mathf.Atan2(dy,x));
                    index = r > 6.6f ? 5 : r > 5.8f ? 0 : petal < -.45f ? 0 : r<4 ? 4 : 6;
                    if (r < 2.4f) index = 5;
                    if (palette == 1 && r < 5.9f)
                    {
                        // A sword in the gallery of relics.
                        index = ax == 0 || (dy == -2 && ax < 4) ? 5 : 1;
                        if (dy > -2 && dy < 5 && ax == 1) index = 4;
                        if (dy == -4 && ax < 2) index = 6;
                    }
                    if (palette == 2 && r < 5.9f)
                    {
                        // A skull set into the rose of the ossuary.
                        index = r < 4.3f && dy >= -2 ? 4 : 0;
                        if (dy >= -4 && dy < -2 && ax <= 2 && ax != 1) index = 4;
                        if (ax > 0 && ax < 3 && (dy == 0 || dy == 1)) index = 0;
                        if (ax == 0 && dy == -2) index = 0;
                    }
                }
                else if (y < 12)
                {
                    if (ax==3) index=0;
                    if (ax==0 || (y==8 && ax<=2)) index=5;
                    if (Mathf.Abs(y-5)+Mathf.Abs(ax-5)==2) index=6;
                }
                else if (y>26 && ax==0) index=4;
                m.Pane(x*step,py,-.134f,step-.007f,step-.007f,glass[index]);
                if(y!=12 && y!=26 && !(y<=11 && ax==3))
                    pixels[y*19+x+9]=CryptMesh.ColorOf(glass[index]);
            }
            if (y>23) for (int s=-1;s<=1;s+=2)
                m.Box(s*(width+1.55f)*step,py,-.14f,.17f,step,.22f,Edge);
        }
        for (int s=-1;s<=1;s+=2)
        {
            m.Box(.94f*s,1.67f,-.15f,.16f,2.11f,.24f,Edge);
            m.Box(1.02f*s,1.65f,-.17f,.04f,2.16f,.29f,Brass);
            m.Box(s*.265f,1.14f,-.154f,.042f,1.04f,.04f,Black);
            Candles(.73f*s,.595f,-.27f,2);
        }
        m.Box(0,1.7f,-.157f,1.7f,.035f,.04f,Black);
        m.Box(0,2.99f,-.157f,1.19f,.04f,.04f,Black);
        Lamp(m.Point(0,1.67f,-.96f),FloorLight[palette],5.8f,3.1f);
        halos.Halo(m.Point(0,2.15f,-.22f),1.55f,glass[2]);
        air.Project(root,m,false,pixels,reach,drift,power);
    }

    void Banner()
    {
        m.Box(0,3.2f,-.24f,1.72f,.08f,.08f,Brass);
        for (int i=-6;i<=6;i++)
        {
            float height = 2.53f - Mathf.Abs(i)*.082f;
            m.Box(i*.1f,3.17f-height/2,-.22f,.1f,height,.05f,
                Mathf.Abs(i)==6 ? Brass : 0x832139);
            m.Box(i*.1f,3.2f-height,-.255f,.1f,.055f,.025f,Brass);
        }
        m.Box(0,2.12f,-.28f,.105f,1.36f,.035f,0xffcd7d,.4f);
        m.Box(0,2.47f,-.28f,.65f,.094f,.037f,Brass,.35f);
        m.Box(0,2.7f,-.28f,.18f,.18f,.04f,Brass);
        Candles(0,0,-.42f,3);
    }

    void Ossuary()
    {
        for (int j=0;j<3;j++)
        {
            float y = .5f+j*.57f;
            m.Box(0,y,-.16f,2.45f,.095f,.32f,Edge);
            m.Pane(0,y+.28f,-.106f,2.3f,.455f,Black,0);
            for (int k=-2;k<=2;k++)
            {
                if (random.Next(4)==0) continue;
                float x = k*.435f;
                int bone = random.Next(2)==0 ? 0xaf9677 : 0x8f7a65;
                m.Box(x,y+.24f,-.214f,.27f,.23f,.21f,bone);
                m.Box(x,y+.105f,-.24f,.17f,.105f,.13f,bone);
                for (int s=-1;s<=1;s+=2)
                    m.Box(x+s*.071f,y+.219f,-.323f,.07f,.077f,.018f,Black);
                m.Box(x,y+.157f,-.323f,.034f,.035f,.02f,Black);
            }
        }
        m.Box(0,2.22f,-.16f,2.46f,.1f,.34f,Stone);
        for(int s=-1;s<=1;s+=2) m.Box(s*1.19f,1.36f,-.19f,.136f,1.76f,.31f,Stone);
    }

    void Inscription(int number,float y)
    {
        m.Box(0,y,-.35f,.91f,.65f,.12f,Black);
        for(int s=-1;s<=1;s+=2)
            m.Box(0,y+s*.31f,-.42f,.91f,.04f,.08f,Brass);
        for(int i=0;i<number;i++)
        {
            float x=(i-(number-1)*.5f)*.19f;
            m.Box(x,y,-.43f,.072f,.41f,.05f,0xf6b75d,.75f);
            for(int s=-1;s<=1;s+=2)
                m.Box(x,y+.185f*s,-.43f,.145f,.042f,.05f,0xffce78,.75f);
        }
    }

    void Sconce(float x)
    {
        m.Box(x,1.09f,-.3f,.1f,.54f,.13f,Brass);
        m.Box(x,1.22f,-.44f,.095f,.14f,.32f,Black);
        m.Box(x,1.31f,-.51f,.45f,.09f,.31f,Brass);
        m.Box(x,1.37f,-.51f,.47f,.05f,.31f,Black);
        Candles(x,1.395f,-.51f,3);
    }

    void Candles(float x,float baseY,float z,int count)
    {
        for(int i=0;i<count;i++)
        {
            float px = x + (i-(count-1)*.5f)*.128f;
            float height = .14f + random.Next(4)*.055f;
            float y = baseY + height;
            m.Box(px,baseY+height/2,z,.086f,height,.086f,0xffdd9c,.38f);
            m.Box(px-.032f,y-.046f,z-.046f,.023f,.09f,.021f,0xffefca,.55f);
            m.Box(px,y+.065f,z,.064f,.115f,.064f,0xff7923,1,.012f);
            m.Box(px,y+.054f,z,.071f,.068f,.071f,0xfff2ba,1,.01f);
            m.Box(px+.013f,y+.136f,z,.032f,.05f,.033f,0xffbb3b,1,.022f);
            halos.Halo(m.Point(px,y+.075f,z-.035f),.37f,0xf06a17);
        }
        Lamp(m.Point(x,baseY+.29f,z-.21f),0xff882d,3.1f,2.65f,.08f);
    }

    void Brazier(bool start,float brightness=4.4f)
    {
        float x = start ? -1.41f : 0;
        float z = start ? .65f : 0;
        m.Solid(x,.36f,z,.88f,.72f,.88f);
        m.Box(x,.09f,z,1,.18f,1,Stone);
        m.Box(x,.22f,z,.82f,.09f,.82f,Brass);
        m.Box(x,.415f,z,.65f,.34f,.65f,Black);
        m.Box(x,.585f,z,.8f,.095f,.8f,Brass);
        m.Box(x,.69f,z,.94f,.14f,.94f,Black);
        m.Box(x,.77f,z,.98f,.056f,.98f,Brass);
        for(int a=-2;a<=2;a++)
        for(int b=-2;b<=2;b++)
        {
            int r = a*a+b*b;
            if (r>6) continue;
            float h = .97f - r*.104f + random.Next(-2,3)*.082f;
            float px = x+a*.144f, pz = z+b*.144f;
            m.Box(px,.74f+h/2,pz,.143f,h,.143f,0xff5414,1,.09f);
            m.Box(px,.76f+h*.29f,pz,.149f,h*.57f,.149f,0xffca31,1,.043f);
            m.Box(px,.84f,pz,.151f,.14f,.151f,0xfff2ab,1,.03f);
            if (a==0 || b==0)
                m.Box(px,1.6f+h*.74f,pz,.046f,.062f,.046f,0xff9a32,1,.16f);
        }
        Vector3 pos = m.Point(x,1.24f,z);
        Lamp(pos,0xff8126,5.9f,brightness,.1f);
        halos.Halo(pos-Vector3.forward*.38f,1.46f,0xff5b0b);
        var fire = new GameObject("Refuge").transform;
        fire.SetParent(root,false);
        fire.position = m.Point(x,.62f,z);
        if (start)
        {
            // Cover the spawn without projecting the off-centre flame through the chapel wall.
            var room = fire.gameObject.AddComponent<BoxCollider>();
            room.center = new Vector3(-x,.25f,-z);
            room.size = new Vector3(5.3f,2.5f,5.3f);
            room.isTrigger = true;
        }
        else
        {
            var area = fire.gameObject.AddComponent<SphereCollider>();
            area.isTrigger = true;
            area.radius = 2.55f;
        }
        fire.gameObject.AddComponent<Fire>();
    }

    void Portal()
    {
        for(int s=-1;s<=1;s+=2)
        {
            Pillar(s*1.28f,-.35f,.62f);
            m.Box(s*1.08f,1.22f,-.34f,.08f,2.39f,.14f,0x38fab1,1);
            Candles(s*1.6f,0,-.67f,3);
        }
        for(int y=0;y<32;y++)
        {
            int width = 10-Mathf.Max(0,y-21);
            for(int x=-width;x<=width;x++)
            {
                float r = Mathf.Sqrt(x*x+(y-14)*(y-14)*.55f);
                int color = r<2 ? 0xe0ffec : r<4 ? 0x80ffd2 : r<6 ? 0x39f0a9 :
                    r<8 ? 0x15bf93 : r<10 ? 0x008d72 : 0x086058;
                if ((Mathf.Abs(x)+Mathf.Abs(y-14))%7==0) color = 0x5effca;
                m.Pane(x*.1f,.05f+y*.1f,-.24f,.101f,.101f,color);
            }
            if(y>21) for(int s=-1;s<=1;s+=2)
                m.Box(s*(width+1.6f)*.1f,.05f+y*.1f,-.29f,.215f,.1f,.32f,Brass);
        }
        Lamp(m.Point(0,1.25f,-1),0x19ffc1,6,3.9f);
        halos.Halo(m.Point(0,1.4f,-.36f),2,0x25de9e);
        var gate = new GameObject("Descent").transform;
        gate.SetParent(root,false);
        gate.position = m.Point(0,1,-.69f);
        gate.rotation = Quaternion.LookRotation(m.Point(0,0,1)-m.Point(0,0,0));
        var trigger = gate.gameObject.AddComponent<BoxCollider>();
        trigger.size = new Vector3(1.93f,2,1.08f);
        trigger.isTrigger = true;
        gate.gameObject.AddComponent<GameEndArea>();
    }
}
