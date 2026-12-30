using System.Collections.Generic;
using UnityEngine;

internal sealed partial class CryptArchitecture
{
    public const float StairRise = 1.35f, StairRun = 3f;
    const int Steps = 10;

    // Insert the entire flight between the two existing thresholds. Everything
    // in the original six-metre bays, including the boulder run, stays level.
    public void BuildStairs(CryptPlan plan, Material stone, List<Mesh> meshes)
    {
        for (int i = 0; i < plan.Count; i++)
        for (int d = 0; d < 2; d++)
        {
            if (!plan.Open(i,d)) continue;
            int j = plan.Next(i,d);
            int rise = plan.Level(j) - plan.Level(i);
            if (rise == 0) continue;

            Vector3 uphill = Axes[d] * rise;
            Vector3 foot = Center(plan,rise > 0 ? i : j) + uphill * (Pitch/2);
            Vector3 travel = uphill * StairRun + Vector3.up * StairRise;
            Vector3 mid = foot + travel * .5f;

            // One continuous walking surface. Its upper face meets both flat
            // floors exactly, so the camera never steps up a series of boxes.
            var ramp = new GameObject($"Slope {i}-{j}").transform;
            ramp.SetParent(root,false);
            ramp.SetPositionAndRotation(mid, Quaternion.LookRotation(travel));
            var floor = ramp.gameObject.AddComponent<BoxCollider>();
            floor.center = Vector3.down * .12f;
            floor.size = new Vector3(2*Hall,.24f,travel.magnitude);

            var gallery = new GameObject($"Stairs {i}-{j}").transform;
            gallery.SetParent(root,false);
            m = new CryptMesh(gallery);
            m.Frame(foot,uphill);
            StairTreads();
            const float roof = 4.5f + StairRise;
            m.Box(0,roof+.05f,StairRun/2,3.1f,.1f,StairRun,Black);
            m.Box(0,4.5f+StairRise/2,.06f,3.1f,StairRise,.18f,Stone);
            for (int s = -1; s <= 1; s += 2)
            {
                var outward = Vector3.Cross(Vector3.up,uphill) * s;
                m.Frame(mid+outward*Hall,outward);
                StairWall();
            }
            Motes(mid,2,2.9f,2,52);
            bays.Add((m.Finish("Processional stairs",stone,meshes),mid));
        }
    }

    void StairTreads()
    {
        const float depth = StairRun/Steps, rise = StairRise/Steps;
        int velvet = style == 0 ? 0x263773 : style == 1 ? 0x61152a : 0x4b225f;
        int seam = style == 0 ? 0x121b40 : style == 1 ? 0x300e1a : 0x291433;
        // A metal threshold separates the landing carpet from the first drop.
        m.Box(0,StairRise-.033f,StairRun,2.24f,.077f,.044f,Brass);
        m.Box(0,StairRise+.009f,StairRun-.022f,2.24f,.012f,.05f,Gold,.18f);
        for (int k=0; k<Steps; k++)
        {
            float z = (k+.5f)*depth, y = (k+.5f)*rise;
            m.Box(0,y-rise*.8f,z,3,rise*1.3f,depth-.014f,Black);
            m.Box(0,y-.079f,z,2.99f,.119f,depth-.008f,Masonry[(k+1)%Masonry.Length]);
            m.Box(0,y-.022f,z,2.95f,.044f,depth+.012f,Edge);
            m.Box(0,y+.004f,z,1.21f,.012f,depth,velvet);
            m.Box(0,y-rise/2,z-depth/2-.009f,1.21f,rise,.02f,velvet);
            // The risers are hidden from above. Give every tread a visible edge.
            m.Box(0,y+.012f,z-depth/2+.022f,1.21f,.006f,.042f,seam);
            for (int s=-1; s<=1; s+=2)
            {
                m.Box(s*.49f,y+.015f,z,.034f,.008f,depth,Gold,.21f);
                m.Box(s*.49f,y-rise/2,z-depth/2-.021f,.034f,rise,.009f,Brass,.15f);
                m.Box(s*.42f,y+.012f,z,.047f,.009f,.047f,Brass);
                m.Box(s*.91f,y-.027f,z-depth/2-.011f,.56f,.028f,.027f,Brass,.2f);
                m.Box(s*.91f,y+.003f,z-depth/2+.014f,.56f,.01f,.032f,Gold,.21f);
                m.Box(s*1.32f,y+.025f,z,.36f,.36f,depth,Stone);
                m.Box(s*1.32f,y+.21f,z,.37f,.036f,depth-.01f,Edge);
                m.Box(s*1.16f,y+.231f,z,.032f,.014f,depth,Brass,.28f);
            }
        }
    }

    // A pair of lancet lights gives the landings a colour visible from both
    // directions. All dimensions are relative to the middle of the flight.
    void StairWall()
    {
        const float top = 4.5f + StairRise;
        m.Solid(0,2.25f,.02f,StairRun,top,.32f);
        m.Box(0,2.25f,.11f,StairRun,top,.23f,Black);
        for (int row=0; row<15; row++)
        {
            for (int i=0; i<4; i++)
                m.Box((i-1.5f)*.75f,(row+.5f)*.39f-StairRise/2,-.03f,.739f,.375f,.09f,
                    Masonry[(row*3+i*5)%Masonry.Length]);
        }
        for (int s=-1; s<=1; s+=2)
        {
            m.Box(s*.52f,2.02f,-.12f,.21f,2.86f,.18f,Stone);
            m.Box(s*.52f,2.02f,-.22f,.064f,2.85f,.052f,Edge);
            m.Box(s*.52f,2.79f,-.2f,.28f,.13f,.21f,Brass);
            m.Box(s*.52f,2.92f,-.2f,.31f,.13f,.21f,Edge);
        }
        m.Box(0,.68f,-.125f,1.25f,.24f,.25f,Stone);
        m.Box(0,.82f,-.16f,1.34f,.052f,.32f,Brass);
        int[] glass = Glass[style];
        for (int row=0; row<25; row++)
        {
            int half = 4 - Mathf.Max(0,row-20);
            float y = .91f+row*.107f;
            for (int x=-half; x<=half; x++)
            {
                int ax = Mathf.Abs(x), dy = row-10, r = ax+Mathf.Abs(dy);
                int tint = r==0 ? Ivory : r==1 || r==4 ? Gold :
                    ax==half ? glass[3] : r<4 ? glass[4] : glass[(row+ax)%3];
                // Echo the sword and the skull from the larger chapel windows.
                if (style == 1 && Mathf.Abs(dy)<=5 && ax<4)
                    tint = ax==0 || dy==-2 && ax<=2 ? Gold : glass[1];
                if (style == 2 && Mathf.Abs(dy)<=4 && ax<4)
                {
                    bool bone = dy>=-1 ? ax*ax+dy*dy<=11 : dy>=-3 && ax<3 && ax!=1;
                    if (dy==1 && ax>0 && ax<3 || dy==-1 && ax==0) bone=false;
                    tint = bone ? glass[4] : glass[0];
                }
                m.Pane(x*.095f,y,-.135f,.09f,.101f,tint);
            }
            if (row>=20) for (int s=-1; s<=1; s+=2)
                m.Box(s*(half+1)*.095f,y,-.18f,.126f,.109f,.14f,Brass);
        }
        Lamp(m.Point(0,1.95f,-.42f),FloorLight[style],4.7f,3.1f);
        halos.Halo(m.Point(0,1.98f,-.21f),1.3f,glass[3]);
    }
}
