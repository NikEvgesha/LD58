using System.Collections.Generic;
using UnityEngine;

internal static class PlateArt
{
    const int Iron = 0x242334, Bronze = 0x965030, Gold = 0xe6a550, Bone = 0xffe3a2;
    const int Ember = 0xff401a, Fire = 0xffad40;

    // The same death mask is inlaid in the tread and carved on both sides of the stone.
    static readonly string[] Mask =
    {
        ".g...g.",
        ".ggggg.",
        "ggbbbgg",
        "geegeeg",
        ".bb.bb.",
        ".b.b.b.",
        "..ggg.."
    };

    static CryptMesh Begin(Transform root)
    {
        var mesh = new CryptMesh(root);
        mesh.Frame(Vector3.zero, Vector3.forward);
        return mesh;
    }

    internal static Transform Plate(Transform root, bool boulder, Material stone, List<Mesh> meshes)
    {
        var rim = Begin(root);
        rim.Box(0, .017f, 0, 1.30f, .034f, 1.22f, Iron, .2f);
        for (int s = -1; s <= 1; s += 2)
        {
            rim.Box(s*.595f, .039f, 0, .092f, .018f, 1.02f, Bronze, .33f);
            rim.Box(0, .039f, s*.555f, 1.10f, .018f, .092f, Bronze, .33f);
            rim.Box(s*.57f, .047f, 0, .018f, .005f, .91f, Gold, .52f);
            rim.Box(0, .047f, s*.53f, .99f, .005f, .018f, Gold, .52f);
            for (int t = -1; t <= 1; t += 2)
            {
                rim.Box(s*.582f, .043f, t*.542f, .126f, .021f, .126f, 0x644135, .32f);
                rim.Box(s*.582f, .054f, t*.542f, .076f, .012f, .076f, Gold, .54f);
                rim.Box(s*.582f, .061f, t*.542f, .043f, .008f, .043f, Ember, .93f);
            }
        }
        rim.Finish("Riveted pressure socket", stone, meshes);

        var slab = Begin(root);
        slab.Box(0, .06f, 0, 1.06f, .06f, .98f, 0x56414a, .25f);
        slab.Box(0, .09f, 0, 1.02f, .01f, .94f, 0xb88250, .44f);
        slab.Box(0, .097f, 0, .97f, .012f, .89f, 0x302e40, .25f);
        if (boulder)
        {
            // Teeth around the seal double as motion lines pointing down the track.
            for (int s = -1; s <= 1; s += 2)
            {
                slab.Box(s*.374f, .105f, .148f, .033f, .007f, .34f, Gold, .65f);
                slab.Box(s*.37f, .105f, -.102f, .067f, .007f, .086f, Ember, 1);
                slab.Box(s*.319f, .105f, -.202f, .067f, .007f, .086f, Ember, 1);
            }
            for (int row = 0; row < 7; row++)
            for (int col = 0; col < 7; col++)
            {
                char c = Mask[row][col];
                if (c == '.') continue;
                int color = c == 'e' ? Ember : c == 'b' ? Bone : Gold;
                slab.Box((col-3)*.091f, .105f, (3-row)*.104f, .091f, .008f, .104f, color, c == 'e' ? 1 : .8f);
            }
        }
        else
        {
            for (int i = -1; i <= 1; i++)
            {
                float z = i*.269f;
                float x = i == 0 ? -.05f : .05f;
                slab.Box(x+.03f, .105f, z, .58f, .007f, .047f, Gold, .76f);
                for (int step = 0; step < 3; step++)
                    slab.Box(x-.362f+step*.069f, .106f, z, .069f, .009f, .067f+step*.071f, Bone, .88f);
                for (int side = -1; side <= 1; side += 2)
                {
                    slab.Box(x+.237f, .106f, z+side*.041f, .12f, .009f, .05f, Ember, 1);
                    slab.Box(x+.302f, .106f, z+side*.081f, .12f, .009f, .03f, Fire, 1);
                }
            }
        }
        return slab.Finish(boulder ? "Death mask tread" : "Volley tread", stone, meshes).transform;
    }

    internal static Transform Warning(Transform root, bool boulder, float chuteZ, Material stone, List<Mesh> meshes)
    {
        var rim = Begin(root);
        for (int s = -1; s <= 1; s += 2)
        {
            rim.Box(s*.598f, .05f, 0, .076f, .012f, .946f, Ember, 1);
            rim.Box(0, .05f, s*.558f, 1.024f, .012f, .076f, Ember, 1);
            rim.Box(s*.598f, .057f, 0, .021f, .006f, .87f, Fire, 1);
            rim.Box(0, .057f, s*.558f, .95f, .006f, .021f, Fire, 1);
        }
        if (boulder)
        {
            // Show the landing footprint before the stone enters the field of view.
            rim.Frame(Vector3.forward*chuteZ,Vector3.forward);
            for (int i=-6; i<=6; i++)
            for (int j=-6; j<=6; j++)
            {
                int r2 = i*i+j*j;
                if (r2>=29 && r2<=42)
                    rim.Box(i*.10f,.036f,j*.10f,.10f,.014f,.10f,Ember,1);
                else if (Mathf.Abs(i)==Mathf.Abs(j) && Mathf.Abs(i)<=3)
                    rim.Box(i*.09f,.038f,j*.09f,.09f,.014f,.09f,Fire,1);
            }
        }
        // Paired chevrons on the floor point away from the launcher.
        rim.Frame(Vector3.zero, boulder ? Vector3.back : Vector3.left);
        for (int i = 0; i < 2; i++)
        for (int step = -3; step <= 3; step++)
            rim.Box(step*.106f, .025f, 1.01f+i*.30f-Mathf.Abs(step)*.08f,
                .106f, .018f, .114f, step == 0 ? Fire : Ember, 1);
        return rim.Finish("Armed pressure seal", stone, meshes).transform;
    }

    internal static Transform Boulder(Transform root, Material stone, List<Mesh> meshes)
    {
        var ball = Begin(root);
        // One continuous column per (x, y) hides the interior and keeps the pivot at the centre.
        const float unit = .094f;
        for (int ix = -6; ix <= 6; ix++)
        for (int iy = -6; iy <= 6; iy++)
        {
            int depthSquared = 40-ix*ix-iy*iy;
            if (depthSquared < 0) continue;
            float x = ix*unit, y = iy*unit;
            float half = (Mathf.Floor(Mathf.Sqrt(depthSquared))+.5f)*unit;
            int ax = Mathf.Abs(ix), ay = Mathf.Abs(iy);
            int tone = (ix*ix+iy*5+ix*iy+80) % 3;
            int rock = tone == 0 ? 0x393448 : tone == 1 ? 0x494052 : 0x2e2c3e;
            bool band = ax == 4;
            if (band) half += .018f;
            ball.Box(x, y, 0, unit, unit, 2*half, band ? Bronze : rock, band ? .38f : .22f);

            if (band)
            {
                ball.Box(x, y, 0, .048f, unit, 2*half+.014f, Gold, .48f);
                if (ay % 2 == 0)
                    ball.Box(x, y, 0, .059f, .054f, 2*half+.046f, 0xffd078, .64f);
            }
            else if (ax <= 3 && ay <= 3)
            {
                char c = Mask[3-iy][ix+3];
                if (c == '.') continue;
                int color = c == 'e' ? Ember : c == 'b' ? 0xbf9865 : 0x845439;
                ball.Box(x, y, 0, .088f, .088f, 2*half+.031f, color, c == 'e' ? 1 : .4f);
                if (c == 'e') ball.Box(x, y, 0, .064f, .04f, 2*half+.041f, 0xffc24b, 1);
            }
            else if (ax == 5 || (ay >= 4 && ix == (ay % 2 == 0 ? 0 : iy/5)))
            {
                float offset = (iy % 2 == 0 ? 1 : -1)*.018f;
                ball.Box(x+offset, y, 0, .03f, unit, 2*half+.015f, Ember, .97f);
                ball.Box(x, y, 0, .064f, .024f, 2*half+.018f, Fire, .91f);
            }
        }

        // Capped axles stay visible when the mask rolls under the stone.
        for (int s = -1; s <= 1; s += 2)
        {
            ball.Box(s*.612f, 0, 0, .014f, .24f, .24f, Bronze, .4f);
            ball.Box(s*.621f, 0, 0, .014f, .17f, .17f, Gold, .54f);
            ball.Box(s*.627f, 0, 0, .014f, .12f, .12f, Iron, .22f);
            ball.Box(s*.632f, 0, 0, .014f, .08f, .08f, Ember, 1);
        }
        return ball.Finish("The rolling reliquary", stone, meshes).transform;
    }

    internal static void Chute(Transform root, float z, Material stone, List<Mesh> meshes)
    {
        var chute = new CryptMesh(root);
        var center = new Vector3(0, 0, z);
        chute.Frame(center, Vector3.forward);
        chute.Box(0, 4.46f, 0, 1.75f, .04f, 1.75f, 0x0f0d18);
        // Each side owns one corner post, leaving a clear 1.36 m aperture.
        for (int i = 0; i < 4; i++)
        {
            var outward = i == 0 ? Vector3.back : i == 1 ? Vector3.left : i == 2 ? Vector3.forward : Vector3.right;
            chute.Frame(center, outward);
            chute.Box(0, 4.05f, .778f, 1.36f, .8f, .156f, Iron, .18f);
            chute.Box(.778f, 4.01f, .778f, .188f, .88f, .188f, 0x483d4b, .23f);
            chute.Box(.778f, 3.584f, .778f, .196f, .085f, .196f, Gold, .42f);
            chute.Box(0, 3.724f, .777f, 1.366f, .074f, .194f, Bronze, .41f);
            chute.Box(0, 3.653f, .777f, 1.366f, .033f, .18f, Gold, .52f);
            for (int tooth = -2; tooth <= 2; tooth++)
            {
                float x = tooth*.257f;
                chute.Box(x, 3.65f, .775f, .15f, .212f, .18f, 0x493439, .3f);
                chute.Box(x, 3.534f, .775f, .124f, .03f, .146f, Bronze, .42f);
                chute.Box(x, 3.523f, .775f, .048f, .028f, .096f, Ember, .96f);
            }
        }
        chute.Finish("Boulder portcullis", stone, meshes);
    }
}
