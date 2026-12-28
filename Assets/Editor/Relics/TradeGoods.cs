using System;
using UnityEngine;

internal sealed partial class CryptSculpt
{
    void Potion(bool courage)
    {
        // The restorative flask has a round shoulder, the ward has a long pointed body.
        roll=courage ? -11:12; pitch=10; yaw=-12;
        int liquid=courage ? 0x14d8db : 0xff2349;
        int deep=courage ? 0x2452ab : 0x941040;
        int glass=courage ? 0xb1faff : 0xffb8c1;
        int[] widths=courage
          ? new[]{1,3,5,7,9,10,11,12,13,12,10,8,5,5}
          : new[]{6,8,10,11,12,13,13,13,13,12,11,10,8,5};
        for(int y=0;y<28;y++)
        {
            int r=widths[y/2];
            Tier(y,r,r,y<=2?Gold:glass);
            for(int x=-r+1;x<r;x++)
            {
                int z=(int)Math.Sqrt((r+.4f)*(r+.4f)-x*x);
                int fill=y<19?Tint(liquid,.46f+.026f*y):0x3c264b;
                if(y==19) fill=glass;
                if(Math.Abs(x)>r-4 || y<5) fill=deep;
                if(x<-r/2 && x>-r+2 && y>10 && y<23) fill=glass;
                if(y>=14 && y<=18 && x==5) fill=Tint(liquid,1.46f);
                Dot(x,y,z,fill|Glow);
            }
        }
        Band(27,33,5,deep);
        Collar(26,6); Band(29,30,6,Bronze);
        Collar(31,7); Band(34,36,5,0x985536);
        Band(37,38,6,0xcb8043); Band(39,39,5,0xffcb75);
        foreach(int s in sides){
            Stroke(s*4,27,s*9,22,10,0,Honey);
            Stroke(s*9,22,s*12,15,7,0,Gold);
            Stroke(s*12,15,s*9,7,7,0,Gold);
            Stroke(s*9,7,0,courage?0:3,6,0,Honey);
        }
        if(courage)
        {
            // Open eye with a bright slit, repeated from the fear gauge.
            for(int x=-9;x<=9;x++){
                int h=6-x*x/14;
                Slab(x,15,14,0,h,0,Honey);
                if(h>0) Slab(x,15,15,0,h-1,0,Black);
            }
            Disc(0,15,16,4,0x64ffee|Glow); Slab(0,15,17,1,3,0,Ink);
            Dot(-2,17,18,White|Glow);
            Jewel(0,27,8,3,Violet);
        }
        else
        {
            Disc(0,13,13,8,0x8c132a);
            Slab(0,13,14,2,7,0,Gold);Slab(0,13,14,7,2,0,Gold);
            Slab(0,13,15,1,6,0,White|Glow);Slab(0,13,15,6,1,0,White|Glow);
            Jewel(0,27,8,3,Ruby);
        }
        Slab(-8,19,11,0,2,0,White|Glow);
        Dot(-6,22,11,White|Glow);
    }

    void Portal()
    {
        yaw=-15; pitch=12; roll=-10;
        // Faceted amethyst keystone, with a dark opening and concentric threshold.
        for(int z=-5;z<=5;z++)
        for(int y=-21;y<=21;y++){
            int r=Math.Max(0,Math.Min(15,22-Math.Abs(y))-Math.Abs(z)/2);
            for(int x=-r;x<=r;x++){
                int c=Math.Abs(x)>r-2 ? Iron : x<0 ? 0x7f54ce:0x473088;
                if(y>10) c=x<0 ? 0xc485ff : 0x9660df;
                if(y<-10) c=x<0 ? 0x512395 : 0x2f1c67;
                Dot(x,21+y,z,c);
            }
        }
        foreach(int s in sides){
            Stroke(0,21+21*s,13,21+8*s,5,1,Gold);
            Stroke(0,21+21*s,-13,21+8*s,5,1,Honey);
            Jewel(0,21+s*17,7,3,0xfc6dff);
            Slab(14*s,21,6,1,6,1,Bronze);
            Jewel(14*s,21,7,3,0x6cddff);
        }
        Disc(0,21,6,12,Ink);Disc(0,21,7,11,0xc17cff|Glow);Disc(0,21,8,10,Black);
        for(int i=0;i<=130;i++){
            float a=i*.124f;
            float d=10-i*.068f;
            int x=Mathf.RoundToInt(d*Mathf.Cos(a)),y=Mathf.RoundToInt(d*Mathf.Sin(a));
            Slab(x,21+y,9,1,1,0,0x7337ea|Glow);
            Dot(x,21+y,10,(i<40?0xff9dff:0xbb9bff)|Glow);
        }
        Stroke(-3,21,3,21,11,0,White|Glow); Stroke(0,17,0,25,11,0,White|Glow);
        Disc(0,21,12,2,White|Glow,true);
    }

    void Cage()
    {
        yaw=-20;pitch=12;
        // Hinged spectral lantern with a captive wisp and two vaulted ribs.
        Collar(0,10);Band(3,5,11,Iron); Collar(6,11);
        Band(8,25,9,0x245270);
        for(int y=9;y<26;y++)
        {
            int r=y<18?5:Math.Max(1,6-(y-17)/2);
            int x=y<20?0:(y-20)/2;
            Slab(x,y,10,r,0,0,0x29cfe8|Glow);
            if(r>=3) Slab(x,y,11,r-2,0,0,0xb9ffff|Glow);
        }
        foreach(int s in sides){
            foreach(int t in sides){
                Slab(9*s,17,t*7,1,9,1,Ink);
                Slab(9*s,17,t*9,0,9,0,Gold);
                Slab(9*s,23,t*8,2,1,1,Honey);
            }
            Slab(s*2,16,12,0,1,0,Black);
            Stroke(s*9,19,s*3,25,11,0,Honey);
            Stroke(s*9,11,s*6,8,11,0,Honey);
        }
        for(int y=26;y<=34;y++){
            int r=36-y;
            Band(y,y,r,Iron);
            Dot(0,y,r+1,Gold);
            foreach(int s in sides) Dot(s*(r-2),y,(int)Mathf.Sqrt(r*r-(r-2)*(r-2)),Honey);
        }
        Collar(25,11);
        Collar(33,4);Jewel(0,27,12,3,Jade);
        for(int x=-5;x<=5;x++)
        for(int y=-5;y<=5;y++){
            int r=x*x+y*y;
            if(r>=10 && r<=27) Slab(x,y+39,0,0,0,1,Honey);
        }
    }

    void Lockpick()
    {
        // Bow with a ruby socket and a narrow, stepped steel hook.
        yaw=16;pitch=10;roll=-42;
        for(int z=-2;z<=2;z++)
        for(int x=-10;x<=10;x++)
        for(int y=-10;y<=10;y++){
            int d=x*x+y*y;
            if(d<=105 && d>=34) Dot(x,y+37,z,d>=84?Gold:d<49?Bronze:Honey);
        }
        Slab(0,28,0,3,5,2,Gold);
        Slab(0,14,0,1,11,1,BlueSteel);
        Slab(-1,14,2,0,11,0,White);
        Slab(0,25,0,5,1,3,Honey);
        Slab(0,22,0,3,1,2,Bronze);
        Slab(0,20,0,3,0,2,Light);
        Slab(0,8,0,2,1,2,Gold);
        Slab(3,2,0,4,1,1,Silver);
        Slab(7,4,0,1,2,1,Silver);
        Slab(10,6,0,2,0,1,White);
        foreach(int s in sides) Jewel(s*9,37,2,2,Ruby);
        Stroke(0,30,0,44,1,0,Honey);
        Stroke(-7,37,7,37,1,0,Honey);
        Jewel(0,37,2,5,Ruby);
        Jewel(0,46,2,3,Ruby);
    }
}
