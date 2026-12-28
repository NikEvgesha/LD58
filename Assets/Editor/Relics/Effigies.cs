using System;
using UnityEngine;

internal sealed partial class CryptSculpt
{
    void Totem(int k)
    {
        Height=k==2?.627f:.55f; yaw=-18;pitch=11;
        int stone=new[]{0x814732,0x57475c,0xc6aca6,0x357078}[k];
        int crystal=new[]{0xff9c26,0xff3052,0xff66c1,0x22f4ee}[k];
        int bone=k==1?White:Light;
        Slab(0,1,0,10,1,8,Ink); Slab(0,3,0,11,1,9,Gold);
        Slab(0,5,0,9,1,7,Bronze); Slab(0,12,0,8,6,6,Tint(stone,.68f));
        foreach(int s in sides){
            Slab(s*8,11,0,2,6,7,stone);
            Slab(s*9,10,8,0,5,0,Honey);
            Stroke(s*6,16,s*2,12,8,0,Gold);
            Stroke(s*6,7,s*2,11,8,0,Gold);
        }
        Jewel(0,11,7,4,crystal);
        Slab(0,18,0,10,1,8,Gold);
        Slab(0,19,0,10,0,8,Honey);
        Slab(0,26,0,11,6,8,stone);
        Slab(0,33,0,9,1,7,stone);
        Slab(0,25,8,8,5,0,Tint(stone,.75f));
        foreach(int s in sides)
        {
            if(k==2){
                Slab(s*6,38,0,3,7,3,stone);
                Slab(s*6,39,4,1,5,0,0xae516f);
                Slab(s*6,46,0,2,1,2,bone);
            }
            else if(k==0) {
                Slab(9*s,33,0,3,3,4,stone);
                Slab(9*s,33,5,2,2,0,Ink);
            }
            else{
                for(int j=0;j<6;j++)
                    Slab(s*(7+j),33+j,-1,5-j,0,4,Tint(stone,1.3f));
            }
            int x=s*6;
            if(k==3){
                Disc(x,27,9,6,Gold); Disc(x,27,10,5,Ink);
                Disc(x,27,11,3,crystal|Glow); Disc(x,27,12,2,Black);
                Dot(x-1,28,13,White|Glow);
            } else {
                Slab(x,27,9,3,2,0,Ink);
                Slab(x,27,10,1,1,0,crystal|Glow);
                Dot(x-1,28,11,White);
            }
            Stroke(s*2,30,s*10,33,11,1,Tint(stone,1.6f));
            Stroke(s*2,31,s*10,34,12,0,Honey);
            if(k==1){
                Stroke(6*s,21,10*s,24,12,1,White);
                Slab(s*10,26,12,0,2,1,White);
            }
        }
        Jewel(0,32,9,3,crystal);
        if(k==3){
            Disc(0,23,12,3,Honey,true);
            Dot(0,19,12,Gold);
        }else{
            Slab(0,23,10,5,2,2,k==1?0xbb756a:bone);
            if(k==1)foreach(int s in sides) Slab(s*2,23,13,0,1,0,Ink);
            else {
                Slab(0,24,13,2,1,0,k==2?Ruby:Ink);
                if(k==2) Slab(0,20,13,1,1,0,White);
            }
        }
    }

    void Spirit(int k)
    {
        Height=.49f; yaw=-14; pitch=11;
        int veil=new[]{0xc6dbff,0x17c9ba,0x453261,0x41558a}[k];
        int fire=new[]{0x6aaaff,0x93ff97,0xf752af,0x58eaff}[k];
        for(int y=0;y<33;y++){
            int r=Math.Min(11,Math.Min(y/2+2,36-y));
            int x=y<13 ? (y-13)/2 : 0;
            int c=Tint(veil,.5f+y*.026f);
            for(int i=-r;i<=r;i++)
            for(int z=-r;z<=r;z++)
                if(i*i+z*z<=r*(r+1)) Dot(x+i,y,z,c|Glow);
            if(y<13) Dot(x+1,y,r,Tint(fire,1.2f)|Glow);
        }
        if(k==1){
            for(int i=0;i<16;i++){
                int x=i<6 ? i-3 : 3-(i-6)/2;
                Slab(x,29+i,0,(16-i)/2,0,(16-i)/2,fire|Glow);
            }
            Disc(0,18,11,9,0x176378); Disc(0,18,12,7,0x2cfed7|Glow);
            Slab(0,18,13,2,5,0,Black);
            Dot(0,20,14,White|Glow);
            foreach(int s in sides) Disc(s*13,24+s*6,0,2,fire|Glow,true);
            return;
        }
        foreach(int s in sides){
            Slab(11*s,13,2,2,4,2,veil);
            Slab(13*s,12,3,1,2,2,fire|Glow);
            Slab(8*s,9,0,1,3,2,fire|Glow);
        }
        if(k==2){
            Skull(0,21,11,White,fire);
            Stroke(9,5,16,33,6,1,Bronze);
            Stroke(16,33,9,35,6,1,Silver);Stroke(9,35,4,32,6,0,Light);
        }
        else if(k==3){
            Collar(25,11,BlueSteel);Band(28,30,10,Iron);
            Slab(0,29,10,1,4,1,Honey);
            Slab(0,20,11,9,2,1,Ink);
            foreach(int s in sides){
                Slab(5*s,20,13,3,0,0,fire|Glow);
                Stroke(s*9,27,s*15,34,0,1,Honey);
                Stroke(s*15,34,s*15,38,0,0,Light);
            }
            Slab(0,18,12,1,5,1,Silver);
        }
        else {
            foreach(int s in sides)Slab(s*4,22,11,1,3,0,Black);
            Disc(0,16,11,2,Ink);
            Disc(0,16,12,1,fire|Glow);
        }
        Slab(0,11,10,7,0,0,Gold);Jewel(0,10,11,3,fire);
    }

    void Jack()
    {
        Height=.244f; yaw=-19;pitch=15;
        for(int y=0;y<=22;y++){
            int r=15-(y-11)*(y-11)/17;
            for(int x=-r;x<=r;x++){
                int z=(int)Math.Sqrt((r+.45f)*(r+.45f)-x*x);
                bool seam=x==0||Math.Abs(x)==7||Math.Abs(x)==12;
                z=Math.Max(0,z-(seam?1:0));
                Slab(x,y,0,0,0,z,Tint(seam?0xa73014:0xfa6514,.64f+y*.024f));
            }
        }
        for(int y=22;y<=28;y++) Slab((y-22)/2,y,0,2,0,2,y<25?0x54814b:0x81502d);
        foreach(int s in sides){
            for(int x=2;x<=9;x++){
                int y=13+x/3;
                Slab(x*s,y,12,0,(x-1)/3,1,Ink);
                if(x>3) Slab(x*s,y,14,0,(x-3)/3,0,0xffce39|Glow);
            }
            Stroke(s,7,s*9,10,14,1,Ink);
            Stroke(s,7,s*9,10,15,0,0xffdd45|Glow);
            Dot(s*4,8,15,Ink);
        }
        Disc(0,11,15,1,Light|Glow,true);
    }

    void Pick()
    {
        Height=.408f;roll=-33; pitch=14;
        Slab(0,19,0,1,18,1,Wood);
        Slab(-1,20,2,0,16,0,Bronze);
        for(int i=1;i<14;i+=3) Slab(0,i,0,2,0,2,Iron);
        Slab(0,1,0,2,1,2,Gold);Slab(0,15,0,2,1,2,Gold);
        Slab(0,29,0,2,1,2,Honey);
        for(int x=-19;x<=19;x++){
            int y=35-(x*x/49);
            int h=(19-Math.Abs(x))/7;
            Slab(x,y,0,0,h,2,Iron);
            Slab(x,y+h,0,0,0,2,Silver);
            Dot(x,y-h,2,0x73d5ff);
        }
        Slab(0,35,0,4,4,3,Bronze);
        Jewel(0,35,4,4,Ocean);
    }
}
