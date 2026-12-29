using System.Collections.Generic;
using UnityEngine;

internal sealed partial class CryptArchitecture
{
    // The treasury always opens north. Keep both the hall and its moving parts in
    // the same world-space mesh coordinates as the rest of the crypt.
    public HallOfScales BuildScales(Vector3 entry, Material stone, List<Mesh> meshes)
    {
        const float depth = HallOfScales.Length;
        const int Violet = 0xb683ff, Aqua = 0x4dfaff;
        var room = new GameObject("Hall of Scales").transform;
        room.SetParent(root,false);
        var puzzle = room.gameObject.AddComponent<HallOfScales>();
        origin = entry;
        along = Vector3.forward;
        across = Vector3.right;
        m = new CryptMesh(room);
        m.Frame(entry,along);
        Vector3 middle = At(0,0,depth/2);
        Motes(middle,11,5.6f,depth,1320);
        m.Solid(0,-.13f,depth/2,11.2f,.26f,depth);
        m.Box(0,-.13f,depth/2,11.2f,.2f,depth,Black);
        m.Box(0,6.5f,depth/2,11.2f,.2f,depth,0x1b192e);
        for (int x=-8;x<8;x++)
        for (int z=0;z<14;z++)
            m.Box((x+.5f)*.7f,-.02f,(z+.5f)*.75f,.687f,.04f,.737f,Paving[random.Next(Paving.Length)]);
        Carpet(0,depth,0x361744);
        for(int s=-1;s<=1;s+=2)
        {
            m.Frame(At(s*3.55f,0,0),-along);
            Wall(4.1f);
            Banner();
            // Face the back of the treasury wall into the hall as well.
            m.Frame(At(s*3.55f,0,depth-.42f),along);
            Wall(4.1f);
            m.Box(0,5.39f,0,4.1f,1.98f,.28f,Stone);
            m.Frame(At(s*2.78f,0,depth-.42f),along);
            Window(2,5.7f,-s*1.6f,.76f);
            Sconce(1.61f*s);
            m.Frame(At(s*HalfSpan,0,depth/2),s*across);
            Wall(depth);
            m.Box(0,5.45f,0,depth,1.91f,.26f,0x34344d);
            m.Box(0,4.59f,-.16f,depth,.14f,.24f,Edge);
            for(int j=0;j<3;j++)
            {
                float z = 1.27f + 3.92f*j;
                m.Frame(At(s*HalfSpan,0,z),s*across);
                if (j==1 || (j==0 && s<0)) continue;
                Window(j==0 ? 0 : 2,6.7f,s*1.25f,1);
            }
            m.Frame(entry,along);
            for(int j=0;j<2;j++)
            {
                float z=4.65f+3.58f*j;
                float x = s*(j==0 ? 2.55f : 3.2f);
                float w = j==0 ? 1.04f : .83f;
                Pillar(x,z,w);
                m.Solid(x,2.25f,z,w*1.08f,4.5f,w*1.12f);
                m.Box(x,4.85f,z,w*.86f,3.15f,w*.86f,Stone);
                for(int i=0;i<12;i++)
                {
                    float px=x*(1-i/12f), y=3.25f+.33f*i-.012f*i*i;
                    m.Box(px,(6.4f+y)/2,z,.29f,6.4f-y,.62f,Stone);
                    m.Box(px,y,z,.3f,.25f,.77f,Edge);
                    m.Box(px,y+.24f,z,.3f,.07f,.79f,Brass);
                }
                m.Frame(At(x,0,z-.42f*w),along);
                Sconce(0);
                m.Frame(entry,along);
            }
            // Brass channels link the load and the sliding shutter.
            m.Box(-2.39f,.012f,6.2f+.075f*s,4.78f,.02f,.036f,Gold,.68f);
            m.Box(-4.78f+.075f*s,.012f,4.4f,.036f,.02f,3.79f,Gold,.68f);
            for(int k=0;k<4;k++)
            {
                float z=2.96f+k*.78f+s*.16f;
                m.Box(s*.215f,.032f,z,.144f,.018f,.21f,0xcfa464,.34f);
                m.Box(s*.215f,.032f,z-.165f,.128f,.018f,.064f,0x946c4e,.3f);
            }
            m.Box(s*1.35f,1.54f,depth-.32f,.065f,2.55f,.08f,Violet,1);
            Lamp(At(s*2.35f,2.6f,7.9f),0x915aff,6,3);
        }
        m.Frame(entry,Vector3.back);
        m.Box(0,5.45f,0,11.2f,1.9f,.28f,Stone);
        m.Frame(At(0,0,depth),along);
        Arch();
        m.Frame(At(1.9f,0,.89f),along);
        Brazier(false,3.5f);
        m.Frame(entry,along);
        Chandelier(4.48f,6.2f,6.4f);

        CryptMesh Moving(string name, out Transform part)
        {
            part = new GameObject(name).transform;
            part.SetParent(room,false);
            var shapes = new CryptMesh(part);
            shapes.Frame(entry,along);
            return shapes;
        }
        void FinishPart(CryptMesh part,Vector3 pos) =>
            bays.Add((part.Finish("Mechanism",stone,meshes),pos));
        BoxCollider Target(string name,Vector3 pos,Vector3 size)
        {
            var hit = new GameObject(name).AddComponent<BoxCollider>();
            hit.transform.SetParent(room,false);
            hit.transform.position = pos;
            hit.gameObject.layer = LayerMask.NameToLayer("Interactable");
            hit.isTrigger = true;
            hit.size = size;
            return hit;
        }

        // A portcullis with a seal in the same shape as the crystal.
        var gate = Moving("Treasury portcullis",out puzzle.Gate);
        gate.Frame(At(0,0,depth-.12f),along);
        gate.Solid(0,1.65f,0,2.38f,3.3f,.21f);
        for(int i=-4;i<=4;i++)
        {
            gate.Box(i*.26f,1.75f,0,.093f,3.36f,.13f,Black);
            gate.Box(i*.26f,.14f,0,.145f,.26f,.145f,Brass,.38f);
            for(int j=0;j<3;j++) gate.Box(i*.26f,.48f+.92f*j,-.09f,.111f,.11f,.13f,Gold,.56f);
        }
        for(int j=0;j<3;j++) gate.Box(0,.48f+.92f*j,0,2.4f,.135f,.18f,Brass,.31f);
        for(int i=-6;i<=6;i++)
        {
            float w=(6.6f-Mathf.Abs(i))*.12f;
            gate.Box(0,1.39f+i*.068f,-.17f,w,.07f,.14f,Gold,.69f);
            gate.Box(0,1.39f+i*.068f,-.25f,Mathf.Max(.03f,w-.2f),.07f,.05f,0x237694,.72f);
        }
        FinishPart(gate,At(0,0,depth));
        var plate = Moving("Pressure plate",out puzzle.Plate);
        plate.Frame(At(0,0,6.2f),along);
        plate.Box(0,.05f,0,1.76f,.135f,1.76f,Brass,.43f);
        plate.Box(0,.125f,0,1.63f,.025f,1.63f,0x3a253c);
        for(int i=-10;i<=10;i++)
        {
            float w=(10.5f-Mathf.Abs(i))*.067f;
            for(int s=-1;s<=1;s+=2)
                plate.Box(s*w,.145f,i*.067f,.1f,.02f,.076f,Gold,.9f);
        }
        FinishPart(plate,At(0,0,6.2f));

        // The left pier cuts the sight line from the plate to the crystal.
        Vector3 lens = At(-5.04f,1.63f,2.52f);
        puzzle.Crystal = Target("Light receiver",lens,new Vector3(.37f,1.53f,1.53f));
        m.Frame(lens,Vector3.left);
        m.Box(0,.12f,.32f,2.38f,3.5f,.32f,Black);
        for(int s=-1;s<=1;s+=2)
        {
            m.Box(s*1.1f,.19f,.09f,.11f,3.65f,.18f,Brass,.55f);
            m.Box(s*1.01f,.1f,.045f,.04f,3.44f,.12f,Aqua,.78f);
            Candles(s*1.28f,-1.63f,-.095f,3);
        }
        for(int i=0;i<56;i++)
        {
            float a=i*Mathf.PI/28, x=Mathf.Cos(a),y=Mathf.Sin(a);
            m.Box(.91f*x,.91f*y,.085f,.12f,.12f,.175f,Gold,.62f);
            if (i%7==0) m.Box(.91f*x,.91f*y,-.015f,.14f,.14f,.09f,Aqua,1);
        }
        var crystal = Moving("Prism",out puzzle.Seal);
        puzzle.Seal.position = lens;
        crystal.Frame(Vector3.zero,Vector3.left);
        for(int y=-10;y<=10;y++)
        {
            float w = (10.6f-Mathf.Abs(y))*.048f;
            crystal.Box(0,y*.066f,.02f,w*2,.067f,.19f,Aqua,1);
            crystal.Box(-w*.39f,y*.066f,-.09f,w*.92f,.067f,.11f,y>0 ? 0xd5ffff : 0x4de2ef,1);
            crystal.Box(w*.39f,y*.066f,-.09f,w*.78f,.067f,.105f,y>0 ? 0x3abbff : 0x1175db,1);
        }
        FinishPart(crystal,lens);
        var shutter=Moving("Crystal shutter",out puzzle.Shutter);
        shutter.Frame(lens,Vector3.left);
        for(int i=-4;i<=4;i++)
        {
            shutter.Box(i*.17f,0,-.22f,.158f,1.52f,.105f,0x302740);
            shutter.Box(i*.17f,0,-.28f,.037f,(4.6f-Mathf.Abs(i))*.255f,.038f,0x278597,.87f);
        }
        for(int s=-1;s<=1;s+=2) shutter.Box(0,s*.68f,-.27f,1.64f,.1f,.13f,Brass,.68f);
        FinishPart(shutter,lens);
        Lamp(lens+Vector3.right*.66f,0x24e8ff,5.6f,2.25f);

        // A counterweight in a guarded recess pulls the same linkage without a spirit.
        Vector3 handle=At(4.8f,1.48f,6.68f);
        puzzle.Handle=Target("Release chain",handle,new Vector3(.51f,1.62f,.75f));
        m.Frame(handle,Vector3.right);
        m.Box(0,1.12f,.46f,1.32f,5.1f,.43f,Walnut);
        for(int j=0;j<21;j++)
        {
            m.Box(0,.3f+j*.18f,0,j%2==0?.18f:.066f,.163f,.12f,Gold,.93f);
            m.Box(-.92f,.12f+j*.18f,.12f,.06f,.18f,.09f,Brass,.65f);
        }
        for(int i=0;i<18;i++)
        {
            float a=i*Mathf.PI/9;
            m.Box(Mathf.Cos(a)*.26f,Mathf.Sin(a)*.26f,0,.109f,.107f,.13f,Gold,.98f);
        }
        m.Box(-.92f,-.42f,.16f,1.15f,2.1f,.49f,Black);
        for (int s=-1;s<=1;s+=2)
        {
            m.Box(-.92f+s*.5f,.55f,-.16f,.092f,4.06f,.15f,Brass,.4f);
            m.Box(s*.4f,1.14f,.2f,.07f,4.9f,.14f,Gold,.46f);
            m.Box(-.92f,-.38f+s*.86f,-.125f,1.15f,.1f,.14f,Edge);
        }
        for(int j=0;j<4;j++)
        {
            float span=.09f+(j%2)*.11f;
            m.Box(-.92f,.12f-j*.21f,-.116f,span,.135f,.08f,Gold,.68f);
        }
        m.Solid(-.52f,0,.15f,2.23f,3f,.68f);
        var weight=Moving("Counterweight",out puzzle.Weight);
        weight.Frame(handle,Vector3.right);
        weight.Box(-.92f,2.1f,-.1f,.79f,1.32f,.65f,Edge);
        for(int i=-1;i<=1;i++) weight.Box(-.92f,2.1f+i*.51f,-.1f,.86f,.15f,.71f,Gold,.61f);
        FinishPart(weight,handle);
        Lamp(handle-Vector3.right*.9f,0xffad45,4.8f,3);
        bays.Add((m.Finish("Hall masonry",stone,meshes),middle));
        return puzzle;
    }
}
