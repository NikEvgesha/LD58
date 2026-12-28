using UnityEngine;

internal sealed partial class CryptArchitecture
{
    static readonly int[] Coins = { 0xc57816,0xe5911b,0xf4b420,0xffcd48,0xeea52c,0xebbe4d };

    void Treasury()
    {
        Carpet(0,7.8f,0x5c0d24);
        for(int s=-1;s<=1;s+=2)
        {
            m.Frame(At(s*3.77f,0,9),along);
            Banner();
            m.Frame(At(s*3.66f,0,0),-along);
            Window(1);
            for(int i=0;i<3;i++)
            {
                float z=1.58f+i*2.87f;
                m.Frame(At(s*HalfSpan,0,z),s*across);
                Banner();
                for(int p=-1;p<=1;p+=2)
                {
                    Pillar(p*1.33f,-.23f,.44f);
                    m.Box(p*1.33f,2.1f,-.45f,.088f,3.47f,.088f,Gold,.48f);
                    m.Solid(p*1.33f,1,-.23f,.55f,2,.55f);
                }
                m.Frame(At(s*(3.7f+i%2*.31f),0,z),along);
                Hoard(i==1 ? 5 : 6);
            }
            m.Frame(At(s*1.84f,0,6.94f),along);
            Hoard(5);
            m.Frame(origin,along);
            for(int i=0;i<95;i++)
            {
                float x=s*random.Next(11,42)*.1f, z=random.Next(8,79)*.1f;
                m.Box(x,.023f,z,.114f,.044f,.105f,Coins[random.Next(Coins.Length)],.56f);
            }
            m.Frame(At(s*2.13f,0,2.75f),along);
            m.Box(0,.32f,0,.48f,.64f,.48f,Walnut);
            m.Box(0,.66f,0,.63f,.07f,.62f,Brass);
            m.Solid(0,.35f,0,.63f,.7f,.62f);
            Candles(0,.7f,0,4);
            Lamp(At(s*2.64f,2.3f,5.2f),0xffb741,6.3f,2.46f);
        }
        m.Frame(At(0,0,5.65f),along);
        m.Solid(0,.39f,0,.83f,.78f,.83f);
        m.Box(0,.32f,0,.55f,.64f,.55f,Walnut);
        m.Box(0,.685f,0,.82f,.123f,.82f,Gold,.55f);
        m.Box(0,.75f,0,.79f,.05f,.79f,0x901832);
        m.Box(0,.141f,0,.74f,.24f,.74f,Brass);
        for(int s=-1;s<=1;s+=2)
            m.Box(s*.22f,.362f,-.28f,.039f,.52f,.04f,Gold,.45f);
        m.Frame(At(0,0,9),along);
        VaultDoor();
        m.Frame(origin,along);
        Chandelier(4.57f,4.59f,6.4f);
        Lamp(At(0,1.83f,6.9f),0xff7041,5.7f,2.68f);
    }

    void Hoard(int radius)
    {
        // Stepped mounds of coins. The loose coins on the aisle are only trim.
        m.Solid(0,.46f,0,radius*.34f,.92f,radius*.34f);
        for(int i=-radius;i<=radius;i++)
        for(int j=-radius;j<=radius;j++)
        {
            float r=Mathf.Sqrt(i*i+j*j);
            if (r>radius+.39f) continue;
            float x=i*.205f, z=j*.205f;
            float h=(radius-r)*.176f+random.Next(1,6)*.063f;
            m.Box(x,h/2,z,.204f,h,.204f,Coins[random.Next(Coins.Length)],.72f);
            m.Box(x,h,z,.193f,.046f,.193f,Gold,.84f);
            int n=random.Next(9);
            if(n==1) Jewel(x,h+.035f,z);
            if(n==2) m.Box(x,h+.055f,z,.33f,.1f,.15f,0xffdc56,.7f);
        }
    }

    void Jewel(float x,float y,float z)
    {
        int hue = random.Next(4) switch { 0=>0xe71943, 1=>0x18d0a8, 2=>0x316eff, _=>0xc754ff };
        m.Box(x,y+.064f,z,.142f,.123f,.142f,hue,.96f);
        m.Box(x,y+.143f,z,.096f,.052f,.096f,hue,1);
        m.Box(x-.026f,y+.149f,z-.052f,.041f,.042f,.018f,Ivory,1);
    }

    void VaultDoor()
    {
        m.Solid(0,1.5f,-.52f,4.95f,3,1);
        for(int i=-21;i<=21;i++)
        {
            float height=Mathf.Round(Mathf.Sqrt(21.5f*21.5f-i*i))*.26f;
            m.Box(i*.13f,2.96f,-.46f,.13f,height,.27f,0x322331);
        }
        for(int i=0;i<96;i++)
        {
            float a=i*Mathf.PI/48;
            float u=Mathf.Cos(a), v=Mathf.Sin(a);
            void Tile(float r,float size,float depth,int color,float glow)
            {
                m.Box(u*r,2.96f+v*r,depth,size,size,.133f,color,glow);
            }
            Tile(2.62f,.25f,-.59f,Brass,.51f);
            Tile(2.29f,.19f,-.65f,Gold,.71f);
            Tile(1.67f,.14f,-.66f,Brass,.7f);
            Tile(.91f,.11f,-.82f,Gold,.58f);
            if(i%4==0)
            {
                Tile(2.61f,.109f,-.732f,Ivory,.83f);
                Tile(2,.16f,-.731f,Gold,.4f);
            }
            if(i%12!=0) continue;
            for(int k=0;k<8;k++) Tile(1.02f+.141f*k,.212f,-.781f,Brass,.57f);
            Tile(1.67f,.29f,-.9f,Gold,.65f);
            Tile(1.67f,.15f,-1,0x661627,.63f);
        }
        for(int y=-5;y<=5;y++)
        {
            float w=(6-Mathf.Abs(y))*.245f;
            m.Box(0,2.96f+y*.134f,-.91f,w+.13f,.145f,.14f,Gold,.81f);
            m.Box(0,2.96f+y*.134f,-1.02f,w,.135f,.25f,y>=0 ? 0xfd2651 : 0xba0d32,1);
        }
        m.Box(-.18f,3.17f,-1.16f,.14f,.14f,.05f,0xffd7a3,1);
        halos.Halo(m.Point(0,2.96f,-1.2f),1.34f,0xde1740);
    }
}
