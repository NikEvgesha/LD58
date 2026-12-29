using System.Collections.Generic;
using UnityEngine;

internal sealed partial class CryptArchitecture
{
    // Rotate the whole shop, including the collision boxes, around the sill.
    // The shopkeeper stands on the other side at (0, 0, .86).
    public void SurfaceShop(Vector3 front, Vector3 inward, Material stone, List<Mesh> meshes)
    {
        var house = new GameObject("The Briar Rose").transform;
        house.SetParent(root, false);
        house.SetPositionAndRotation(front, Quaternion.LookRotation(inward));
        var shop = new CryptMesh(house);
        shop.Frame(Vector3.zero,Vector3.forward);
        shop.Solid(0,1.7f,1.86f,5.56f,3.4f,3.88f);
        shop.Solid(0,.45f,-.24f,4.6f,.9f,.38f);

        const int beam = 0x703422, trim = 0xb16037;
        shop.Box(0,.05f,1.87f,5.44f,.1f,3.8f,Walnut);
        shop.Box(0,2.42f,1.85f,5.44f,.2f,3.88f,Walnut);
        for(int i=0; i<11; i++)
        {
            float y=.117f+i*.23f;
            int plank = i%3==0 ? 0x663425 : 0x5e2c24;
            shop.Box(0,y,3.67f,5.5f,.226f,.26f,plank,.29f);
            for(int s=-1;s<=1;s+=2)
            {
                shop.Box(s*2.62f,y,1.84f,.262f,.226f,3.68f,plank,.33f);
                shop.Box(s*2.43f,y,.06f,.61f,.226f,.21f,plank,.38f);
            }
        }
        shop.Box(0,2.42f,-.05f,5.65f,.23f,.32f,beam,.39f);
        shop.Box(0,2.327f,-.22f,4.61f,.05f,.03f,trim,.57f);
        for(int s=-1;s<=1;s+=2)
        {
            float x=s*2.13f;
            shop.Box(x,1.2f,-.02f,.26f,2.4f,.31f,beam,.41f);
            shop.Box(x,.22f,-.01f,.35f,.44f,.41f,Walnut,.44f);
            shop.Box(x,2.31f,-.08f,.34f,.12f,.4f,trim,.53f);
            for(int i=0;i<8;i++)
                shop.Box(x-s*(.12f+i*.081f),1.69f+i*.082f,.02f,.125f,.285f,.21f,trim,.48f);
            shop.Box(s*2.63f,1.22f,3.66f,.31f,2.44f,.33f,beam,.38f);
            shop.Box(s*2.63f,1.22f,.05f,.31f,2.44f,.33f,beam,.38f);
            shop.Box(s*2.67f,.17f,1.85f,.35f,.34f,3.85f,Edge,.51f);
        }
        ShopRoof(shop);
        ShopRose(shop);
        ShopBell(shop);
        ShopShelves(shop);
        ShopCounter(shop);
        ShopSupplies(shop);

        Vector3 P(float x,float y,float z) => house.TransformPoint(x,y,z);
        for(int i=0;i<3;i++)
        {
            float x=1.6f+.15f*i, z=-.19f+.045f*(i%2);
            float height=i==1 ? .29f : .15f+.035f*i, top=.94f+height;
            shop.Box(x,.925f,z,.147f,.03f,.143f,Gold,.71f);
            shop.Box(x,.94f+height/2,z,.1f,height,.1f,Ivory,.62f);
            shop.Box(x,top+.062f,z,.071f,.109f,.07f,0xff7216,1,.014f);
            shop.Box(x,top+.045f,z,.074f,.066f,.074f,0xfffabc,1,.012f);
            shop.Box(x+.01f,top+.13f,z,.035f,.056f,.035f,0xffb12c,1,.022f);
            halos.Halo(P(x,top+.074f,z-.05f),.38f,0xff882c);
        }
        Lamp(P(1.75f,1.27f,-.38f),0xff8c25,2.6f,1.55f,.08f);
        ShopLamp(shop,1.15f,1.99f,.18f);
        ShopLamp(shop,-1.76f,1.115f,-.16f);
        foreach(var p in new[]{P(1.15f,1.99f,.18f), P(-1.76f,1.115f,-.16f)})
        {
            halos.Halo(p-inward*.148f,.51f,0xff9b28);
            Lamp(p-inward*.16f,0xffa03c,3.85f,2.7f,.05f);
        }
        Lamp(P(-.35f,1.92f,-1.1f),0xffba6a,5.55f,1.46f,.018f);
        Lamp(P(-1.6f,3.2f,-2.8f),0xff9358,4.45f,1.64f);
        Lamp(P(.6f,1.97f,1.6f),0xff8732,4.5f,1.48f,.03f);
        bays.Add((shop.Finish("Timber and stained glass",stone,meshes),front));
    }

    static void ShopRoof(CryptMesh shop)
    {
        // Each run of tiles has a visibly darker, overlapping underskirt.
        int[] tiles = {0x9f2a49,0x86254b,0x902842,0xa33147,0x782246};
        for(int s=-1;s<=1;s+=2)
        for(int i=0;i<16;i++)
        {
            float x=s*(3.1f-.2f*i);
            float y=2.43f + .17f*i + Mathf.Max(i-5,0)*.054f;
            if (i>1)
            {
                float h=y-2.43f;
                shop.Box(x,2.43f+h/2,1.91f,.201f,h,3.78f,i%2==0 ? 0x743527 : 0x642d23,.45f);
            }
            shop.Box(x,y,-.13f,.24f,.28f,.32f,0x542333,.66f);
            shop.Box(x,y+.025f,-.326f,.21f,.16f,.12f,0x97472b,.55f);
            shop.Box(x,y+.13f,1.67f,.24f,.28f,5.12f,0x571e3e,.72f);
            for(int j=0;j<10;j++)
            {
                int tile = tiles[(j*7+i*3+i/3)%tiles.Length];
                shop.Box(x+s*.023f,y+.215f,-.65f+j*.516f,.259f,.212f,.509f,tile,.72f);
                shop.Box(x+s*.13f,y+.152f,-.65f+j*.516f,.056f,.06f,.502f,0x66193a,.57f);
            }
            shop.Box(x,y+.21f,-.935f,.232f,.198f,.095f,tiles[(i+3)%tiles.Length],.8f);
        }
        shop.Box(0,5.82f,1.68f,.32f,.29f,5.45f,0x6e263b,.74f);
        shop.Box(0,5.95f,1.68f,.21f,.09f,5.51f,0xc15b43,.65f);
        shop.Box(1.66f,4.03f,2.44f,.58f,2.01f,.57f,0x654049,.76f);
        shop.Box(1.66f,5.04f,2.44f,.74f,.16f,.72f,0x50334a,.73f);
        shop.Box(1.66f,5.16f,2.44f,.65f,.082f,.65f,0xa95f48,.71f);
    }

    static void ShopRose(CryptMesh shop)
    {
        // Individual glass pieces sit in a dark lead bed. The flower remains
        // legible from the far gate, where the whole window is only a few pixels.
        string[] rose =
        {
            ".........#######.........",
            ".......##bbbbbbb##.......",
            "......#bbb#bbb#bbb#......",
            ".....#bbbb#####bbbb#.....",
            "....#bbb##ppppp##bbb#....",
            "...#bbb#prrrrrrrp#bbb#...",
            "..#bb##prrr###rrrp##bb#..",
            "..#b#ppprr#ppp#rrrpp#b#..",
            ".#bb#prrr#pryr#rrrrr#bb#.",
            ".#bb#prrr#prrr#rrrrd#bb#.",
            "#bbbb#prrr####rrrrd#bbbb#",
            "#bbbb#dprrrrrrrpppd#bbbb#",
            "#b###b#ddppppppddd#b###b#",
            "##llg##ddddddddddd##gll##",
            "#b#llgg###########ggll#b#",
            "#bb#llggg#bb#bb#gggll#bb#",
            "#bbc##gggg#b#b#gggg##cbb#",
            "#ccccc####gg#gg####ccccc#",
            "#ccccc#ccc#####ccc#ccccc#",
            "#ccccc#ccccc#ccccc#ccccc#"
        };
        const float unit=.067f;
        for(int y=0;y<rose.Length;y++)
        {
            int start=rose[y].IndexOf('#');
            float py=2.6f+(rose.Length-1-y)*unit;
            shop.Box(0,py,-.081f,(25-2*start)*unit+.205f,unit+.003f,.25f,Walnut,.64f);
            shop.Box(0,py,-.216f,(25-2*start)*unit,unit+.001f,.033f,0x241625,.8f);
            for(int x=start;x<25-start;x++)
            {
                int tint = rose[y][x] switch
                {
                    'b'=>((x+y)%5==0 ? 0xa4bcff : 0x7997ff), 'c'=>0xc3ddff,
                    'p'=>0xff8b97,'r'=>0xff3548,'d'=>0xbc193d,'y'=>0xffd580,
                    'l'=>0xc4fe5f,'g'=>0x74c449, _=>0
                };
                if(tint!=0) shop.Pane((x-12)*unit,py,-.235f,unit-.001f,unit-.001f,tint);
            }
        }
        shop.Box(0,2.54f,-.156f,2.12f,.105f,.34f,0x9c4932,.52f);
        shop.Box(0,2.54f,-.328f,1.94f,.028f,.036f,Gold,.58f);
    }

    static void ShopBell(CryptMesh shop)
    {
        const float x=-1.49f, z=-1.13f;
        shop.Box(x,2.78f,-.14f,.19f,.58f,.27f,Brass,.65f);
        shop.Box(x,2.95f,-.73f,.126f,.133f,1.04f,0xe38a34,.68f);
        for(int i=0;i<6;i++)
            shop.Box(x,2.61f+i*.054f,-.29f-i*.075f,.075f,.096f,.11f,Brass,.61f);
        shop.Box(x,2.805f,z,.05f,.27f,.05f,Walnut,.74f);
        shop.Box(x,2.656f,z,.113f,.095f,.113f,Gold,.8f);
        // A squared bell with recessed corners and a contrasting interior.
        for(int i=0;i<4;i++)
        {
            float size = .2f+.045f*i+.09f*(i==3?1:0);
            int tint=i==3 ? 0xffba37 : 0xe58823;
            float y=2.57f-i*.091f;
            shop.Box(x,y,z,size,.094f,size*.68f,tint,.76f);
            shop.Box(x,y,z,size*.68f,.094f,size,tint,.76f);
            shop.Box(x-size*.19f,y,z-size*.51f,.039f,.092f,.012f,0xffdf75,.97f);
        }
        shop.Box(x,2.242f,z,.315f,.019f,.326f,0x6c311c,.6f);
        shop.Box(x,2.176f,z,.04f,.151f,.04f,Walnut,.6f);
        shop.Box(x,2.106f,z,.091f,.091f,.091f,Gold,.9f);
    }

    static void ShopLamp(CryptMesh shop,float x,float y,float z)
    {
        shop.Box(x,y,z,.224f,.25f,.224f,0xffb823,1);
        shop.Box(x,y,z,.226f,.144f,.226f,0xfff798,1);
        for(int s=-1;s<=1;s+=2)
        {
            shop.Box(x,y+.14f*s,z,.298f,.052f,.298f,Walnut,.54f);
            shop.Box(x,y+.116f*s,z,.258f,.025f,.258f,Brass,.58f);
            for(int b=-1;b<=1;b+=2)
                shop.Box(x+.111f*s,y,z+.111f*b,.04f,.25f,.04f,Walnut,.72f);
        }
        shop.Box(x,y+.188f,z,.194f,.065f,.194f,0x5c3028,.8f);
        shop.Box(x,y+.269f,z,.066f,.13f,.066f,Brass,.68f);
        shop.Box(x,y-.185f,z,.214f,.051f,.214f,Walnut,.73f);
    }

    static void ShopShelves(CryptMesh shop)
    {
        shop.Box(0,1.2f,2.18f,4.98f,2.37f,.17f,0x412125,.3f);
        for(int shelf=0;shelf<4;shelf++)
        {
            float y=.69f+shelf*.47f;
            shop.Box(0,y,1.877f,4.97f,.095f,.49f,0xa2502a,.34f);
            shop.Box(0,y-.05f,1.65f,4.97f,.035f,.055f,Walnut,.46f);
            if(shelf==3) break;
            for(int i=-15;i<=15;i++)
            {
                float x=i*.154f;
                int k = (i+17+shelf*3)%9;
                if(k==0 || k==7) continue;
                float h=.21f+(i*i+shelf)%5*.035f;
                if(k>=5)
                {
                    shop.Box(x,y+.138f,1.84f,.135f,.18f,.155f,0xb76938,.34f);
                    shop.Box(x,y+.237f,1.84f,.09f,.03f,.122f,Gold,.46f);
                    shop.Box(x,y+.135f,1.757f,.09f,.07f,.02f,Ivory,.4f);
                }
                else
                {
                    shop.Box(x,y+.05f+h/2,1.865f,.141f,h,.257f,Bindings[(k+shelf)%Bindings.Length],.48f);
                    shop.Box(x,y+.12f,1.732f,.136f,.019f,.012f,Gold,.5f);
                }
            }
        }
        for(int s=-1;s<=1;s+=2)
            shop.Box(s*1.83f,1.38f,1.8f,.106f,1.89f,.43f,Oak,.33f);
        for(int i=0;i<8;i++)
        {
            float x=1.73f+(i%4-1.5f)*.055f;
            float h=.16f+i%3*.05f, z=.04f+.08f*(i/4);
            shop.Box(x,2.23f-h/2,z,.024f,h,.024f,0x7e963e,.55f);
            for(int j=0;j<4;j++)
                shop.Box(x+.02f*(j%2),2.23f-h-.047f*j,z,.067f,.055f,.07f,
                    j%2==0 ? 0x9648c4 : 0xdb73ec,.68f);
        }
    }

    static void ShopCounter(CryptMesh shop)
    {
        for(int i=-9;i<=9;i++)
            shop.Box(i*.241f,.397f,0,.232f,.784f,.68f,(i%3==0 ? 0x854427 : 0x763626),.39f);
        for(int i=-2;i<=2;i++)
            shop.Box(i*1.07f,.38f,-.346f,.145f,.76f,.152f,Walnut,.48f);
        shop.Box(0,.092f,0,4.64f,.184f,.78f,Walnut,.45f);
        shop.Box(0,.743f,.05f,4.66f,.121f,.87f,0x603023,.33f);
        for(int i=0;i<4;i++)
            shop.Box(0,.855f,-.31f+i*.24f,4.69f,.11f,.236f,(i%2==0 ? 0xb46235 : 0xa5522f),.48f);
        shop.Box(0,.864f,-.43f,4.69f,.037f,.02f,0xe08744,.6f);
        const float book=-.307f;
        // The turquoise cloth ends in a pennant, carrying a gold diamond.
        shop.Box(book,.92f,0,.64f,.02f,.9f,0x137575,.66f);
        for(int i=-7;i<=7;i++)
        {
            float x=book+i*.043f, h=.69f-Mathf.Abs(i)*.036f;
            shop.Box(x,.925f-h/2,-.451f,.044f,h,.026f,Mathf.Abs(i)==6? Gold : 0x187679,.72f);
            shop.Box(x,.925f-h,-.464f,.044f,.048f,.025f,Gold,.78f);
            if(Mathf.Abs(i)<=2)
            for(int s=-1;s<=1;s+=2)
                shop.Box(x,.668f+s*(2-Mathf.Abs(i))*.043f,-.469f,.043f,.044f,.015f,Gold,.88f);
        }
        for(int s=-1;s<=1;s+=2)
        for(int i=0;i<5;i++)
        {
            float x=book+s*(i+.5f)*.061f;
            float y=.985f+.012f*i;
            shop.Box(x,y-.05f,-.245f,.062f,.032f,.33f,0x092635,.7f);
            shop.Box(x,y-.023f,-.245f,.062f,.038f,.308f,Ivory,.69f);
            for(int line=0;line<6;line++)
            {
                bool mark=i==2 || (line==3 && i>0 && i<4);
                shop.Box(x,y+.007f*line,-.375f+line*.051f,.062f,.048f,.052f,
                    mark ? 0xffefac : 0x32beb2,.81f);
            }
        }
        for(int i=0;i<7;i++)
        {
            float x=-1.38f + (i%4)*.146f, z=-.32f+(i/4)*.11f;
            for(int j=0;j<1+(i*3)%5;j++)
            {
                float y=.929f+j*.038f;
                shop.Box(x,y,z,.115f,.036f,.084f,0xe48b1d,.85f);
                shop.Box(x,y,z,.084f,.037f,.115f,0xffba2d,.86f);
                shop.Box(x,y+.018f,z,.092f,.01f,.086f,0xffdf6d,.97f);
            }
        }
        for(int s=-1;s<=1;s+=2)
        {
            ShopFlask(shop,s*.77f,.07f,.83f,s>0);
            ShopFlask(shop,s*1.07f,.27f,1.24f,s>0);
            ShopFlask(shop,s*1.35f,.04f,1.03f,s>0);
        }
    }

    static void ShopFlask(CryptMesh shop,float x,float z,float scale,bool blue)
    {
        int glass=blue ? 0x65cfff : 0xff7472, liquid=blue ? 0x204bf4 : 0xde0029;
        void Layer(float y,float size,float height,int tint)
        {
            float w=size*scale;
            shop.Box(x,.91f+y*scale,z,w,height*scale,w*.75f,tint,.94f);
            shop.Box(x,.91f+y*scale,z,w*.75f,height*scale,w,tint,.94f);
        }
        Layer(.036f,.214f,.072f,glass);
        Layer(.135f,.259f,.164f,liquid);
        Layer(.23f,.217f,.049f,glass);
        Layer(.293f,.092f,.09f,0xb6dcfa);
        Layer(.359f,.133f,.069f,0xd88536);
        shop.Box(x-.055f*scale,.91f+.189f*scale,z-.132f*scale,.049f*scale,.066f*scale,.014f,Ivory,1);
    }

    static void ShopSupplies(CryptMesh shop)
    {
        for(int s=-1;s<=1;s+=2)
        {
            float x=s*2.43f;
            shop.Solid(x,.322f,-.728f,.67f,.644f,.643f);
            shop.Box(x,.309f,-.728f,.566f,.59f,.566f,Oak,.41f);
            for(int a=-1;a<=1;a+=2)
            {
                shop.Box(x,.32f+.27f*a,-.728f,.66f,.09f,.65f,0xa45d35,.48f);
                for(int b=-1;b<=1;b+=2)
                    shop.Box(x+.284f*b,.325f,-.728f+.269f*a,.082f,.635f,.103f,0xb7653b,.53f);
            }
            for(int j=0;j<6;j++)
            {
                float px=s*(1.49f+j*.12f), h=.21f+.066f*(j%4), z=-.636f-.069f*(j%3);
                shop.Box(px,.081f,z,.146f,.162f,.17f,0x4e843c,.57f);
                shop.Box(px,h/2,z,.039f,h,.039f,0x568141,.67f);
                if(j%3==0)continue;
                shop.Box(px,h,z,.116f,.12f,.092f,0xb453d4,.81f);
                shop.Box(px,h+.07f,z,.069f,.083f,.082f,0xdd7dff,.9f);
            }
        }
    }
}
