using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// RGB stores the glass itself. Alpha records how far the light travels from each pane.
internal sealed class CryptAir
{
    readonly List<Texture2D> panes=new();
    readonly List<(Vector3 origin,Vector3 right,Vector3 travel,float pitch,Color32[] colors)> windows=new();
    readonly Material material;
    readonly Mesh volume;
    readonly MaterialPropertyBlock props=new();

    public CryptAir(Shader shafts)
    {
        material=new Material(shafts);
        volume=new Mesh { name="Window light bounds" };
        volume.vertices=new[]
        {
            new Vector3(-.5f,-.5f,-.5f),new Vector3(-.5f,.5f,-.5f),
            new Vector3(.5f,.5f,-.5f),new Vector3(.5f,-.5f,-.5f),
            new Vector3(-.5f,-.5f,.5f),new Vector3(-.5f,.5f,.5f),
            new Vector3(.5f,.5f,.5f),new Vector3(.5f,-.5f,.5f)
        };
        volume.triangles=new[] {0,1,2,0,2,3, 4,6,5,4,7,6, 0,4,5,0,5,1,
                                3,2,6,3,6,7, 1,5,6,1,6,2, 0,3,7,0,7,4};
        volume.UploadMeshData(true);
    }

    public void Clear()
    {
        foreach(var pane in panes) Object.Destroy(pane);
        panes.Clear();
        windows.Clear();
    }

    public void Dispose()
    {
        Object.Destroy(material);
        Object.Destroy(volume);
    }

    public void BakeShadows(Transform level)
    {
        // One physics query per lit cell on floor generation, never per frame.
        Physics.SyncTransforms();
        var hits=new RaycastHit[8];
        for(int i=0;i<windows.Count;i++)
        {
            var w=windows[i];
            var tex=panes[i];
            float distance=w.travel.magnitude;
            var direction=w.travel/distance;
            for(int j=0;j<w.colors.Length;j++)
            {
                if(w.colors[j].a==0) continue;
                var p=w.origin+w.pitch*((j%tex.width-tex.width/2)*w.right+(j/tex.width-tex.height/2)*Vector3.up);
                int count=Physics.RaycastNonAlloc(p,direction,hits,distance,1,QueryTriggerInteraction.Ignore);
                float length=distance;
                for(int k=0;k<count;k++)
                {
                    // Only permanent room geometry should cast baked shadows.
                    var col=hits[k].collider;
                    if(col is BoxCollider && col.transform.parent==level)
                        length=Mathf.Min(length,hits[k].distance);
                }
                w.colors[j].a=(byte)Mathf.RoundToInt(255*length/distance);
            }
            tex.SetPixels32(w.colors);
            tex.Apply(false,true);
        }
        windows.Clear();
    }

    public void Project(Transform root,CryptMesh frame,bool rose,Color32[] pixels,
                        float reach,float drift,float power)
    {
        var pane=new Texture2D(rose ? 47 : 19,rose ? 47 : 35,TextureFormat.RGBA32,false,true)
        {
            name="Window transmission",
            filterMode=FilterMode.Bilinear,
            wrapMode=TextureWrapMode.Clamp
        };
        panes.Add(pane);

        // Sweep the window downwards. The fragment shader clips this bounding
        // box to the slanted prism and to the first opaque surface in the view.
        float width=rose ? 4.324f : 1.6625f, height=rose ? 4.324f : 3.0625f;
        float drop=rose ? 8.3f : 3.94f;
        Vector3 start=frame.Point(0,rose ? 5.92f : 2.1675f,rose ? -.51f : -.16f);
        Vector3 inward=frame.Point(0,0,-1)-frame.Point(0,0,0);
        Vector3 side=frame.Point(1,0,0)-frame.Point(0,0,0);
        var tr=new GameObject("Shaft of light").transform;
        tr.SetParent(root,false);
        Vector3 travel=inward*reach+side*drift-Vector3.up*drop;
        windows.Add((start,side,travel,width/pane.width,pixels));
        tr.position=start+travel*.5f;
        tr.rotation=Quaternion.LookRotation(inward);
        tr.localScale=new Vector3(width+Mathf.Abs(drift),height+drop,reach);
        tr.gameObject.AddComponent<MeshFilter>().sharedMesh=volume;
        var renderer=tr.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        renderer.lightProbeUsage=LightProbeUsage.Off;
        renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
        props.SetTexture("_Glass",pane);
        props.SetVector("_Sweep",new Vector4(-drift/width,-drop/height,power,rose ? 1 : 0));
        renderer.SetPropertyBlock(props);
    }
}
