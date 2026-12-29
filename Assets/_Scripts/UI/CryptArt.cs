using System;
using System.Collections.Generic;
using UnityEngine;

// Pixel art for the crypt at half reference resolution. All slots of a given kind share a sprite.
internal sealed partial class CryptArt : IDisposable
{
    const int Ink=0x090913, Deep=0x241822, Dark=0x5b3931, Bronze=0x96623d, Gold=0xd59c53,
        Light=0xffda8b, Shine=0xffefbf, Iron=0x343346, Steel=0x575369;
    readonly Dictionary<string,Sprite> sprites=new();
    Color32[] pixels;
    int w,h;

    public void Dispose()
    {
        foreach(Sprite sprite in sprites.Values)
        {
            UnityEngine.Object.Destroy(sprite.texture);
            UnityEngine.Object.Destroy(sprite);
        }
        sprites.Clear();
    }

    public Sprite Get(string name,int width,int height,Action paint)
    {
        if(sprites.TryGetValue(name,out var sprite)) return sprite;
        w=width; h=height;
        pixels=new Color32[w*h];
        paint();
        var tex=new Texture2D(w,h,TextureFormat.RGBA32,false)
        {
            name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp
        };
        tex.SetPixels32(pixels);
        tex.Apply(false,true);
        sprite=Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
        sprite.name=name;
        sprites.Add(name,sprite);
        pixels=null;
        return sprite;
    }

    public static Color32 Tint(int rgb,byte a=255)=>new((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,a);
    void Dot(int x,int y,int c,byte a=255)
    {
        if(x>=0 && y>=0 && x<w && y<h) pixels[(h-1-y)*w+x]=Tint(c,a);
    }
    void Box(int x,int y,int dx,int dy,int color,byte a=255)
    {
        for(int j=y;j<y+dy;j++)
        for(int i=x;i<x+dx;i++) Dot(i,j,color,a);
    }
    void Line(int x,int y,int tx,int ty,int c)
    {
        int n=Mathf.Max(Math.Abs(tx-x),Math.Abs(ty-y));
        if(n==0) { Dot(x,y,c); return; }
        for(int i=0;i<=n;i++)
            Dot(x+Mathf.RoundToInt((tx-x)*i/(float)n),y+Mathf.RoundToInt((ty-y)*i/(float)n),c);
    }
    void Diamond(int x,int y,int r,int c)
    {
        for(int j=-r;j<=r;j++)
        {
            int half=r-Math.Abs(j);
            Box(x-half,y+j,half*2+1,1,c);
        }
    }
    void Gem(int x,int y,int r,int c)
    {
        Diamond(x,y,r+2,Ink);
        Diamond(x,y,r+1,Gold);
        Diamond(x,y,r,Dark);
        Diamond(x,y,r-1,c);
        Line(x-r+2,y-1,x,y-r+1,Light);
        Dot(x,y-1,Shine);
    }
    void Disc(int x,int y,int radius,int c,int edge)
    {
        for(int j=-radius;j<=radius;j++)
        {
            int v=(int)Mathf.Sqrt(radius*radius-j*j);
            Box(x-v,y+j,v*2+1,1,j<1 ? c : edge);
        }
    }
    // Octagonal corners give panels, sockets and keys the same stepped silhouette.
    void Bevel(int inset,int cut,int top,int bottom,int thickness=1)
    {
        for(int i=inset;i<inset+thickness;i++)
        {
            int a=i+cut,b=w-1-i,d=h-1-i;
            Line(a,i,b-cut,i,top); Line(a,d,b-cut,d,bottom);
            Line(i,a,i,d-cut,top); Line(b,a,b,d-cut,bottom);
            Line(i,a,a,i,top); Line(b-cut,i,b,a,top);
            Line(i,d-cut,a,d,bottom); Line(b-cut,d,b,d-cut,bottom);
        }
    }
    void Plate(int cut,int top,int bottom)
    {
        for(int y=0;y<h;y++)
        {
            int pad=Mathf.Max(0,cut-Mathf.Min(y,h-y-1));
            Color32 shade=Color32.Lerp(Tint(top),Tint(bottom),y/(float)h);
            for(int x=pad;x<w-pad;x++) pixels[(h-1-y)*w+x]=shade;
        }
        Bevel(0,cut,Ink,Ink,2);
    }
    // Traced gold finials and inset rubies, mirrored about both panel axes.
    void Spandrel(int x,int y,int sx,int sy)
    {
        for(int k=0;k<2;k++)
        {
            void Stroke(int a,int b,int c,int d,int color)
            {
                if(k==0) Line(x+sx*a,y+sy*b,x+sx*c,y+sy*d,color);
                else Line(x+sx*b,y+sy*a,x+sx*d,y+sy*c,color);
            }
            Stroke(4,20,4,66,Bronze);
            Stroke(5,21,6,50,Dark);
            Stroke(7,16,7,30,Light);
            Stroke(7,30,12,25,Gold);
            Stroke(12,25,12,20,Gold);
            Stroke(12,20,9,23,Light);
            Stroke(10,14,22,2,Bronze);
            Stroke(1,46,4,53,Light);
            Stroke(4,53,7,46,Gold);
            Stroke(4,64,4,77,Dark);
            Gem(x+sx*(k==0 ? 4 : 61),y+sy*(k==0 ? 61 : 4),2,Gold);
        }
        Gem(x+sx*12,y+sy*12,6,0x9d2845);
    }

    public Sprite Panel(int width,int height)=>Get($"Vault {width}x{height}",width,height,()=>
    {
        Plate(18,0x222138,0x100f1b);
        for(int y=16;y<h-16;y++)
        for(int x=16;x<w-16;x++)
        {
            // Woven field. No random numbers are taken from the game's loot stream.
            if((x+y)%15==0 || (x-y)%15==0) Dot(x,y,0x272338,84);
            if((x+y)%30==0 && (x-y)%30==0) Diamond(x,y,1,0x30293c);
        }
        Bevel(2,17,Light,Dark);
        Bevel(3,17,Bronze,Gold,2);
        Bevel(5,16,Ink,Ink,2);
        Bevel(7,16,Steel,Iron,3);
        Bevel(10,14,Ink,Ink,2);
        Bevel(12,13,Bronze,Dark);
        Bevel(14,13,Dark,Bronze);
        foreach(int s in new[]{-1,1})
        {
            int x=s==1 ? 9 : w-10;
            Spandrel(x,9,s,1);
            Spandrel(x,h-10,s,-1);
            Gem(s==1 ? 9 : w-10,h/2,5,0x693877);
        }
        Gem(w/2,h-10,6,0xa62c4d);
    });

    public Sprite Crest()=>Get("Rose of the crypt",235,78,()=>
    {
        int x=w/2,y=40;
        for(int s=-1;s<=1;s+=2)
        {
            void Wing(int a,int b,int c,int d,int hue)=>Line(x+s*a,y+b,x+s*c,y+d,hue);
            for(int i=0;i<5;i++)
            {
                int end=105-i*14,top=-19+i*8;
                for(int u=30;u<end;u++)
                {
                    int py=y+top+Mathf.RoundToInt(10*(1-Mathf.Pow((u-30f)/(end-30),2)));
                    Box(x+s*u,py,1,i==4 ? 3 : 9,Ink);
                    Box(x+s*u,py+1,1,5,Dark);
                    Box(x+s*u,py+1,1,2,Gold);
                    Dot(x+s*u,py+1,Light);
                    if((u+i*2)%12<3) Dot(x+s*u,py+3,Bronze);
                }
            }
            Wing(30,-15,49,-27,Gold);
            Wing(49,-27,44,-17,Bronze);
            Wing(49,-27,55,-23,Light);
            Wing(55,-23,50,-20,Bronze);
            Gem(x+s*76,y-4,3,0x8d405c);
            Gem(x+s*34,y,5,0x8a2e47);
        }
        Disc(x,y,34,Ink,Ink);
        Disc(x,y,32,Light,Bronze);
        Disc(x,y,30,Bronze,Dark);
        Disc(x,y,28,Ink,Ink);
        for(int i=-26;i<=26;i++)
        for(int j=-26;j<=26;j++)
        {
            float r=Mathf.Sqrt(i*i+j*j);
            if(r>26.5f) continue;
            float petal=Mathf.Cos(12*Mathf.Atan2(j,i));
            int c=r<4 ? Shine : r<6 ? 0xf28d62 : r<8 ? Dark : r<19 ?
                (petal<-.52f ? Ink : r<12 ? 0x92d5ff : petal>.33f ? 0xb04a72 : 0x515aa6) :
                r<20 ? Gold : r<22 ? Ink : (petal>0 ? 0x6692e4 : 0x393067);
            Dot(x+i,y+j,c);
        }
        Gem(x,8,5,0xcf4863);
        Gem(x,70,4,0xc6554a);
    });

    public Sprite Frame(int width,int height,string kind="slot")=>Get($"{kind} {width}x{height}",width,height,()=>
    {
        bool red=kind=="crimson", safe=kind=="safe", small=kind=="key";
        int cut=small ? 3 : 6;
        Plate(cut,red ? 0x9c3548 : safe ? 0x312629 : small ? 0x393449 : 0x1d1b2e,
            red ? 0x541324 : safe ? 0x1a141b : 0x0d0c19);
        Bevel(1,cut,red || safe ? Light : 0xa38566,red || safe ? Bronze : 0x59424a);
        Bevel(2,cut,red ? Bronze : Dark,red ? Dark : Iron);
        if(small) return;
        Bevel(4,cut-1,red ? 0xbd5960 : safe ? Bronze : Iron,red ? Bronze : 0x393348);
        for(int i=0;i<4;i++)
        {
            int a=(i&1)==0 ? 5 : w-6,b=i<2 ? 5 : h-6;
            Diamond(a,b,2,Dark);
            Diamond(a,b,1,Gold);
            Dot(a,b-1,Shine);
        }
    });

    public Sprite Rule(int width)=>Get("Divide "+width,width,13,()=>
    {
        int x=w/2;
        Box(0,6,w,1,Bronze);
        Box(12,8,w-24,1,Dark);
        Gem(x,6,4,0xa53054);
        for(int s=-1;s<=1;s+=2)
        {
            Diamond(x+s*14,6,2,Gold);
            Diamond(x+s*22,6,1,Light);
            Diamond(x+s*(x-3),6,2,Gold);
        }
    });

    public Sprite Meter(bool fear)=>Get(fear ? "Amethyst" : "Ruby",200,12,()=>
    {
        int[] palette=fear ? new[]{0x7128b2,0xde9bff,0xb165ed,0x8642da,0x4f259e,0x3a1b77} :
            new[]{0xb72a47,0xffac8a,0xfa5360,0xe72b48,0xb31b3c,0x801329};
        for(int j=0;j<h;j++)
        for(int i=0;i<w;i++)
        {
            int line=j==0 ? 0 : j==1 ? 1 : j<4 ? 2 : j<9 ? 3 : j<11 ? 4 : 5;
            if((i+j)%17<4 && j>2 && j<10) line++;
            Dot(i,j,palette[line]);
        }
    });

    public Sprite Rail()=>Get("Reliquary band",269,57,()=>
    {
        for(int x=26;x<260;x++)
        {
            int tip=Math.Max(0,x-232);
            int y=4+Math.Min(21,Mathf.RoundToInt(tip*.84f));
            int b=43-Math.Max(0,x-244)/2;
            Box(x,y,1,b-y+1,Ink,242);
            Dot(x,y+1,Dark); Dot(x,y+2,Bronze);
            Dot(x,b-1,Dark); Dot(x,b-2,Gold);
        }
        Box(40,22,212,18,Iron);
        Box(40,23,212,16,Ink);
        Box(40,25,208,12,0x262137);
        Box(40,21,203,1,Bronze); Box(40,40,211,1,Bronze);
        Box(43,44,160,1,Ink);
        for(int i=0;i<5;i++) Line(230+i*4,8+i*3,249,24,Gold);
        Gem(256,31,8,0xb46e41);
        Gem(237,43,3,Bronze);
        for(int i=0;i<4;i++) Line(39+i*4,45,54+i*4,45-i,Bronze);
    });

    public Sprite Ticks()=>Get("Graduations",200,12,()=>
    {
        for(int i=20;i<200;i+=20)
        {
            Box(i,0,1,h,0x130e24,132);
            Dot(i,0,Gold);
            Dot(i,11,Light);
        }
    });

    public Sprite Badge(bool fear)=>Get(fear ? "Amethyst eye" : "Ruby heart",63,63,()=>
    {
        Disc(31,31,28,Ink,Ink);
        Disc(31,31,26,Light,Bronze);
        Disc(31,31,25,Bronze,Dark);
        Disc(31,31,23,Iron,Steel);
        for(int j=0;j<16;j++)
        {
            float angle=j*Mathf.PI/8;
            int x=31+Mathf.RoundToInt(Mathf.Cos(angle)*24);
            int y=31+Mathf.RoundToInt(Mathf.Sin(angle)*24);
            Diamond(x,y,j%2==0?4:1,j%2==0?Gold:Light);
        }
        Disc(31,31,21,Ink,Ink);
        Disc(31,31,20,Gold,Dark);
        Disc(31,31,19,0x110f1b,0x211c2f);
        for(int s=-1;s<=1;s+=2)
        {
            Gem(31+25*s,31,4,fear ? 0x9e62ff : 0xe22d49);
            Gem(31,31+25*s,4,fear ? 0x9e62ff : 0xe22d49);
        }
        if(fear)
        {
            for(int i=-15;i<=15;i++)
            {
                int r=10-(i*i*9/225);
                Box(31+i,31-r,1,r*2+1,0x703dc6);
                Box(31+i,32-r,1,r*2-1,0xd8afff);
                Dot(31+i,31-r,0xffe0fa);
                if(i%6==0) Line(31+i,30-r,31+i*6/5,26-r,0xb786f3);
            }
            Disc(31,31,9,0x52268e,0x7f34cf);
            Disc(31,31,7,0x8747e9,0xc274fc);
            for(int i=-7;i<=7;i++) Box(29+Math.Abs(i)/3,31+i,5-2*(Math.Abs(i)/3),1,Ink);
            Box(26,26,4,3,0xffedff);
            Dot(34,36,0xffedff);
        }
        else
        {
            for(int i=-14;i<=14;i++)
            {
                int u=Math.Abs(i);
                int top=20+Math.Max(0,4-u)+Math.Max(0,u-10);
                int bottom=45-Math.Max(0,u-1);
                Box(31+i,top,1,bottom-top+1,0x841732);
                Box(31+i,top,1,bottom-top-2,0xe62d43);
                Box(31+i,top,1,3,0xff6264);
                if(u>9 || i>=0) Box(31+i,bottom-6,1,4,0xb91434);
                Dot(31+i,top,0xffac96);
            }
            Box(21,24,6,2,0xffded0);
            Box(20,26,3,3,0xff9083);
            Dot(35,24,0xffdfbb);
        }
    });

    public Sprite Symbol(string name)=>Get(name,24,24,()=>
    {
        switch(name)
        {
            case "coin":
                Disc(12,12,10,Dark,Ink);
                Disc(12,11,9,Shine,Bronze);
                Disc(12,11,7,Bronze,Gold);
                Disc(12,11,6,Gold,0xd58835);
                Diamond(12,11,4,Bronze);
                Diamond(12,10,3,Light);
                break;
            case "lock":
                Disc(12,9,7,Light,Gold);
                Disc(12,9,4,Ink,Ink);
                Box(3,10,18,12,Bronze); Box(4,10,16,10,Gold);
                Box(4,10,16,2,Shine); Box(6,13,12,6,Dark);
                Diamond(12,15,2,Light); Box(11,16,3,3,Light);
                break;
            case "bag":
                Box(8,2,8,6,Gold);Box(10,4,4,5,Ink);
                Box(4,6,16,16,Bronze);Box(3,10,18,9,Dark);
                Box(5,12,14,8,Bronze);Box(6,5,12,8,Gold);Box(6,6,12,1,Light);
                Box(8,13,2,7,Dark);Box(14,13,2,7,Dark);
                Gem(12,13,2,Gold);
                break;
            case "menu":
                for(int j=6;j<=18;j+=6)
                {
                    Box(3,j-1,18,3,Bronze);
                    Box(3,j-1,17,2,Light);
                    Diamond(4,j,2,Gold);
                    Diamond(19,j,2,Gold);
                }
                break;
            case "close":
                for(int j=5;j<=18;j++)
                {
                    Box(j-1,j-1,3,3,Light);
                    Box(22-j,j-1,3,3,Light);
                }
                break;
            case "note":
                Disc(6,18,4,Light,Gold);Disc(17,15,4,Light,Gold);
                Box(8,6,3,13,Light);Box(19,3,3,13,Light);
                for(int j=8;j<=21;j++) Box(j,6-(j-8)/3,1,5,Gold);
                break;
            case "sound":
                Box(2,9,6,7,Gold);
                for(int j=0;j<6;j++) Box(6+j,9-j,1,7+2*j,Light);
                for(int j=-7;j<=7;j++)
                {
                    Box(20-j*j/12,12+j,2,1,Gold);
                    if(Math.Abs(j)<=4) Box(15-j*j/9,12+j,2,1,Light);
                }
                break;
            case "jewel": Gem(12,12,9,0xffbd57); break;
            case "empty":
                Diamond(12,12,9,Steel);
                Diamond(12,12,7,0x151323);
                Diamond(12,12,2,Steel);
                break;
        }
    });
}
