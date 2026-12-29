using System.Collections.Generic;
using UnityEngine;

internal sealed partial class CryptArchitecture
{
    // The two faces of the arch and the rock behind them are all on the north
    // edge of the yard. The middle stays clear right up to the descent trigger.
    public void SurfaceCave(Material stone, List<Mesh> meshes)
    {
        var cliff = new GameObject("Cave of the green seal").transform;
        cliff.SetParent(root, false);
        var rock = new CryptMesh(cliff);
        rock.Frame(Vector3.zero, Vector3.forward);
        var rng = new System.Random(1549);
        int[] basalt = { 0x31335a, 0x454573, 0x383c6b, 0x494f81, 0x3a4075, 0x323463 };
        int[] leaves = { 0x385431, 0x638239, 0x506c32, 0x334c32, 0x506737 };

        void Ivy(float x, float top, float z, int length)
        {
            for (int i=-2; i<=2; i++)
            {
                int count = i == 0 ? length : rng.Next(1, 2 + length/(1+Mathf.Abs(i)));
                float px=x+i*.155f;
                for (int j=0; j<count; j++)
                {
                    float t=px+(j/3%2 == 0 ? 0 : .048f);
                    float y=top-.157f*j;
                    rock.Box(t,y,z+.29f,.165f,.165f,.86f,leaves[rng.Next(leaves.Length)],.67f);
                    if (j==0) rock.Box(t,y+.085f,z,.165f,.035f,.27f,0x7c9f52,.85f);
                    else if (rng.Next(4)==0) rock.Box(t+.09f,y-.04f,z-.112f,.148f,.14f,.11f,0x699544,.6f);
                }
            }
        }

        // Overlapping columns form a craggy profile, with gaps between the tops
        // of the left-hand pines for the sky to show through.
        void Ridge(float x, float width, float top, float z, float baseY=0)
        {
            float y=baseY;
            while (y<top)
            {
                float h=Mathf.Min(top-y, rng.Next(8,18)*.1f);
                float face=z+rng.Next(0,4)*.105f;
                float w=width+rng.Next(1,4)*.056f;
                int shade=basalt[rng.Next(basalt.Length)];
                rock.Box(x,y+h*.5f,face+1.75f,w,h+.02f,3.5f,shade,.56f);
                rock.Box(x,y+h-.046f,face-.012f,w,.114f,.112f,0x53619a,.57f);
                if (h>.7f)
                    rock.Box(x-w*.28f,y+.61f*h,face-.03f,.2f,h*.72f,.1f,shade,.34f);
                y+=h;
            }
        }
        Ridge(-.86f,1.75f,7.08f,10.93f,5.25f);
        Ridge(.86f,1.75f,7.75f,10.87f,5.25f);
        Ridge(-2.23f,1.17f,6.61f,10.3f);
        Ridge(-3.21f,1.14f,5f,10.06f);
        Ridge(-4.22f,1.24f,4.1f,10.38f);
        Ridge(-5.44f,1.4f,2.92f,9.98f);
        Ridge(-6.61f,1.25f,2.41f,10.63f);
        Ridge(-7.94f,1.68f,2.13f,10.38f);
        Ridge(2.16f,1.04f,6.95f,10.28f);
        Ridge(3.21f,1.26f,6.28f,10.13f);
        Ridge(4.37f,1.41f,6.7f,10.37f);
        Ridge(5.55f,1.24f,5.4f,10.31f);
        Ridge(6.81f,1.56f,4.88f,10.46f);
        Ridge(8.39f,1.85f,3.09f,10.38f);
        Ivy(-1.45f,6.11f,10.55f,4);
        Ivy(-2.71f,5.05f,10.03f,9);
        Ivy(-4.12f,4.14f,10.38f,5);
        Ivy(-5.75f,2.96f,10.12f,4);
        Ivy(2.34f,5.75f,10.19f,8);
        Ivy(3.06f,5.98f,10.14f,9);
        Ivy(4.95f,5.38f,10.32f,6);
        Ivy(.67f,6.46f,10.9f,4);

        void Pine(float x, float y, float z, float scale)
        {
            rock.Box(x,y+scale*1.66f,z,.23f*scale,scale*3.4f,.23f*scale,0x211e36,.52f);
            for(int j=0;j<10;j++)
            {
                float r=scale*(1.54f-j*.138f+(j%2==0 ? 0 : -.29f));
                float py=y+scale*(.85f+j*.33f);
                int green=j%2==0 ? 0x173648 : 0x0e273b;
                rock.Box(x,py,z,r*1.16f,.46f*scale,r*.81f,green,.58f);
                rock.Box(x,py,z,r*.7f,.46f*scale,r*1.18f,green,.53f);
            }
        }
        Pine(-6.57f,1.96f,11.67f,.92f);
        Pine(-5.31f,2.42f,11.43f,.78f);
        Pine(-3.96f,3.8f,11.54f,1.05f);
        Pine(3.38f,5.8f,12.03f,.98f);

        // The opening is a stepped lancet with two archivolts and a crown.
        // The black lining recedes beyond the threshold and hides the sky.
        rock.Box(0,1.53f,16.66f,4.55f,6.2f,.38f,0x040613,.9f);
        rock.Box(0,4.48f,13.62f,4.58f,.73f,6.65f,0x0b0e22,.77f);
        for(int s=-1;s<=1;s+=2)
        {
            rock.Box(s*2.12f,2.75f,10.62f,.98f,5.5f,.86f,0x1e2542,.35f);
            rock.Box(s*2f,1.73f,13.69f,.57f,5.05f,6.78f,0x0b1020,.68f);
            rock.Solid(s*2.24f,2.32f,10.73f,1.37f,4.64f,2.46f);
            rock.Solid(s*2.18f,1.1f,9.43f,.85f,2.2f,.85f);
            for(int i=0;i<5;i++)
            {
                float z=10.69f+i*1.22f;
                float x=s*(1.71f-i*.064f);
                rock.Box(x,1.07f,z,.28f,3.34f,.36f,0x142437,.42f);
                rock.Box(x,.23f,z,.41f,1.04f,.44f,0x174143,.43f);
                rock.Box(x-s*.215f,.41f,z,.04f,.4f,.09f,0x247768,.59f);
            }
            for (int j=0;j<6;j++)
                rock.Box(1.743f*s,.19f+j*.382f,10.08f,.329f,.369f,.64f,
                    j%2==0 ? 0x434967 : 0x383f5c,.59f);
            for (int j=0;j<15;j++)
            {
                float x=(j+.5f)*.109f, t=1-x/1.635f;
                float y=2.13f+1.86f*Mathf.Sqrt(t);
                rock.Box(s*x,(5.54f+y)*.5f,10.81f,.112f,5.54f-y,1.14f,0x20233f,.58f);
                rock.Box(s*x,(4.42f+y)*.5f,13.36f,.112f,4.42f-y,5.95f,0x0b1225,.64f);
                rock.Box(s*x,y+.13f,10.035f,.109f,.36f,.77f,0x344465,.6f);
                rock.Box(s*x,y+.18f,9.745f,.107f,.269f,.29f,
                    j%3==0 ? 0x505981 : 0x454f76,.7f);
                rock.Box(s*x,y+.325f,9.69f,.109f,.046f,.13f,0x6779a0,.66f);
            }
            // Outer tracery climbs in two runs to the pointed central crown.
            for(int j=0;j<17;j++)
            {
                float x=(j+.5f)*.114f;
                float y=j<7 ? 5.59f-j*.138f : 4.74f-(j-7)*.142f;
                rock.Box(s*x,y,9.99f,.115f,.32f,.55f,0x323b5b,.54f);
                rock.Box(s*x,y+.102f,9.74f,.115f,.116f,.27f,0x5a6f98,.79f);
                rock.Box(s*x,y-.132f,9.71f,.112f,.053f,.19f,0x1b1d33,.53f);
            }
            float px=s*2.18f;
            rock.Box(px,2,9.87f,.48f,3.99f,.59f,0x39416c,.6f);
            rock.Box(px,2.23f,9.54f,.22f,2.22f,.14f,0x49567e,.64f);
            for(int j=0;j<3;j++)
            {
                float h=1.53f+j*1.15f;
                rock.Box(px,h,9.82f,.57f,.16f,.79f,0x59628d,.56f);
                rock.Box(px,h-.106f,9.82f,.51f,.056f,.72f,0x2b3157,.69f);
            }
            for(int j=0;j<5;j++)
                rock.Box(px,3.96f+j*.087f,9.82f,.55f-j*.107f,.09f,.62f-j*.1f,0x6372a1,.7f);

            // Cut-stone pedestals and warm lanterns flank the path.
            rock.Box(px,.48f,9.45f,.64f,.96f,.61f,0x4b4b6b,.54f);
            rock.Box(px,.133f,9.45f,.82f,.266f,.78f,0x414360,.54f);
            rock.Box(px,1.02f,9.45f,.81f,.19f,.79f,0x676489,.51f);
            rock.Box(px,1.12f,9.45f,.63f,.056f,.63f,Brass,.74f);
            rock.Box(px,1.39f,9.34f,.302f,.35f,.302f,0xffc13b,1);
            rock.Box(px,1.36f,9.34f,.31f,.21f,.31f,0xffe57d,1);
            rock.Box(px,1.35f,9.34f,.11f,.18f,.32f,0xfffadb,1);
            for(int k=-1;k<=1;k+=2)
            {
                rock.Box(px,1.387f+k*.19f,9.34f,.44f,.077f,.44f,0x483135,.77f);
                rock.Box(px+k*.17f,1.39f,9.17f,.046f,.36f,.046f,0x845237,.86f);
            }
            rock.Box(px,1.65f,9.34f,.2f,.11f,.22f,0x804b30,.72f);
            rock.Box(px,1.733f,9.34f,.08f,.074f,.09f,Gold,.7f);
            var flame = new Vector3(px,1.43f,9.01f);
            Lamp(flame,0xff883b,3.2f,3.9f,.044f);
            halos.Halo(flame,.99f,0xff6608);
            halos.Halo(flame,.44f,0xffc650);
        }

        // Four faceted quadrants of the green seal, repeated on the steps.
        for(int j=-8;j<=8;j++)
        {
            float y=4.48f+j*.068f;
            float w=(8.6f-Mathf.Abs(j))*.046f;
            rock.Box(0,y,9.6f,2*w+.16f,.071f,.23f,0x101c26,.82f);
            rock.Box(0,y,9.45f,2*w+.052f,.07f,.15f,0x2ea76d,.92f);
            rock.Box(0,y,9.35f,2*w,.069f,.11f,0x03ff5f,1);
            rock.Box(0,y,9.264f,w*1.27f,.069f,.09f,j<0 ? 0x42ff89 : 0xafffca,1);
            rock.Box(-w*.3f,y,9.201f,w*.61f,.069f,.065f,j<0 ? 0xc8ffe1 : 0x6effa4,1);
        }
        var emerald = new Vector3(0,4.48f,9.11f);
        Lamp(emerald,0x2aff79,3.62f,2.64f);
        halos.Halo(emerald,1.36f,0x08ff57);
        halos.Halo(emerald,.78f,0x17ff75);
        rock.Solid(0,-.14f,10.6f,3.55f,.28f,2.02f);
        for(int j=0;j<12;j++)
        {
            // Shallow first treads remain visible at eye height across the courtyard.
            float y=-Mathf.Max(0,j-3)*.022f - Mathf.Max(0,j-8)*.164f;
            float z=9.9175f+.455f*j;
            rock.Box(0,y-.105f,z,3.4f,.23f,.446f,0x193142,.57f);
            rock.Box(0,y+.018f,z,.24f,.02f,.26f,j<4 ? 0x16ab78 : 0x126958,.81f);
            for(int s=-1;s<=1;s+=2)
                rock.Box(s*.83f,y+.012f,z-.172f,1.3f,.014f,.058f,0x176053,.54f);
        }
        Lamp(new Vector3(0,.83f,10.46f),0x10ff89,3.55f,2.45f);
        // A trail of embers just above the steps makes the dark opening feel deep.
        for(int i=0;i<57;i++)
        {
            var mote=new Vector3(rng.Next(-132,133)*.01f,rng.Next(12,197)*.01f,10.8f+rng.Next(44)*.1f);
            float r=.01f+rng.Next(3)*.006f;
            rock.Box(mote.x,mote.y,mote.z,r,r,r,0x4af9b1,.83f,.094f);
            if (i%8==0) halos.Halo(mote,.19f,0x1e9158);
        }
        bays.Add((rock.Finish("The green seal",stone,meshes),new Vector3(0,1.16f,10)));
    }
}
