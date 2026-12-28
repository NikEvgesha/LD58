using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// All block faces in one bay share a mesh. Coordinates can be turned to face any wall.
internal sealed class CryptMesh
{
    readonly List<Vector3> vertices = new();
    readonly List<Vector3> normals = new();
    readonly List<Color32> colors = new();
    readonly List<Vector2> effects = new();
    readonly List<int> indices = new();
    Vector3 origin, right, forward;
    readonly Transform root;

    public CryptMesh(Transform root) => this.root = root;

    public void Frame(Vector3 center, Vector3 outward)
    {
        origin = center;
        forward = outward;
        right = Vector3.Cross(Vector3.up, forward);
    }

    public Vector3 Point(float x, float y, float z) => origin + x*right + y*Vector3.up + z*forward;

    public static Color32 ColorOf(int rgb) => new((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    void Quad(Vector3 p, Vector3 u, Vector3 v, Vector3 n, Color32 color, Vector2 effect)
    {
        int start = vertices.Count;
        vertices.Add(p-u-v); vertices.Add(p+u-v); vertices.Add(p+u+v); vertices.Add(p-u+v);
        for (int i = 0; i < 4; i++) { normals.Add(n); colors.Add(color); effects.Add(effect); }
        indices.Add(start); indices.Add(start+1); indices.Add(start+2);
        indices.Add(start); indices.Add(start+2); indices.Add(start+3);
    }

    public void Box(float x, float y, float z, float w, float h, float d, int rgb, float glow = 0, float wave = 0)
    {
        Vector3 p = Point(x,y,z), u = right*(w/2), v = Vector3.up*(h/2), t = forward*(d/2);
        Color32 color = ColorOf(rgb);
        var effect = new Vector2(glow,wave);
        Quad(p-t,-u,v,-forward,color,effect);
        Quad(p+t,u,v,forward,color,effect);
        Quad(p+u,-t,v,right,color,effect);
        Quad(p-u,t,v,-right,color,effect);
        Quad(p+v,u,-t,Vector3.up,color,effect);
        Quad(p-v,u,t,Vector3.down,color,effect);
    }

    public void Pane(float x, float y, float z, float w, float h, int rgb, float glow = 1) =>
        Quad(Point(x,y,z), -right*(w/2), Vector3.up*(h/2), -forward, ColorOf(rgb), new Vector2(glow,0));

    public void Halo(Vector3 center, float size, int rgb)
    {
        Quad(center, Vector3.zero, Vector3.zero, Vector3.up, ColorOf(rgb), Vector2.zero);
        int start = effects.Count - 4;
        effects[start] = new Vector2(-size,-size);
        effects[start+1] = new Vector2(size,-size);
        effects[start+2] = new Vector2(size,size);
        effects[start+3] = new Vector2(-size,size);
    }

    public BoxCollider Solid(float x, float y, float z, float w, float h, float d)
    {
        var box = root.gameObject.AddComponent<BoxCollider>();
        box.center = Point(x,y,z);
        box.size = forward.x == 0 ? new Vector3(w,h,d) : new Vector3(d,h,w);
        return box;
    }

    public MeshRenderer Finish(string name, Material material, List<Mesh> owned)
    {
        if (vertices.Count == 0) return null;
        var mesh = new Mesh { name = name };
        if (vertices.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetColors(colors);
        mesh.SetUVs(0,effects);
        mesh.SetTriangles(indices,0);
        mesh.bounds = new Bounds(mesh.bounds.center, mesh.bounds.size + Vector3.one * 2);
        mesh.UploadMeshData(true);
        owned.Add(mesh);
        var go = new GameObject(name);
        go.transform.SetParent(root,false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        bool opaque = material.renderQueue < (int)RenderQueue.Transparent;
        renderer.shadowCastingMode = opaque ? ShadowCastingMode.On : ShadowCastingMode.Off;
        renderer.receiveShadows = opaque;
        return renderer;
    }
}
