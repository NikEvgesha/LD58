using System.Collections.Generic;
using UnityEngine;

internal sealed partial class CryptArchitecture
{
    const float HalfSpan = 5.6f;
    const int Gold = 0xffc764, Oak = 0x73392a, Walnut = 0x361c23, Ivory = 0xffebc8;
    Vector3 origin, across, along;

    public static Vector3 WingOrigin(CryptPlan plan,CryptWing wing)
    {
        var p = Center(plan,wing.First);
        if (wing.Through) p = (p + Center(plan,wing.Second))*.5f;
        float offset = wing.Room == CryptRoom.Treasury ? HallOfScales.Length : 0;
        return p + Axes[wing.Side]*(Pitch/2 + offset);
    }

    public static Vector3 NaveSpawn(CryptPlan plan) =>
        Center(plan,plan.Start) + Vector3.back*(Pitch/2 + 10.25f) + Vector3.up*.055f;

    Vector3 At(float x,float y,float z) => origin + across*x + Vector3.up*y + along*z;

    // X follows the threshold. Local positive Z always points away from the maze.
    public void BuildWing(CryptPlan plan,CryptWing wing,Material stone,List<Mesh> meshes)
    {
        var room = new GameObject(wing.Room.ToString()).transform;
        room.SetParent(root,false);
        origin = WingOrigin(plan,wing);
        along = Axes[wing.Side];
        across = Vector3.Cross(Vector3.up,along);
        m = new CryptMesh(room);

        bool nave = wing.Room == CryptRoom.Cathedral;
        float depth = nave ? 12 : 9;
        float top = nave ? 8.8f : 6.4f;
        Motes(At(0,0,depth/2),HalfSpan*2,top-.4f,depth,nave ? 2150 : 1225);
        m.Frame(origin,along);
        m.Box(0,-.13f,depth/2,HalfSpan*2,.2f,depth,Black);
        m.Solid(0,-.13f,depth/2,HalfSpan*2,.26f,depth);
        m.Box(0,top+.1f,depth/2,HalfSpan*2,.2f,depth,0x1b192e);
        for (int x=-8;x<8;x++)
        for (int z=0;z<depth/.75f;z++)
        {
            int color = Paving[random.Next(Paving.Length)];
            if (wing.Room == CryptRoom.Cemetery && Mathf.Abs(x+.5f)>2 && z>=3)
                color = random.Next(2)==0 ? 0x253535 : 0x293c39;
            m.Box((x+.5f)*.7f,-.02f,(z+.5f)*.75f,.688f,.04f,.738f,color);
        }

        void Top(float width)
        {
            m.Box(0,(top+4.5f)/2,.08f,width,top-4.5f,.28f,0x302f43);
            m.Box(0,4.52f,-.13f,width,.08f,.35f,Edge);
            m.Box(0,top-.25f,-.1f,width,.5f,.4f,Stone);
        }
        m.Frame(At(0,0,depth),along);
        Wall(HalfSpan*2);
        Top(HalfSpan*2);
        m.Frame(origin,-along);
        Top(HalfSpan*2);
        if (wing.Through) Wall(3);
        float outer = wing.Through ? 4.5f : 1.5f;
        for (int s=-1;s<=1;s+=2)
        {
            m.Frame(At(s*(HalfSpan+outer)/2,0,0),-along);
            Wall(HalfSpan-outer);
            m.Frame(At(s*HalfSpan,0,depth/2),across*s);
            Wall(depth);
            Top(depth);
        }
        m.Frame(origin,along);
        switch (wing.Room)
        {
            case CryptRoom.Cathedral: Cathedral(); break;
            case CryptRoom.Library: Library(); break;
            case CryptRoom.Cemetery: Cemetery(); break;
            case CryptRoom.Treasury: Treasury(); break;
        }
        bays.Add((m.Finish("Interior",stone,meshes),At(0,0,depth/2)));
    }

    void Emblem(CryptRoom room)
    {
        // Small pictograms above the arch are visible from the approach corridors.
        const string tower = "...#.../..###../...#.../.#.#.#./.#.#.#./#######/.#####.";
        const string book = "......./###.###/#.###.#/#..#..#/#..#..#/#######/...#...";
        const string grave = "...#.../...#.../.#####./...#.../...#.../..###../.#####.";
        const string crown = "...#.../#..#..#/#.###.#/#######/.#####./......./.#####.";
        var (icon,tint) = room switch
        {
            CryptRoom.Library => (book,0x64edd5),
            CryptRoom.Cemetery => (grave,0x89caff),
            CryptRoom.Treasury => (crown,Gold),
            _ => (tower,0xff9966)
        };
        m.Box(0,2.96f,-.35f,.79f,.82f,.14f,Brass);
        m.Box(0,2.96f,-.43f,.71f,.74f,.08f,Black);
        for(int i=0;i<icon.Length;i++)
            if(icon[i]=='#') m.Pane((i%8-3)*.083f,2.96f+(3-i/8)*.083f,-.48f,.084f,.084f,tint);
        for(int s=-1;s<=1;s+=2)
            m.Box(s*1.35f,1.72f,-.25f,.058f,1.02f,.042f,tint,1);
        Lamp(m.Point(0,2.2f,-.9f),tint,3.3f,1.5f);
    }

    void Carpet(float start,float length,int dye)
    {
        m.Box(0,.012f,start+length/2,2.12f,.018f,length,dye);
        for (int s=-1;s<=1;s+=2)
        {
            m.Box(s*.985f,.023f,start+length/2,.07f,.01f,length,Brass);
            m.Box(s*.82f,.023f,start+length/2,.026f,.01f,length,Gold);
            for(int k=0;k<length*2-1;k++)
            {
                float z = start+.5f+k*.5f;
                m.Box(s*.9f,.027f,z,.16f,.01f,.08f,Gold);
                m.Box(s*.9f,.027f,z,.08f,.01f,.23f,Gold);
            }
        }
    }

    void Chandelier(float y,float z,float top)
    {
        m.Box(0,(top+y)/2,z,.057f,top-y,.057f,Black);
        for(int i=0;i<12;i++)
        {
            float a=i*Mathf.PI/6;
            float x=.87f*Mathf.Cos(a), dz=.87f*Mathf.Sin(a);
            m.Box(x,y,z+dz,.48f,.11f,.48f,Brass);
            m.Box(x,y-.1f,z+dz,.43f,.11f,.43f,Walnut);
            m.Box(x,y-.26f,z+dz,.11f,.24f,.11f,Gold,.32f);
            if (i%3==0)
            {
                for(int j=0;j<8;j++)
                {
                    float t=j*.125f;
                    m.Box(x*t,y+1.22f*(1-t),z+dz*t,.13f,.17f,.13f,Brass);
                }
            }
            Candles(x,y+.06f,z+dz,1);
        }
        Lamp(m.Point(0,y-.43f,z),0xffab57,7.5f,2.9f,.04f);
    }

    void Cathedral()
    {
        Carpet(0,11.85f,0x68132d);
        for(int s=-1;s<=1;s+=2)
        {
            // A rhythm of piers and pointed transverse ribs above the central aisle.
            for(int row=0;row<4;row++)
            {
                float z=1.45f+row*3;
                float x=s*3.34f;
                Pillar(x,z,.82f);
                m.Solid(x,2,z,1,4,1);
                m.Box(x,4.13f,z,.69f,3.5f,.69f,Stone);
                m.Box(x-s*.32f,3.75f,z,.16f,2.65f,.72f,Edge);
                m.Box(x,5,z,.91f,.3f,.91f,Brass);
                for(int i=0;i<16;i++)
                {
                    float y=5.15f+i*.25f-i*i*.0046f;
                    float px=x-s*i*.216f;
                    m.Box(px,(y+8.8f)/2,z,.221f,8.81f-y,.45f,Stone);
                    m.Box(px,y,z,.22f,.27f,.69f,Edge);
                    m.Box(px,y+.26f,z,.22f,.061f,.56f,Brass);
                }
                m.Frame(At(s*HalfSpan,0,z),s*across);
                Window(style,6.8f,(row==3 ? 1 : -1)*s*3.15f,s<0 ? .43f : 1.12f);
                m.Frame(origin,along);
            }
            for(int row=0;row<5;row++)
            {
                float z=2.59f+row*1.13f;
                float x=s*2.02f;
                m.Solid(x,.36f,z,1.53f,.72f,.52f);
                m.Box(x,.34f,z,1.51f,.12f,.52f,Oak);
                m.Box(x,.59f,z+.2f,1.51f,.44f,.1f,Walnut);
                m.Box(x,.82f,z+.2f,1.51f,.066f,.14f,Oak);
                for(int side=-1;side<=1;side+=2)
                {
                    float px=x+side*.69f;
                    m.Box(px,.31f,z,.14f,.62f,.55f,Oak);
                    m.Box(px,.63f,z,.145f,.044f,.56f,Brass);
                }
                if(row%2==0) Candles(s*1.21f,0,z-.42f,2);
            }
            m.Frame(At(2.26f*s,0,0),-along);
            Window(style,5.75f,s*1.64f,.76f);
            m.Frame(At(4.49f*s,0,0),-along);
            Banner();
            m.Frame(At(1.43f*s,0,8.33f),along);
            Brazier(false,2.25f);
            m.Frame(origin,along);
        }
        m.Frame(origin,-along);
        Rose();
        m.Frame(At(0,0,12),along);
        for(int i=-16;i<=16;i++)
        {
            float y = 6.98f-Mathf.Abs(i)*.13f-Mathf.Abs(i%6)*.24f;
            float x=i*.26f;
            m.Box(x,y/2,-.36f,.23f,y,.26f,Brass);
            m.Box(x,y-.09f,-.36f,.24f,.18f,.32f,Gold);
            m.Box(x,y*.33f,-.5f,.16f,.27f,.04f,Black);
            m.Box(x,y*.33f-.15f,-.51f,.19f,.044f,.06f,Gold);
        }
        m.Box(0,.51f,-.5f,9,1.02f,.84f,Walnut);
        m.Solid(0,.51f,-.5f,9,1.02f,.84f);
        for(int i=-18;i<=18;i++) m.Box(i*.12f,1.03f,-.73f,.108f,.056f,.32f,Ivory);
        for(int s=-1;s<=1;s+=2) Candles(s*2.7f,1.02f,-.73f,5);
        Lamp(At(0,3.6f,2),0x729bff,9,3.15f);
        Lamp(At(0,2.3f,10.45f),0xff9262,5,1.32f);
    }

    void Rose()
    {
        var palette = Glass[style];
        var pixels=new Color32[47*47];
        for(int x=-25;x<=25;x++)
        for(int y=-25;y<=25;y++)
        {
            float r=Mathf.Sqrt(x*x+y*y);
            if(r>25.5f) continue;
            float a=Mathf.Atan2(y,x);
            float px=x*.092f, py=5.92f+y*.092f;
            if(r>23.5f)
            {
                m.Box(px,py,-.42f,.093f,.093f,.23f,r<24.5f ? Brass : Edge);
                continue;
            }
            float petal = Mathf.Cos(12*a);
            int c = r<3.5f ? 5 : r<5 ? 6 : r<6 ? 0 :
                r<16 ? (petal<-.6f ? 0 : r<10 ? 4 : petal>.1f ? 6 : 2) :
                r<17 ? 5 : r<18 ? 0 : r<22 ? (Mathf.Cos(a*24)>.25f ? 4 : 2) :
                r<23 ? 5 : 0;
            m.Pane(px,py,-.485f,.084f,.084f,palette[c]);
            pixels[(y+23)*47+x+23]=CryptMesh.ColorOf(palette[c]);
        }
        halos.Halo(m.Point(0,5.92f,-.64f),2.38f,palette[3]);
        air.Project(root,m,true,pixels,8.85f,2.45f,1.18f);
    }
}
