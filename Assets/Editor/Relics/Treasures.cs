using System;
using UnityEngine;

internal sealed partial class CryptSculpt
{
    void Book(int k)
    {
        Height=.358f; yaw=26; pitch=17; roll=-9;
        int cover=new[]{0xb33938,0x2761b0,0x167362,0x702f81}[k];
        int gem=new[]{Ocean,Honey,Jade,Ruby}[k];
        int leather=Tint(cover,.58f);
        Slab(0,17,0,12,16,3,0xf2cc82);
        for(int z=-3;z<=3;z++) {
            Box(-12,33,z,12,33,z,z%3==0 ? 0xbb804d:White);
            Box(12,1,z,12,32,z,z%3==0 ? 0xc99663:Light);
        }
        foreach(int s in sides) {
            Slab(0,17,s*5,13,17,1,leather);
            Slab(0,17,s*6,12,16,0,cover);
        }
        Slab(-13,17,0,2,17,6,leather);
        Slab(-14,17,0,1,16,5,cover);
        foreach(int y in new[]{2,8,26,32}) {
            Slab(-13,y,0,2,1,6,Bronze);
            Slab(-13,y,0,2,0,7,Honey);
        }
        for(int y=3;y<32;y+=28) Slab(1,y,7,10,0,0,Gold);
        foreach(int s in sides) {
            Slab(1+10*s,17,7,0,14,0,Gold);
            for(int t=-1;t<=1;t+=2) {
                for(int j=0;j<6;j++)
                for(int i=0;i<6-j;i++)
                    Dot(1+s*(12-i),17+t*(17-j),8,i+j==5?Bronze:Honey);
                Dot(1+s*10,17+t*15,9,White);
            }
            Slab(12,17+s*6,3,1,1,4,Bronze);
            Slab(11,17+s*6,8,2,1,0,Gold);
            Dot(10,17+s*6,9,Light);
        }
        Slab(-6,0,0,1,3,0,k==0?Ocean:Ruby);
        if(k==0) {
            // A compass rose, with long north and south points.
            Disc(1,17,8,8,Bronze); Disc(1,17,9,7,Honey);Disc(1,17,10,6,leather);
            foreach(int s in sides) {
                Stroke(1,17,1,17+11*s,11,0,Light);
                Stroke(1,17,1+8*s,17,11,0,Honey);
                Stroke(1,17,1+4*s,17+4*s,11,0,Gold);
                Stroke(1,17,1+4*s,17-4*s,11,0,Gold);
            }
            Jewel(1,17,12,4,gem);
        }
        if(k==1) {
            // Castle gate and twin crenellated towers.
            Slab(1,16,8,7,5,0,Silver);
            foreach(int s in sides) {
                int x=1+s*6;
                Slab(x,17,9,2,8,0,Gold);
                Slab(x,23,9,3,1,0,Honey);
                for(int j=-2;j<=2;j+=2) Slab(x+j,25,9,0,1,0,Light);
                Slab(x,19,10,0,1,0,Ink);
            }
            Slab(1,13,10,2,3,0,Ink);Disc(1,16,10,2,Ink);
            Jewel(1,24,9,3,gem);
            Slab(1,8,9,6,0,0,Honey);
        }
        if(k==2) {
            Disc(1,17,8,9,Ink,true);
            Disc(1,17,9,8,Gold,true);
            Disc(1,17,10,7,leather,true);
            for(int i=-7;i<=7;i++){
                int h=4-i*i/11;
                Slab(1+i,17,11,0,h,0,Light);
            }
            Disc(1,17,12,4,Jade|Glow);
            Slab(1,17,13,1,3,0,Black);Dot(0,19,14,White);
            foreach(int s in sides) Jewel(1,17+s*10,8,2,Jade);
        }
        if(k==3) {
            foreach(int s in sides){
                Stroke(1+s*5,21,1+s*8,25,8,1,Gold);
                Stroke(1+s*8,25,1+s*7,28,8,0,Honey);
            }
            Skull(1,18,9,White,gem);
            Jewel(1,7,9,2,Ruby);
        }
    }

    void Skull(int x,int y,int z,int bone,int eyes)
    {
        Disc(x,y+1,z,7,Ink);
        Disc(x,y+1,z+1,6,bone);
        Slab(x,y-4,z+1,4,2,0,bone);
        foreach(int s in sides){
            Disc(x+3*s,y,z+2,2,Black);
            Slab(x+3*s,y,z+3,1,0,0,eyes|Glow);
            Dot(x+2*s,y+1,z+3,eyes|Glow);
            Dot(x+s,y-6,z+2,Bronze);
        }
        Slab(x,y-3,z+2,0,1,0,Ink);
    }

    void Chalice(int k)
    {
        Height=.291f; yaw=-13; pitch=14;roll=-7;
        int metal=new[]{0xce6a32,0xc6daf2,0xffaf36,0xffdb82}[k];
        int enamel=new[]{0xa14b29,0x697999,0xd57619,0xf2e6cd}[k];
        int jewel=new[]{Jade,Ocean,Ruby,Violet}[k];
        int r=new[]{10,11,12,11}[k];
        int shadow=Tint(metal,.53f);
        Collar(0,8,metal);
        for(int y=3;y<=7;y++) Band(y,y,10-y,enamel);
        Band(8,16,2,metal); Collar(8,3,metal);Band(11,12,3,jewel|Glow);
        Collar(14,4,metal);
        for(int y=17;y<34;y++){
            int a=Math.Min(r,5+(y-16)*2/3);
            if(k==1 && y>28) a-=1;
            Band(y,y,a,y<20?metal:enamel,Math.Max(0,a-2));
            if(y>20) for(int i=-a;i<=a;i++)
            {
                int j=(int)Math.Sqrt((a+.4f)*(a+.4f)-i*i);
                if((Math.Abs(i)==a-4 || Math.Abs(i)==a/2) && k!=0)
                    foreach(int s in sides)Dot(i,y,s*j,metal);
            }
        }
        Band(20,20,6,Tint(jewel,.46f));
        Band(29,29,r+1,shadow,r-2);
        Band(30,31,r+1,metal,r-2);
        Band(32,32,r+1,shadow,r-1);
        Band(33,33,r+2,metal,r-1);
        Band(34,34,r+2,Tint(metal,1.35f),r-1);
        Band(21,21,9,shadow,6);
        Band(22,22,9,metal,7);
        Jewel(0,26,r-1,5,jewel,k!=1);
        foreach(int s in sides){
            if(k>=2){
                int x=r*s;
                Stroke(x,30,x+5*s,32,0,1,metal);
                Stroke(x+6*s,32,x+6*s,26,0,1,metal);
                Stroke(x+6*s,26,x,21,0,1,metal);
                Dot(x+6*s,31,2,White);
                Jewel(x+6*s,29,1,2,jewel);
            }
            Slab(s*3,5,5,0,0,0,Light);
            Slab(s*8,31,r-3,1,0,0,jewel|Glow);
        }
    }

    void Urn(int k)
    {
        Height=new[]{.287f,.339f,.248f,.316f}[k]; yaw=-13;pitch=14;
        int glaze=new[]{0x159586,0x296ac2,0x9747c8,0xc42b45}[k];
        int gem=new[]{0x61ffd3,0x51dfff,0xff91fa,0xff614b}[k];
        int[] profile=k switch {
            0=>new[]{6,7,8,10,12,12,12,11,10,7,5,5,6,8},
            1=>new[]{5,5,6,8,9,10,10,10,9,8,6,4,4,4,5,6,7},
            2=>new[]{7,9,11,12,13,13,13,12,10,7,6,7},
            _=>new[]{6,6,7,8,9,10,11,12,12,12,10,7,6,6,7,8}
        };
        int top=profile.Length*2;
        for(int y=0;y<top;y++){
            int r=profile[y/2];
            Band(y,y,r,Tint(glaze,.65f+.46f*y/top),Math.Max(0,r-2));
            for(int x=-r;x<=r;x++)
            {
                int z=(int)Math.Sqrt((r+.42f)*(r+.42f)-x*x);
                if((x+y+1)%9==0 && y<top*.4f) Dot(x,y,z,Tint(glaze,1.45f));
                if(x==-(r/2) && y>=top/2) Dot(x,y,z,Tint(glaze,1.65f));
            }
        }
        Collar(0,profile[0]);
        Collar(top-6,profile[profile.Length-3]);
        int lip=profile[profile.Length-1];
        Band(top-1,top,lip+1,Gold,lip-2); Band(top+1,top+1,lip+1,Light,lip-2);
        int band=k==1?14:k==3?16:11;
        int width=profile[band/2];
        Band(band-1,band+1,width+1,Bronze,width-1);
        Band(band,band,width+2,Gold,width-1);
        Jewel(0,band,width+2,5,gem,k!=2);
        foreach(int s in sides){
            if(k!=2){
                Stroke(lip*s,top-3,(width+2)*s,top-4,0,1,Honey);
                Stroke((width+2)*s,top-4,(width+4)*s,top-8,0,1,Gold);
                Stroke((width+4)*s,top-8,width*s,band+1,0,1,Gold);
            }
            Stroke(s*5,band,s*8,band+4,width,0,Honey);
            Stroke(s*5,band,s*8,band-4,width,0,Honey);
        }
    }
}
