using UnityEngine;

internal sealed partial class CryptArchitecture
{
    static readonly int[] Bindings = {
        0xb83338,0x14898b,0x813036,0xc47736,0x345596,0x5a823e,0x885888,0x962646,0x326185,0xb68d60
    };

    void Bookcase()
    {
        m.Box(0,2.96f,-.27f,2.37f,5.92f,.37f,Walnut);
        m.Solid(0,1.4f,-.31f,2.37f,2.8f,.56f);
        for(int s=-1;s<=1;s+=2)
        {
            m.Box(s*1.12f,2.96f,-.48f,.13f,5.92f,.37f,Oak);
            m.Box(s*1.12f,2.96f,-.67f,.036f,5.92f,.03f,Brass);
        }
        for(int row=0;row<13;row++)
        {
            float y=.18f+.46f*row;
            m.Box(0,y,-.39f,2.29f,.075f,.53f,Oak);
            m.Box(0,y,-.66f,2.24f,.021f,.018f,Brass);
            if(row==12) break;
            float x=-1.05f;
            while(x<.95f)
            {
                float width=random.Next(7,15)*.01f;
                float height=random.Next(21,39)*.01f;
                int color=Bindings[random.Next(Bindings.Length)];
                float front=random.Next(51,61)*-.01f;
                float mid=x+width*.5f;
                m.Box(mid,y+.04f+height/2,(front-.45f)/2,width-.006f,height,-.45f-front,color,.22f);
                m.Pane(mid,y+height,front-.002f,width-.017f,.017f,Gold,.52f);
                if (random.Next(3)!=0)
                    m.Pane(mid,y+.096f,front-.002f,width-.015f,.026f,Brass,.58f);
                x+=width;
            }
        }
        m.Box(0,5.91f,-.42f,2.39f,.25f,.69f,Oak);
        m.Box(0,.092f,-.39f,2.38f,.18f,.67f,Oak);
    }

    void Balustrade(float length)
    {
        m.Box(0,2.87f,-.97f,length,.18f,.95f,Oak);
        m.Box(0,2.81f,-1.45f,length,.05f,.068f,Gold);
        m.Box(0,3.69f,-1.42f,length,.1f,.14f,Oak);
        for(float x=-length/2+.13f;x<length/2;x+=.24f)
        {
            m.Box(x,3.28f,-1.41f,.056f,.72f,.059f,Brass);
            m.Box(x,3.23f,-1.41f,.098f,.138f,.098f,Oak);
        }
    }

    void Ladder()
    {
        for(int i=0;i<11;i++)
        {
            float h=.18f+i*.283f, z=-2.05f+i*.067f;
            for(int s=-1;s<=1;s+=2) m.Box(s*.32f,h,z,.098f,.31f,.14f,0xae6632);
            m.Box(0,h,z,.68f,.055f,.108f,Brass);
        }
        m.Solid(0,1.42f,-1.54f,.73f,2.84f,1.1f);
    }

    void Library()
    {
        // Clear cross aisle between both doors. The study and instrument are optional detours.
        Carpet(1.96f,5.92f,0x124348);
        for(int s=-1;s<=1;s+=2)
        {
            for(int i=0;i<3;i++)
            {
                m.Frame(At(s*HalfSpan,0,1.67f+2.38f*i),s*across);
                Bookcase();
            }
            m.Frame(At(s*HalfSpan,0,4.44f),s*across);
            Balustrade(7.9f);
            m.Frame(At(s*HalfSpan,0,s<0 ? 3.47f : 5.96f),s*across);
            Ladder();
            for(int i=0;i<2;i++)
            {
                m.Frame(At(s*(1.78f+i*2.38f),0,9),along);
                Bookcase();
            }
            m.Frame(At(s*3.03f,0,9),along);
            Balustrade(4.52f);
            m.Frame(At(s*2.55f,0,7.22f),along);
            Sconce(0);
        }
        m.Frame(origin,-along);
        Bookcase();
        m.Frame(origin,along);
        Chandelier(4.44f,4.55f,6.4f);
        m.Box(0,.56f,4.3f,3.12f,.125f,1.13f,Oak);
        m.Box(0,.46f,4.3f,3,.08f,1.04f,Brass);
        m.Solid(0,.31f,4.3f,3.12f,.62f,1.13f);
        for(int s=-1;s<=1;s+=2)
        {
            m.Box(s*1.28f,.24f,4.3f,.22f,.48f,.94f,Walnut);
            Candles(s*1.21f,.63f,4.09f,3);
            // Open illuminated manuscript.
            for(int i=0;i<6;i++)
            {
                float x=s*(.028f+i*.054f)-.32f, y=.676f+i*.014f;
                m.Box(x,y-.045f,4.06f,.055f,.03f,.49f,0x811e34);
                m.Box(x,y,4.06f,.054f,.067f,.43f,Ivory,.2f);
                for(int j=-3;j<=3;j++)
                    m.Box(x,y+.035f,4.06f+j*.042f,.046f,.005f,.013f,j==3 ? 0xaa3231 : Walnut);
            }
            for(int i=0;i<4;i++)
                m.Box(s*(.86f+i%2*.035f),.68f+i*.105f,4.61f,.44f,.1f,.33f,Bindings[2+i]);
        }
        m.Frame(At(0,0,7.17f),along);
        Orrery();
        Lamp(At(0,2,4),0xffad5b,6,1.55f,.04f);
        for(int s=-1;s<=1;s+=2) Lamp(At(3*s,2.1f,4.2f),0xffb773,6.5f,2.35f);
    }

    void Orrery()
    {
        Pillar(0,1.32f,1.07f);
        m.Box(0,.44f,0,1.23f,.88f,1.23f,Walnut);
        m.Box(0,.93f,0,1.36f,.11f,1.36f,Brass);
        m.Solid(0,1,0,1.36f,2,1.36f);
        m.Box(0,1.22f,0,.24f,.56f,.24f,Gold);
        // Three intersecting brass orbits and a luminous glass globe.
        for(int i=0;i<80;i++)
        {
            float a=i*Mathf.PI/40;
            float u=Mathf.Cos(a), v=Mathf.Sin(a);
            m.Box(u*1.52f,2.68f+v*1.52f,0,.13f,.13f,.14f,i%5==0 ? Ivory : Brass,.55f);
            m.Box(u*1.32f,2.68f+u*.58f,v,.115f,.12f,.11f,Gold,.55f);
            m.Box(u*.63f,2.68f+v*1.23f,u,.1f,.11f,.113f,Gold,.63f);
            if(i%10==0) m.Box(u*1.52f,2.68f+v*1.52f,-.09f,.195f,.195f,.19f,0x8affef,1);
        }
        for(int y=-6;y<=6;y++)
        for(int x=-6;x<=6;x++)
        {
            int r=42-x*x-y*y;
            if(r<=0) continue;
            int c=(y+x*2+15)%7<2 ? 0x1ea3ab : (x*x+y*y<14 ? 0x92fff4 : 0x42e6da);
            m.Box(x*.1f,2.68f+y*.1f,0,.1f,.1f,Mathf.Ceil(Mathf.Sqrt(r))*.2f,c,1);
        }
        halos.Halo(m.Point(0,2.68f,-.67f),1.78f,0x16e3eb);
        Lamp(m.Point(0,2.54f,-1.1f),0x28edff,5,3.6f);
    }

    void Cemetery()
    {
        for(int s=-1;s<=1;s+=2)
        {
            m.Frame(At(s*HalfSpan,0,4.5f),s*across);
            Ossuary();
            for(int row=0;row<4;row++)
            {
                float z=1.23f+row*2.18f;
                m.Frame(At(s*(HalfSpan-.37f),0,z),s*across);
                Pillar(0,0,.65f);
                m.Solid(0,1,0,.73f,2,.73f);
                for(int i=0;i<8;i++)
                {
                    float h=random.Next(4,27)*.1f;
                    m.Box(i*.25f-.92f,4.5f-h/2,-.32f,.095f,h,.14f,0x2c533e);
                    for(int j=0;j<3;j++)
                        m.Box(i*.25f-.92f,4.5f-h+random.Next(1,8)*.046f,-.43f,.18f,.11f,.14f,0x458051);
                }
            }
            for(int row=0;row<3;row++)
            for(int col=0;col<2;col++)
            {
                m.Frame(At(s*(1.84f+col*2),0,3.3f+row*1.91f+col*.38f),along);
                Grave((row+col)%2==0);
            }
            m.Frame(At(3.78f*s,0,9),along);
            Ossuary();
            m.Frame(origin,along);
            for(int i=0;i<18;i++)
            {
                float x=s*(1.49f+i*.21f);
                float y=1.02f+.21f*Mathf.Cos(i*.72f);
                m.Box(x,y*.5f,2.34f,.054f,y,.054f,Black);
                m.Box(x,y,2.34f,.105f,.13f,.105f,Edge);
                m.Box(x,y+.12f,2.34f,.049f,.13f,.049f,Edge);
            }
            m.Box(3.3f*s,.58f,2.34f,3.66f,.044f,.07f,Black);
            m.Solid(3.3f*s,.47f,2.34f,3.66f,.94f,.09f);
            m.Box(s*1.42f,.55f,2.34f,.22f,1.1f,.22f,Stone);
            m.Box(s*1.42f,1.13f,2.34f,.31f,.1f,.31f,Edge);
            Candles(s*1.42f,1.19f,2.34f,2);
            for(int i=0;i<18;i++)
                m.Box(s*1.13f,.013f,2.51f+i*.34f,.14f,.055f,.32f,0x627071);
            Lamp(At(s*2.5f,1.9f,4.25f),0x47cedf,6.8f,2.9f);
        }
        for(int i=0;i<65;i++)
        {
            float x=random.Next(-47,48)*.1f, y=random.Next(3,35)*.1f, z=random.Next(27,84)*.1f;
            m.Box(x,y,z,.035f,.04f,.035f,0xafffff,1,.094f);
            halos.Halo(At(x,y,z),.16f,0x48cad6);
        }
        m.Frame(At(0,0,7.6f),along);
        Angel();
        m.Frame(origin,-along);
        Ossuary();
    }

    void Grave(bool cross)
    {
        int stone=random.Next(2)==0 ? 0x71818a : 0x535e66;
        m.Box(0,.11f,0,1.1f,.22f,1.55f,0x414c52);
        m.Box(0,.23f,0,1,.1f,1.47f,stone);
        m.Solid(0,.47f,0,1.08f,.94f,1.53f);
        m.Box(0,.69f,.51f,.79f,.82f,.23f,stone);
        m.Box(0,1.13f,.51f,.59f,.13f,.23f,stone);
        m.Box(0,1.23f,.51f,.39f,.09f,.22f,stone);
        for(int i=0;i<3;i++) m.Box(0,.46f+.061f*i,.386f,.42f-i*.058f,.025f,.021f,Black);
        m.Box(0,.92f,.386f,.07f,.39f,.041f,Black);
        m.Box(0,.993f,.386f,.28f,.068f,.041f,Black);
        if(cross)
        {
            m.Box(0,1.52f,.51f,.16f,.7f,.16f,Edge);
            m.Box(0,1.63f,.51f,.54f,.15f,.16f,Edge);
            Candles(-.31f,.28f,-.5f,2);
        }
        for(int i=0;i<20;i++)
        {
            float x=random.Next(2)==0 ? -.51f : .51f, z=random.Next(-7,8)*.1f;
            m.Box(x,.2f,z,.14f,random.Next(2,7)*.087f,.14f,random.Next(2)==0 ? 0x518444 : 0x2b573b);
        }
    }

    void Angel()
    {
        m.Box(0,.26f,-.21f,2.19f,.52f,2.14f,Stone);
        m.Box(0,.54f,-.21f,2.32f,.11f,2.22f,Edge);
        // Keep the line of sight to the totem clear above the front lip.
        m.Solid(0,.2975f,-.21f,2.32f,.595f,2.22f);
        m.Solid(0,1.92f,0,1.16f,2.66f,.97f);
        int marble=0x596884, light=0x899ab0;
        for(int i=0;i<10;i++)
            m.Box(0,.705f+i*.18f,0,1.13f-i*.057f,.18f,.84f-i*.028f,marble);
        m.Box(0,2.65f,0,.96f,.62f,.69f,marble);
        m.Box(0,3.36f,0,.73f,.82f,.74f,light);
        m.Box(0,3.27f,-.34f,.51f,.57f,.16f,0x202c44);
        m.Box(0,3.75f,-.17f,.49f,.16f,.58f,light);
        for(int s=-1;s<=1;s+=2)
        {
            Candles(s*.88f,.6f,-1,3);
            m.Box(s*.12f,3.32f,-.431f,.064f,.056f,.026f,0x87ffff,1);
            m.Box(s*.47f,2.51f,-.22f,.29f,.79f,.65f,light);
            m.Box(s*.29f,2.26f,-.49f,.52f,.28f,.31f,marble);
            for(int j=0;j<6;j++)
                m.Box(s*(.17f+j*.052f),1.5f-j*.088f,-.39f,.071f,1.65f-j*.18f,.12f,light);
            // Swept feathers are offset in depth so the wings read in profile too.
            for(int i=0;i<14;i++)
            {
                float x=s*(.53f+i*.163f), y=2.93f+i*.094f, height=1.22f+Mathf.Sin(i*.32f)*.65f;
                m.Box(x,y-height/2,.29f,.166f,height,.39f,marble);
                m.Box(x,y-height*.45f,.043f,.145f,height*.87f,.14f,i%2==0 ? light : marble);
                m.Box(x,y-.14f,-.069f,.164f,.33f,.18f,light);
            }
        }
        m.Box(0,2.09f,-.62f,.105f,1.69f,.1f,Gold,.55f);
        m.Box(0,2.48f,-.64f,.72f,.113f,.11f,Gold,.6f);
        for(int i=0;i<56;i++)
        {
            float a=i*Mathf.PI/28;
            m.Box(.86f*Mathf.Cos(a),3.45f+.86f*Mathf.Sin(a),.53f,.105f,.105f,.09f,0x8bfcff,1);
            if(i%2==0)
                m.Box(1.08f*Mathf.Cos(a),3.45f+1.08f*Mathf.Sin(a),.55f,.058f,.058f,.074f,0xbefaff,1);
        }
        Lamp(m.Point(0,3.14f,-1.65f),0x87befb,5.6f,1.86f);
        halos.Halo(m.Point(0,3.44f,.32f),2.2f,0x34ceff);
    }
}
