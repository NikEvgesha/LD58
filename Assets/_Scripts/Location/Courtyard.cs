using System.Collections.Generic;
using UnityEngine;

internal sealed partial class CryptArchitecture
{
    public void Courtyard(Material stone, List<Mesh> meshes)
    {
        m = new CryptMesh(root);
        SurfaceSky();
        m.Finish("Moonrise over the firs", stone, meshes);

        m = new CryptMesh(root);
        m.Frame(Vector3.zero,Vector3.forward);
        m.Solid(0,-.18f,2.3f,18,.36f,14.84f);
        m.Box(0,-.14f,2.3f,18,.205f,14.84f,0x211f33);
        int[] slate = { 0x565675,0x464767,0x525372,0x535470,0x666183,0x4f4c6b };
        // Staggered bond paving, small chips at the corners and moss outside the footpath.
        for (int row=0; row<25; row++)
        {
            float z = 9.4f-row*.6f;
            for (int i=-10; i<=10; i++)
            {
                float x = i*.9f+(row%2)*.45f;
                float y = random.Next(9)*.001f;
                float w = .83f+random.Next(5)*.012f;
                m.Box(x,y-.052f,z,w,.1f,.573f,slate[random.Next(slate.Length)]);
                if (random.Next(3)==0)
                    m.Box(x-.18f,y-.001f,z-.276f,.28f,.004f,.022f,0x8388af);
                if (Mathf.Abs(x)<1.4f || random.Next(4)!=0) continue;
                for(int j=0;j<4;j++)
                    m.Box(x+.42f+j*.046f,.01f,z+.18f+random.Next(3)*.057f,.09f,
                        .033f+random.Next(4)*.019f,.11f,j%2==0 ? 0x445635 : 0x68773d,.28f);
            }
        }
        bays.Add((m.Finish("Wet slate",stone,meshes),new Vector3(0,0,5.5f)));

        m = new CryptMesh(root);
        void Fence(Vector3 mid,Vector3 normal,int count)
        {
            m.Frame(mid,normal);
            float width=count*.3f;
            m.Solid(0,1.5f,0,width,3,.35f);
            for(int j=0;j<2;j++)
                m.Box(0,.44f+j*.95f,-.13f,width,.16f,.15f,0x572f28,.26f);
            for(int i=0;i<count;i++)
            {
                bool tall=i%4==0;
                float x=(i+.5f)*.3f-width*.5f, h=(tall ? 1.84f : 1.58f)+random.Next(5)*.045f;
                float z=tall ? -.21f : 0;
                m.Box(x,h*.5f,z,.291f,h,.24f,i%2==0 ? 0x59302c : 0x442736,.27f);
                for(int j=0;j<4;j++)
                    m.Box(x,h+.032f+j*.064f,z,.29f-j*.069f,.065f,.25f-j*.052f,
                        j==0 ? 0x89575a : 0xb48775,.38f);
                if (tall)
                {
                    m.Box(x,1.39f,z-.132f,.076f,.076f,.037f,Brass,.5f);
                    m.Box(x,.15f,z,.34f,.3f,.33f,Edge);
                }
                if (random.Next(4)!=0 || mid.z>9 && Mathf.Abs(x)>width*.5f-.66f) continue;
                for(int j=0;j<8;j++)
                {
                    float px=x-.38f+j*.105f,pz=-random.Next(4,10)*.09f;
                    float h1=random.Next(2,8)*.052f;
                    m.Box(px,h1*.5f,pz,.135f,h1,.16f,j%2==0 ? 0x406341 : 0x688245,.4f);
                    if (j%3!=0) continue;
                    m.Box(px,h1,pz,.042f,.48f,.05f,0x78a254,.4f);
                    m.Box(px,h1+.23f,pz,.128f,.145f,.13f,0x813ccb,.72f);
                    m.Box(px,h1+.335f,pz,.083f,.096f,.094f,0xce80ff,.8f);
                }
            }
        }
        Fence(Vector3.back*4.65f,Vector3.back,60);
        for(int s=-1;s<=1;s+=2)
        {
            Fence(new Vector3(8.7f*s,0,2.5f),s*Vector3.right,49);
            Fence(new Vector3(5.67f*s,0,9.62f),Vector3.forward,21);
        }
        Brazier();
        Motes(SurfaceYard.Fire,1.2f,1.35f,1.2f,34);
        bays.Add((m.Finish("Palisade and travelling fire",stone,meshes),SurfaceYard.Ranger));

        void Brazier()
        {
            m.Frame(SurfaceYard.Fire,Vector3.forward);
            m.Solid(0,.32f,0,.68f,.64f,.68f);
            for (int i=0; i<4; i++) m.Box((i%2-.5f)*.47f,.2f,(i/2-.5f)*.47f,.085f,.4f,.085f,0x503d41);
            m.Box(0,.32f,0,.56f,.24f,.56f,0x542a30);
            for(int i=0;i<2;i++)
            {
                m.Box(0,.22f+i*.21f,0,.63f,.082f,.63f,0x746178);
                m.Box(0,.27f+i*.21f,0,.587f,.023f,.587f,Brass,.28f);
            }
            m.Box(0,.49f,0,.5f,.05f,.5f,0xff6921,1);
            for(int i=0; i<16; i++)
            {
                float x=(i%4-1.5f)*.107f, z=(i/4-1.5f)*.107f;
                float h=.16f+random.Next(6)*.04f-(x*x+z*z)*2.5f;
                m.Box(x,.5f+h*.5f,z,.106f,h,.106f,i%3==0 ? 0xffbf1b : 0xff6520,1,.057f);
                m.Box(x,.5f+h*.22f,z-.027f,.117f,h*.54f,.122f,0xffef73,1,.033f);
            }
            m.Box(0,.74f,0,.124f,.55f,.12f,0xffb61d,1,.062f);
            m.Box(.048f,1,0,.083f,.19f,.086f,0xff742e,1,.052f);
            for(int i=0;i<13;i++)
                m.Box(random.Next(-20,20)*.01f,1+i*.044f,random.Next(-20,20)*.01f,
                    .018f,.034f,.018f,0xffaf39,1,.1f);
            halos.Halo(m.Point(0,.69f,-.25f),1.23f,0xff6619);
            Lamp(m.Point(0,.83f,0),0xff7627,4.85f,2.45f,.076f);
            Lamp(m.Point(0,1.76f,-.64f),0xffb473,3.84f,.86f,.034f);
        }
    }

    void SurfaceSky()
    {
        // Each face of the horizon overlaps the next. The sky follows the same
        // stepped silhouette as the landscape, including a pixel moon and stars.
        for(int i=0;i<16;i++)
        {
            Vector3 normal=Quaternion.Euler(0,i*22.5f,0)*Vector3.forward;
            m.Frame(normal*29,normal);
            for(int j=0;j<34;j++)
            {
                var c=Color.Lerp(CryptMesh.ColorOf(0x5b62d4),CryptMesh.ColorOf(0x0c114a),Mathf.SmoothStep(0,1,j*.047f));
                Color32 band=c;
                m.Pane(0,j*1.1f,0,11.57f,1.12f,(band.r<<16)|(band.g<<8)|band.b);
            }
            for(int j=0;j<40;j++)
            {
                float x=random.Next(-54,55)*.1f, y=random.Next(48,281)*.1f;
                float r=random.Next(3,10)*.01f;
                m.Pane(x,y,-.26f,r,r,0xc1d4ff);
                if(j%9==0) m.Pane(x,y,-.27f,r*.57f,r*3.3f,0xf8edff);
            }
            for(int j=0;j<15;j++)
            {
                float x=random.Next(-48,49)*.1f, y=random.Next(7,16)*.64f;
                m.Pane(x,y,-.31f,random.Next(4,23)*.19f,.34f,0x4348a6);
            }
            for(int j=0;j<7;j++)
            {
                float x=(j-3)*1.06f+random.Next(-3,4)*.1f, h=random.Next(40,78)*.1f;
                float z=random.Next(12,18)*1.02f-29;
                var trunk=m.Point(x,0,z);
                if (trunk.z>8 && Mathf.Abs(trunk.x)<8.5f) continue;
                if (trunk.z>7 && trunk.x<0) h*=.74f;
                float w=h*.26f;
                m.Box(x,h*.32f,z,.24f,h*.64f,.23f,0x221c36,.89f);
                int green=j%2==0 ? 0x0c1d37 : 0x102542;
                for(int k=0;k<13;k++)
                {
                    float d=w*(1-k*.071f)*(k%3==0?1:.76f);
                    m.Box(x,h*(.28f+k*.06f),z,d,h*.066f,d*.62f,green,.89f);
                    m.Box(x,h*(.295f+k*.06f),z,d*.59f,h*.053f,d,green+0x041322,.88f);
                }
            }
        }
        // A second, more distant tree line fills the gap above the west fence.
        m.Frame(new Vector3(-14,0,17.7f),Vector3.forward);
        for(int t=-8;t<=6;t++)
        {
            float h=4.5f+Mathf.Sin(t*4.83f)*1.35f+(t%4==0 ? 1.55f : 0);
            for(int k=0;k<11;k++)
                m.Pane(t*1.15f,h*(.23f+.078f*k),.12f*(t%3),h*(.35f-.033f*k)*(k%3==0 ? 1 : .81f),
                    h*.082f,t%3==0 ? 0x182755 : 0x293875);
        }
        m.Frame(new Vector3(-14.1f,11.12f,19.3f),Vector3.forward);
        for(int i=-5;i<=5;i++)
        {
            float w=Mathf.Floor(Mathf.Sqrt(31-i*i))*.431f;
            m.Pane(0,i*.194f,0,w,.197f,0xfff3da);
        }
        halos.Halo(m.Point(0,0,-.3f),5.4f,0x9dcaff);
        halos.Halo(m.Point(0,0,-.3f),2.6f,0xffddb6);
        m.Box(0,42,0,160,1,160,0x0c114a,1);
    }
}
