using System;
using System.Collections.Generic;
using UnityEngine;
using V = UnityEngine.Vector3Int;

// One solid model per item. X runs right, Y up and positive Z towards the viewer.
// Colours use RGB in the low three bytes and an optional luminous bit.
internal sealed partial class CryptSculpt
{
    const int Glow=1<<24;
    const int Ink=0x211827,Black=0x111023,Bronze=0x974729,Gold=0xe19436,Honey=0xffc65c,
        Light=0xffe799,White=0xfff6d8,Iron=0x4e4c68,BlueSteel=0x8394b3,Silver=0xc8dded,
        Ruby=0xe32b55,Violet=0x9e50f2,Ocean=0x288ddd,Jade=0x10bc99,Wood=0x663229;
    static readonly int[] sides={-1,1};
    const int D=64;
    readonly int[,,] cells=new int[D,D,D];
    V min=V.one*D,max=V.one*-D;
    float yaw=-21,pitch=16,roll;
    public float Height {get;private set;}
    static int Tint(int color,float amount)
    {
        int C(int c)=>Mathf.Clamp(Mathf.RoundToInt((c&255)*amount),0,255);
        return C(color>>16)<<16 | C(color>>8)<<8 | C(color) | (color&Glow);
    }

    void Dot(int x,int y,int z,int c)
    {
        cells[x+32,y+6,z+32]=c;
        var p=new V(x,y,z);
        min=V.Min(min,p);max=V.Max(max,p);
    }
    int At(int x,int y,int z)=>cells[x+32,y+6,z+32];
    int At(V p)=>At(p.x,p.y,p.z);
    void Box(int x1,int y1,int z1,int x2,int y2,int z2,int c)
    {
        for(int y=y1;y<=y2;y++)
        for(int z=z1;z<=z2;z++)
        for(int x=x1;x<=x2;x++) Dot(x,y,z,c);
    }
    void Slab(int x,int y,int z,int rx,int ry,int rz,int c)=>Box(x-rx,y-ry,z-rz,x+rx,y+ry,z+rz,c);
    void Stroke(int x,int y,int tx,int ty,int z,int width,int c)
    {
        int n=Math.Max(1,Math.Max(Math.Abs(tx-x),Math.Abs(ty-y)));
        for(int i=0;i<=n;i++)
            Slab(Mathf.RoundToInt(Mathf.Lerp(x,tx,i/(float)n)),Mathf.RoundToInt(Mathf.Lerp(y,ty,i/(float)n)),z,width,width,0,c);
    }
    void Disc(int x,int y,int z,int r,int c,bool diamond=false)
    {
        for(int i=-r;i<=r;i++){
            int d=diamond ? r-Math.Abs(i) : (int)Math.Sqrt(r*r+r/2-i*i);
            Slab(x,y+i,z,d,0,0,c);
        }
    }
    void Jewel(int x,int y,int z,int r,int color,bool diamond=true)
    {
        Disc(x,y,z,r+1,Bronze,diamond);
        Disc(x,y,z+1,r,Honey,diamond);
        Disc(x,y,z+2,r-1,Tint(color,.56f)|Glow,diamond);
        if(r>=2){
            Disc(x,y,z+2,r-2,color|Glow,diamond);
            Dot(x,y+r-2,z+2,White|Glow);
            if(r>3) Dot(x-1,y+1,z+2,White|Glow);
        }
    }
    // An elliptical tier with a cut rim. A zero centre radius leaves it solid.
    void Tier(int y,int a,int b,int c,int hollow=0)
    {
        for(int z=-b;z<=b;z++)
        for(int x=-a;x<=a;x++)
        {
            float f=x*x/((a+.42f)*(a+.42f))+z*z/((b+.42f)*(b+.42f));
            if(f<=1 && f*a*a>=hollow*hollow) Dot(x,y,z,c);
        }
    }
    void Band(int y,int top,int r,int c,int hole=0)
    {
        for(;y<=top;y++) Tier(y,r,r,c,hole);
    }
    void Collar(int y,int r,int metal=Gold)
    {
        Band(y,y,r,Tint(metal,.62f));
        Band(y+1,y+1,r+1,metal);
        Band(y+2,y+2,r,Tint(metal,1.35f));
    }

    public CryptSculpt(string id)
    {
        int k=id[id.Length-1]-'1';
        if(id.StartsWith("book")) Book(k);
        else if(id.StartsWith("Goblet")) Chalice(k);
        else if(id.StartsWith("Vaza")) Urn(k);
        else if(id.StartsWith("Totem")) Totem(k);
        else if(id.StartsWith("Ghost") && id!="GhostTrap") Spirit(k);
        else switch(id)
        {
            case "Pumpkin": Jack(); break;
            case "Pickaxe": Pick(); break;
            case "Heal": Potion(false); break;
            case "Brave": Potion(true); break;
            case "Picklock": Lockpick(); break;
            case "GhostTrap": Cage(); break;
            case "Portal": Portal(); break;
            default: throw new ArgumentException(id);
        }
    }

    // Merge adjacent coplanar faces of the same colour before baking both representations.
    readonly List<Vector3> vertices=new(),normals=new();
    readonly List<Color32> colors=new();
    readonly List<Vector2> light=new();
    readonly List<int> triangles=new();

    public Mesh Bake(string name)
    {
        var mask=new int[D,D];
        var axes=new[]{V.right,V.up,V.forward};
        for(int d=0;d<3;d++)
        foreach(int side in sides)
        {
            int u=(d+1)%3,v=(d+2)%3;
            V n=axes[d]*side;
            int w=max[u]-min[u]+1,h=max[v]-min[v]+1;
            for(int layer=0;layer<=max[d]-min[d];layer++)
            {
                V start=min+axes[d]*layer;
                for(int j=0;j<h;j++)
                for(int i=0;i<w;i++)
                {
                    var p=start+i*axes[u]+j*axes[v];
                    mask[i,j]=At(p+n)==0 ? At(p) : 0;
                }
                for(int j=0;j<h;j++)
                for(int i=0;i<w;i++)
                {
                    int c=mask[i,j];
                    if(c==0) continue;
                    int dx=1,dy=1;
                    while(i+dx<w && mask[i+dx,j]==c) dx++;
                    while(j+dy<h)
                    {
                        int k=0;
                        while(k<dx && mask[i+k,j+dy]==c) k++;
                        if(k<dx) break;
                        dy++;
                    }
                    for(int y=j;y<j+dy;y++) for(int x=i;x<i+dx;x++) mask[x,y]=0;
                    Vector3 a=axes[u],b=axes[v];
                    Vector3 pos=(Vector3)start+a*(i-.5f)+b*(j-.5f)+(Vector3)n*.5f;
                    int ix=vertices.Count;
                    vertices.Add(pos);vertices.Add(pos+a*dx);vertices.Add(pos+a*dx+b*dy);vertices.Add(pos+b*dy);
                    var color=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
                    for(int k=0;k<4;k++){
                        normals.Add(n);colors.Add(color);
                        light.Add(new Vector2((c&Glow)!=0 ? 1.15f : .54f,0));
                    }
                    int first=side<0 ? 1:3, last=4-first;
                    triangles.Add(ix); triangles.Add(ix+first); triangles.Add(ix+2);
                    triangles.Add(ix); triangles.Add(ix+2); triangles.Add(ix+last);
                }
            }
        }
        var mesh=new Mesh{name=name};
        float scale=(Height>0?Height:1)/(max.y-min.y+1);
        var mid=(Vector3)(max+min)/2;
        // Only Unity's mesh changes handedness. The portrait camera looks into the XY plane.
        Vector3 World(Vector3 v)=>new Vector3(v.x,v.y,-v.z);
        mesh.SetVertices(vertices.ConvertAll(p=>World(p-mid)*scale));
        mesh.SetNormals(normals.ConvertAll(World));
        mesh.SetColors(colors);mesh.SetUVs(0,light);
        mesh.SetTriangles(triangles,0);
        return mesh;
    }
}
