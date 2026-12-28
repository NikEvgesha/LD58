using UnityEngine;

internal sealed partial class CryptSculpt
{
    // Orthographic inventory portraits. Project the same merged faces as the game mesh.
    // Using a depth buffer here also makes asset generation work in headless Unity.
    public Texture2D Portrait()
    {
        const int size=128, ss=2, extent=size*ss;
        var zBuffer=new float[extent*extent];
        var pixels=new Color[extent*extent];
        var q=Quaternion.AngleAxis(roll,Vector3.forward)*Quaternion.Euler(pitch,yaw,0);
        var transformed=vertices.ConvertAll(p=>q*p);
        var area=new Bounds(transformed[0],Vector3.zero);
        foreach(var point in transformed) area.Encapsulate(point);
        float scale=(extent-18)/Mathf.Max(area.size.x,area.size.y);
        Vector3 Project(int i)=>(transformed[i]-area.center)*scale+Vector3.one*extent;
        var half=new Vector3(extent*.5f,extent*.5f,0);
        for(int i=0;i<vertices.Count;i+=4)
        {
            var n=q*normals[i];
            if(n.z<.0001f) continue;
            var p=Project(i)-half;
            var u=Project(i+1)-half-p;
            var v=Project(i+3)-half-p;
            float det=u.x*v.y-u.y*v.x;
            if(Mathf.Abs(det)<.0001f) continue;
            var lo=Vector3.Min(Vector3.Min(p,p+u),Vector3.Min(p+v,p+v+u));
            var hi=Vector3.Max(Vector3.Max(p,p+u),Vector3.Max(p+v,p+v+u));
            bool gem=light[i].x>1;
            Color albedo=colors[i];
            bool metal=albedo.r>.51f && albedo.g>.35f && albedo.b<albedo.g*.77f;
            float shade=gem ? 1.14f : .67f+.39f*n.z+.42f*n.y-.21f*n.x;
            for(int y=(int)lo.y;y<=hi.y;y++)
            for(int x=(int)lo.x;x<=hi.x;x++)
            {
                float a=((x+.5f-p.x)*v.y-(y+.5f-p.y)*v.x)/det;
                float b=((y+.5f-p.y)*u.x-(x+.5f-p.x)*u.y)/det;
                if(a<0||b<0||a>1||b>1) continue;
                float z=p.z+u.z*a+v.z*b;
                int at=x+y*extent;
                if(z<zBuffer[at]) continue;
                zBuffer[at]=z;
                float glint=Mathf.Abs(x-.29f*y-extent*.14f);
                float gleam=glint<9 ? .42f : glint<17 ? .16f : 0;
                float strength=shade*(.85f+.27f*y/extent)+gleam*(metal ? 1 : .16f);
                var color=albedo*strength;
                if(metal) color+=new Color(.72f,.66f,.37f)*gleam;
                color.a=1;
                pixels[at]=color;
            }
        }
        // Fine ivory bevel on the lit edge, plum ink at overlaps and around the silhouette.
        var result=new Color32[size*size];
        for(int y=2;y<extent-2;y++)
        for(int x=2;x<extent-2;x++)
        {
            int i=x+y*extent;
            if(zBuffer[i]==0) continue;
            if(zBuffer[i+2*extent-1]<zBuffer[i]-6)
                pixels[i]=Color.Lerp(pixels[i],new Color(1,.93f,.76f),.28f);
            else if(zBuffer[i-2*extent+1]>zBuffer[i]+6 || zBuffer[i-2*extent+1]==0)
                pixels[i]*=.72f;
            pixels[i].a=1;
        }
        for(int y=0;y<size;y++)
        for(int x=0;x<size;x++)
        {
            Color c=Color.clear;
            for(int j=0;j<ss;j++)
            for(int i=0;i<ss;i++) c+=pixels[(x*ss+i)+(y*ss+j)*extent];
            if(c.a>0) { float alpha=c.a/(ss*ss);c/=c.a;c.a=alpha; }
            else if(x>=2 && y>=2 && x<size-2 && y<size-2)
            {
                for(int j=-2;j<=2;j++) for(int i=-2;i<=2;i++)
                    if(i*i+j*j<=5 && zBuffer[(x+i+(y+j)*extent)*ss]>0)
                        c=new Color(.054f,.036f,.094f,.96f);
            }
            result[x+y*size]=c;
        }
        var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);
        tex.SetPixels32(result);
        tex.Apply();
        return tex;
    }
}
