using System;
using UnityEngine;

// Sprites use the same pixel grid, palette and lifetime as the rest of the crypt UI.
internal sealed partial class CryptArt
{
    public Sprite ShopCard(bool selected)=>Get(selected ? "Lit stall" : "Stall",152,232,()=>
    {
        Plate(12,selected ? 0x413142 : 0x29263d,selected ? 0x231722 : 0x12111f);
        Bevel(1,12,selected ? Shine : Bronze,selected ? Gold : Dark);
        Bevel(2,12,selected ? Gold : Dark,selected ? Gold : Iron);
        Bevel(4,11,selected ? Gold : Steel,selected ? Bronze : Iron);
        int x=w/2;
        for(int s=-1;s<=1;s+=2)
        {
            Line(x+6*s,132,x+52*s,132,selected ? Gold : Bronze);
            Diamond(x+54*s,132,2,selected ? Light : Bronze);
            Diamond(x+54*s,132,1,Ink);
        }
        Diamond(x,132,3,selected ? Light : Bronze);
        Diamond(x,132,1,selected ? 0xa52948 : Ink);
    });

    // A six-sided setting behind each item, tinted like the corresponding stained glass.
    public Sprite ShopSetting(ConsumableType kind)=>Setting(kind switch
    {
        ConsumableType.Picklock=>0xf6aa45,
        ConsumableType.GhostTrap=>0x69aeff,
        ConsumableType.FearPotion=>0x1cd2c3,
        ConsumableType.HealPotion=>0xff4560,
        _=>0xba68ff
    });

    public Sprite RelicSetting(bool secured)=>Setting(secured ? 0xf6aa45 : 0x8174ee);

    Sprite Setting(int color)=>Get("Setting "+color,132,124,()=>
    {
        var tint=Tint(color);
        for(int y=0;y<h;y++)
        for(int x=0;x<w;x++)
        {
            int u=Math.Abs(x-w/2),v=Math.Abs(y-h/2);
            int edge=Math.Max(u*2,2*v+u);
            if(edge>116) continue;
            float glow=Mathf.Clamp01(1-Mathf.Sqrt(u*u+v*v)/68f);
            var c=Color32.Lerp(Tint(0x0e0c1c),tint,.06f+glow*glow*.7f);
            if(edge>=114) c=Tint(Ink);
            else if(edge>=112) c=Color32.Lerp(Tint(0x2c2133),tint,.55f);
            else if(edge>=106 && edge<108) c=Color32.Lerp(Tint(0x211d2d),tint,.28f);
            pixels[(h-1-y)*w+x]=c;
        }
        void Star(int x,int y,int r)
        {
            Box(x-r,y,r*2+1,1,color);
            Box(x,y-r-1,1,r*2+3,color);
            Diamond(x,y,1,Shine);
        }
        Star(17,46,3);
        Star(114,79,4);
        Star(24,84,1);
        Star(107,35,1);
    });

    // Broad silhouettes and one symbol per object stay legible at small window sizes.
    public Sprite ShopIcon(ConsumableType kind)=>Get("Emblem "+kind,48,48,()=>
    {
        switch(kind)
        {
            case ConsumableType.Picklock: Key(); break;
            case ConsumableType.GhostTrap: Lantern(); break;
            case ConsumableType.FearPotion: Flask(true); break;
            case ConsumableType.HealPotion: Flask(false); break;
            case ConsumableType.Teleport: PortalStone(); break;
        }
    });

    void Key()
    {
        // Diagonal shaft with a stepped bit, large open bow and ruby pin.
        void Shaft(int x,int y,int length,int radius,int color)
        {
            for(int i=0;i<=length;i++) Diamond(x+i,y-i,radius,color);
        }
        for(int i=0;i<2;i++)
        {
            int r=i==0 ? 4 : 2;
            int c=i==0 ? Ink : Gold;
            for(int j=0;j<=7;j++)Diamond(7+j,37+j,r,c);
            for(int j=0;j<=4;j++)Diamond(14+j,30+j,r,c);
            Shaft(6,38,23,r+1,c);
        }
        Shaft(6,37,22,1,Light);
        Line(6,36,26,16,Shine);
        Line(8,39,29,18,Bronze);
        Line(10,39,14,43,Light);
        Line(16,31,18,33,Shine);
        Disc(33,12,12,Ink,Ink);
        Disc(33,12,10,Light,Bronze);
        Disc(33,12,8,Gold,Gold);
        Disc(33,12,6,Ink,Ink);
        Disc(33,12,4,0x573647,0x311e2b);
        Line(27,6,30,3,Shine);
        Box(32,2,4,2,Shine);
        Gem(23,21,4,0xe0444d);
    }

    void Lantern()
    {
        Disc(24,8,7,Ink,Ink);
        Disc(24,8,5,Light,Bronze);
        Disc(24,8,3,Ink,Ink);
        for(int i=0;i<8;i++)
        {
            int r=5+i;
            Box(23-r,9+i,r*2+3,1,Ink);
            if(i==0)continue;
            Box(26-r,9+i,r*2-3,1,i<4 ? Gold : Bronze);
            Box(26-r,9+i,r-2,1,i<4 ? Light : Gold);
        }
        Box(10,16,29,24,Ink);
        Box(13,18,23,20,0x244979);
        Box(15,19,19,18,0x2975b1);
        for(int x=11;x<=36;x+=25)
        {
            Box(x,18,2,20,Bronze);
            Box(x,18,1,17,Light);
        }
        Disc(24,27,7,0xdbffff,0x74eaff);
        Box(17,26,15,8,0x98f5ff);
        Box(17,29,2,7,0x98f5ff);
        Box(23,30,3,5,0x98f5ff);
        Box(30,29,2,7,0x98f5ff);
        Box(20,25,3,5,0x112041);
        Box(26,25,3,5,0x112041);
        for(int y=15;y<=38;y+=23)
        {
            Box(7,y,35,6,Ink);
            Box(9,y+1,31,3,Bronze);
            Box(9,y+1,31,2,Gold);
            Box(12,y+1,10,1,Shine);
        }
        Diamond(24,42,4,Ink);
        Diamond(24,42,2,Light);
    }

    void Flask(bool courage)
    {
        int glass=courage ? 0xa7ffff : 0xffd3d6;
        int dark=courage ? 0x116483 : 0x991033;
        int bright=courage ? 0x0cded2 : 0xff3655;
        Box(17,2,15,14,Ink);
        Box(19,4,11,8,Bronze);
        Box(19,4,11,3,Light);
        Box(17,10,15,7,glass);
        Box(20,10,9,7,0x372c53);
        for(int y=14;y<=46;y++)
        {
            int u=Math.Abs(30-y);
            int r=courage ? Math.Min(16,19-u) : (int)Mathf.Sqrt(281-u*u);
            if(y<20)r=Math.Max(7,r);
            Box(23-r,y,2*r+3,1,Ink);
            if(y==46)continue;
            Box(25-r,y,2*r-1,1,glass);
            int inner=r-3;
            if(inner<=0)continue;
            Box(24-inner,y,2*inner+1,1,y<21 ? 0x332947 : dark);
            if(y>=21 && y<39)Box(24-inner,y,2*inner-1,1,y==21 ? glass : bright);
        }
        Box(14,8,21,6,Ink);
        Box(16,9,17,4,Gold);
        Box(16,9,14,1,Shine);
        Box(13,22,2,5,Shine);
        if(courage)
        {
            for(int x=-11;x<=11;x++)
            {
                int r=6-Math.Abs(x)*5/9;
                Box(24+x,30-r,1,2*r+1,0x0a2540);
                if(r>=3)Box(24+x,32-r,1,2*r-3,Shine);
            }
            Diamond(24,30,4,0x117391);
            Box(23,27,3,7,Ink);
            Dot(25,28,Shine);
        }
        else
        {
            Box(20,20,9,21,0xa80f3d);
            Box(14,26,21,9,0xa80f3d);
            Box(22,22,5,17,0xfff5e2);
            Box(16,28,17,5,0xfff5e2);
        }
    }

    void PortalStone()
    {
        for(int i=-22;i<=22;i++)
        {
            int v=Math.Abs(i);
            int r=Math.Min(17,22-v+(22-v)/3);
            Box(23-r,24+i,2*r+3,1,Ink);
            if(r<2)continue;
            Box(25-r,24+i,2*r-1,1,i<0 ? 0xe7adff : 0x693ba7);
            if(r<4)continue;
            Box(27-r,24+i,r-2,1,i<0 ? 0xa762ee : 0x8748d9);
            Box(24,24+i,r-3,1,i<0 ? 0x783bcc : 0x46267d);
        }
        Disc(24,24,13,0x361766,0x301558);
        Disc(24,24,11,0x160e32,0x150c2f);
        for(int i=0;i<=112;i++)
        {
            float a=i*.094f;
            float r=11-i*.088f;
            Diamond(24+Mathf.RoundToInt(Mathf.Cos(a)*r),24+Mathf.RoundToInt(Mathf.Sin(a)*r),
                1,i<50 ? 0xad71fd : 0xffccff);
        }
        Diamond(24,24,2,Shine);
        Diamond(24,7,2,Light);
        Diamond(24,41,2,Gold);
    }
}
