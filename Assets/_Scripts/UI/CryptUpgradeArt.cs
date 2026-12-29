using System;
using UnityEngine;

internal sealed partial class CryptArt
{
    // The three permanent purchases have matching gilt sockets, each with its own glass.
    public Sprite UpgradeEmblem(int kind) => Get("Upgrade " + kind, 87, 87, () =>
    {
        int hue = kind switch { 0 => 0xff9328, 1 => 0xff3157, _ => 0x9e61ff };
        var glass = Tint(hue);
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            int dx = x - 43, dy = y - 43;
            int u = Math.Abs(dx), v = Math.Abs(dy);
            int edge = Math.Max(2*u, 2*v + u);
            if (edge > 82) continue;
            float light = Mathf.Clamp01(1 - Mathf.Sqrt(u*u + v*v) / 46);
            float ray = Mathf.Cos(16 * Mathf.Atan2(dy, dx));
            var c = Color32.Lerp(Tint(0x100e20), glass, .04f + light * light * .93f +
                (ray > .36f ? .12f * light : 0));
            if (edge >= 81) c = Tint(Ink);
            else if (edge >= 79) c = Tint(dx + dy < 0 ? Gold : Bronze);
            else if (edge >= 77) c = Tint(Dark);
            else if (edge >= 73 && edge < 75) c = Color32.Lerp(Tint(0x221c32), glass, .48f);
            pixels[(h-1-y)*w+x] = c;
        }
        for (int s = -1; s <= 1; s += 2)
        {
            Gem(43, 43 + s*39, 2, hue);
            Gem(43 + s*39, 43, 2, hue);
            for (int t = -1; t <= 1; t += 2)
                Diamond(43 + s*38, 43 + t*20, 1, Light);
        }

        void Spark(int x, int y, int r)
        {
            Box(x-r, y, 2*r+1, 1, hue);
            Box(x, y-r-1, 1, 2*r+3, hue);
            Diamond(x, y, 1, Shine);
        }
        Spark(17, 28, 3);
        Spark(70, 55, 3);
        Spark(67, 24, 1);
        Spark(21, 59, 1);
        switch (kind)
        {
            case 0: AmberLantern(); break;
            case 1: WingedRuby(); break;
            default: AmethystWard(); break;
        }
    });

    void AmberLantern()
    {
        Disc(43, 21, 10, Ink, Ink);
        Disc(43, 21, 8, Light, Bronze);
        Disc(43, 21, 6, Gold, Gold);
        Disc(43, 21, 5, Ink, Ink);
        Box(40, 13, 6, 2, Shine);
        Box(25, 32, 37, 31, Ink);
        for (int j = 0; j < 25; j++)
        {
            int r = Math.Min(12, 4 + j);
            Box(43-r, 35+j, 2*r+1, 1, j < 7 ? 0x64213a : j < 17 ? 0x9c2c20 : 0xe85819);
        }
        // Curled flame and its bright core, seen through the pointed window.
        for (int s = -1; s <= 1; s += 2)
        {
            int x = 43 + 15*s;
            Box(x-1, 34, 3, 26, Bronze);
            Box(x-1, 36, 2, 22, Gold);
            Box(x-1, 38, 1, 13, Shine);
            Line(43 + s*12, 42, 43 + s*5, 35, Light);
            Gem(x, 55, 2, 0xf97226);
        }
        for (int j = 0; j < 22; j++)
        {
            int r = j < 11 ? j/2 : Math.Min(9, 27-j);
            int x = 43 + (j < 9 ? 4 - j : Math.Min(0, j-14));
            Box(x-r, 37+j, 2*r+1, 1, 0xff9413);
        }
        for (int j = 0; j < 10; j++)
            Box(49-j/2, 44+j, 1 + j/2, 1, 0xffb927);
        Disc(43, 53, 6, 0xffd628, 0xffe351);
        Diamond(43, 50, 5, 0xffdf35);
        Diamond(43, 53, 4, 0xfffeed);
        Box(41, 53, 5, 5, 0xfffeed);
        // Faceted copper roof, cornices and a hanging drop.
        Gem(43, 19, 3, 0xc83146);
        for (int j = 0; j <= 9; j++)
        {
            int r = 6+j;
            Box(41-r, 22+j, 2*r+5, 1, Ink);
            if (j == 0) continue;
            Box(43-r, 22+j, 2*r+1, 1, Bronze);
            Box(43-r, 22+j, r+2, 1, Gold);
            Box(43-r, 22+j, 4, 1, Light);
            Box(42-j/3, 22+j, 3+2*(j/3), 1, 0xffbd53);
        }
        Diamond(43, 66, 8, Ink);
        Gem(43, 67, 5, 0xdb3d30);
        for (int y = 31; y <= 60; y += 29)
        {
            Box(22, y-1, 43, 7, Ink);
            Box(24, y, 39, 4, Bronze);
            Box(24, y, 37, 3, Gold);
            Box(25, y, 31, 1, Light);
            Box(28, y, 9, 2, Shine);
        }
    }

    void WingedRuby()
    {
        for (int s = -1; s <= 1; s += 2)
        for (int i = 2; i >= 0; i--)
        {
            int span = 35 - i*3;
            for (int j = 12; j <= span; j++)
            {
                int x = 43 + s*j;
                int y = 35 + i*6 - (j-12)*(j-12)/50;
                int size = Math.Min(10, (span-j)*2+2);
                Box(x, y-1, 1, size+3, Ink);
                Box(x, y+1, 1, size, Bronze);
                Box(x, y, 1, size-1, Gold);
                Box(x, y, 1, Math.Min(3, size), Light);
                Dot(x, y, Shine);
            }
        }
        for (int i = -20; i <= 20; i++)
        {
            int u = Math.Abs(i);
            int top = 26 + Math.Max(0, 6-u) + Math.Max(0, u-13);
            int bottom = 64 - u;
            Box(43+i, top-4, 1, bottom-top+10, Ink);
            Box(43+i, top-2, 1, bottom-top+6, i < 0 ? Light : Gold);
            Box(43+i, top-1, 1, bottom-top+4, 0x721735);
            if (u >= 19) continue;
            Box(43+i, top, 1, bottom-top, i < 0 ? 0xff4152 : 0xe51d43);
            Box(43+i, top, 1, 4, i < 0 ? 0xff9984 : 0xff6471);
            Box(43+i, bottom-4, 1, 4, 0xb30d36);
            if (u > 12) Box(43+i, top+4, 1, bottom-top-5, 0xc51640);
            int facet = Math.Max(0, 18 - 2*u);
            if (facet > 0) Box(43+i, bottom-facet, 1, facet, i < 0 ? 0xd90c37 : 0x970e3a);
        }
        // A gold side setting and a white reflected star on the upper left facet.
        Gem(23, 41, 3, 0xff9854);
        Gem(63, 41, 3, 0xff9854);
        Box(28, 34, 11, 2, Shine);
        Box(33, 29, 2, 12, Shine);
        Diamond(34, 35, 3, 0xfffcde);
        Box(50, 28, 6, 2, 0xffcebc);
        Diamond(43, 18, 4, Gold);
        Diamond(43, 18, 2, Shine);
    }

    void AmethystWard()
    {
        // High centre ridge with a tapered lower point and a silver inner rim.
        for (int i = -23; i <= 23; i++)
        {
            int u = Math.Abs(i);
            int top = 15 + Math.Min(10, (u*2+1)/3);
            int bottom = 70 - u*2/3 - Math.Max(0, u-14);
            int x = 43+i;
            Box(x, top-2, 1, bottom-top+6, Ink);
            if (u >= 22) continue;
            Box(x, top, 1, bottom-top+2, i < 0 ? Light : Gold);
            Box(x, bottom-2, 1, 4, Bronze);
            if (u >= 19) continue;
            Box(x, top+3, 1, bottom-top-6, 0x28183f);
            Box(x, top+5, 1, bottom-top-10, 0xb897ff);
            if (u >= 16) continue;
            Box(x, top+7, 1, bottom-top-14, i < 0 ? 0x6737b4 : 0x402174);
            Box(x, top+7, 1, 5, i < 0 ? 0x8558df : 0x643bbc);
        }
        Gem(43, 19, 4, 0x50eaff);
        Gem(43, 65, 3, 0xab61ff);
        for (int i = -14; i <= 14; i++)
        {
            int r = 8 - i*i/24;
            Box(43+i, 41-r, 1, 2*r+5, 0x140e35);
            Box(43+i, 43-r, 1, 2*r+1, i < 0 ? 0xd3ffff : 0x8cffff);
        }
        Disc(43, 43, 8, 0x1a254e, 0x382368);
        Disc(43, 43, 6, 0x16c1ee, 0x48fffd);
        for (int y = -6; y <= 6; y++)
        {
            int r = 2 - Math.Abs(y)/3;
            Box(43-r, 43+y, 2*r+1, 1, Ink);
        }
        Diamond(40, 40, 2, 0xffffff);
        Diamond(43, 56, 2, 0x94ffff);
        for (int s = -1; s <= 1; s += 2)
            Gem(43+s*20, 43, 3, 0x66deff);
    }
}
