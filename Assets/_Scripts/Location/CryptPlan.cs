using System;
using System.Collections.Generic;

public enum CryptRoom { None, Cathedral, Library, Cemetery, Treasury }

internal readonly struct PlateSite
{
    public readonly int Forward;
    public readonly bool Boulder;
    public int Right => (Forward + 1) % 4;

    public PlateSite(int forward, bool boulder)
    {
        Forward = forward;
        Boulder = boulder;
    }
}

// Wings attach to exterior walls. A pair of doors makes a bypass between two bays.
public readonly struct CryptWing
{
    public readonly CryptRoom Room;
    public readonly int Side, First, Second;
    public bool Through => Second >= 0;

    public CryptWing(CryptRoom room, int side, int first, int second = -1)
    {
        Room = room;
        Side = side;
        First = first;
        Second = second;
    }
}

// Pure grid data. Each edge is carved in both directions before any art is placed.
public sealed class CryptPlan
{
    public readonly int Width, Height, Floor, Start, Exit;
    public readonly Openings[] Doors;
    public readonly bool[] Hearth;
    public readonly List<int> Route = new List<int>();
    public readonly int[] Distance;
    readonly int[] distanceToExit;
    public readonly CryptWing[] Wings;
    internal readonly PlateSite?[] Plates;
    readonly (int level, int extra)[] columns, rows;
    public int Count => Doors.Length;
    public int SafeSteps => Floor + 1;
    public int Level(int cell) => columns[cell % Width].level - columns[Start].level + rows[cell / Width].level;
    public int ExtraX(int cell) => columns[cell % Width].extra - columns[Start].extra;
    public int ExtraZ(int cell) => rows[cell / Width].extra;

    public CryptPlan(int floor, int seed)
    {
        if (floor < 1 || floor > 3) throw new ArgumentOutOfRangeException(nameof(floor));
        Floor = floor;
        Width = 3 + floor;
        Height = 4 + floor;
        Doors = new Openings[Width * Height];
        Hearth = new bool[Count];
        Start = Width / 2;
        var random = new Random(seed);
        Carve(random);
        AddLoops(random, floor * 2);

        var parent = new int[Count];
        Distance = Distances(new[] { Start }, parent);
        Exit = Start;
        for (int i = 0; i < Count; i++)
            if (Degree(i) < 4 && Distance[i] > Distance[Exit]) Exit = i;
        distanceToExit = Distances(new[] { Exit });
        for (int i = Exit; i != Start; i = parent[i]) Route.Add(i);
        Route.Add(Start);
        Route.Reverse();

        // Guarantee a chain of refuges along the main route, then cover distant branches.
        var fires = new List<int>();
        for (int i = 0; i < Route.Count - 1; i += SafeSteps + 1)
            fires.Add(Route[i]);
        while (true)
        {
            var walk = Distances(fires);
            int far = Start;
            for (int i = 0; i < Count; i++)
                if (walk[i] > walk[far]) far = i;
            if (walk[far] <= SafeSteps) break;
            fires.Add(far == Exit ? parent[far] : far);
        }
        foreach (int i in fires) Hearth[i] = true;

        int librarySide = random.Next(2) == 0 ? 1 : 3;
        int vault = Count - Width + 1;
        for (int i = vault + 1; i < Count - 1; i++)
            if (i != Exit && (vault == Exit || Distance[i] > Distance[vault])) vault = i;
        Wings = new[]
        {
            new CryptWing(CryptRoom.Cathedral, 2, Start),
            Bypass(CryptRoom.Library, librarySide, random),
            Bypass(CryptRoom.Cemetery, 4-librarySide, random),
            new CryptWing(CryptRoom.Treasury, 0, vault)
        };
        Plates = new PlateSite?[Count];
        var traps = new Random(seed ^ 0x32587);
        // Teach the volley first. On deeper floors reserve the scarce straight runs first.
        if (floor > 1) ReservePlate(traps, true, true);
        ReservePlate(traps, false, floor == 1);
        if (floor == 3)
        {
            ReservePlate(traps, true, false);
            ReservePlate(traps, false, false);
        }
        columns = new (int, int)[Width];
        rows = new (int, int)[Height];
        Terrace(random);
    }

    // Shift entire rows or columns together so loops always meet at the same landing.
    // Each selected boundary gains one flight's worth of space between the flat bays.
    void Terrace(Random random)
    {
        var cuts = new List<(bool x, int line, int first, int crossings)>();
        bool Beyond(int cell, bool x, int line) => (x ? cell % Width : cell / Width) >= line;
        void Candidate(bool x, int line)
        {
            int first = 0, crossings = 0;
            for (int k = 1; k < Route.Count; k++)
            {
                if (Beyond(Route[k-1],x,line) == Beyond(Route[k],x,line)) continue;
                if (crossings++ == 0) first = k;
            }
            cuts.Add((x,line,first,crossings));
        }

        for (int x = 1; x < Width; x++) Candidate(true,x);
        for (int z = 1; z < Height; z++)
            if (!Array.Exists(Wings,w => w.Through && w.Second / Width == z)) Candidate(false,z);

        // Two locked bypass boundaries plus one other can span at most 2x3 cells.
        // The route has at least seven cells, so it always crosses two available cuts.
        int firstRise = random.Next(2) == 0 ? 1 : -1;
        for (int n = 0; n <= Floor; n++)
        {
            int pick = -1, best = int.MaxValue;
            for (int i = 0; i < cuts.Count; i++)
            {
                var c = cuts[i];
                if (n < 2 && c.crossings == 0) continue;
                // Aim for the first and second thirds. Avoid stretching winding routes.
                int cost = 3*c.crossings + random.Next(4);
                if (n < 2) cost += Math.Abs(c.first - (Route.Count-1)*(n+1)/3);
                if (cost < best) { best = cost; pick = i; }
            }
            var cut = cuts[pick];
            cuts.RemoveAt(pick);
            int rise = n == 0 ? firstRise : n == 1 ? -firstRise : random.Next(2)*2-1;
            if (n < 2 && !Beyond(Route[cut.first],cut.x,cut.line)) rise = -rise;
            var axis = cut.x ? columns : rows;
            for (int i = cut.line; i < axis.Length; i++)
            {
                axis[i].level += rise;
                axis[i].extra++;
            }
        }
    }

    void ReservePlate(Random rng, bool boulder, bool onRoute)
    {
        int best = -1, forward = 0, score = int.MinValue;
        for (int i=0; i<Count; i++)
        {
            if (Distance[i]<2 || Hearth[i] || i==Exit || WingBay(i) ||
                Plates[i].HasValue || Degree(i)<2) continue;
            bool adjacent=false;
            for (int d=0; d<4; d++)
                if (Open(i,d) && Plates[Next(i,d)].HasValue) adjacent=true;
            if (adjacent) continue;
            for (int d=0; d<4; d++)
            {
                if (!Open(i,d)) continue;
                // Rocks need a clear run through the bay. Arrows need a masonry wall on their right.
                if (boulder ? !Open(i,(d+2)%4) : Open(i,(d+1)%4)) continue;
                int value = rng.Next(100);
                if (onRoute && Route.Contains(i)) value += 160;
                if (Distance[Next(i,d)] > Distance[i]) value += 40;
                if (value <= score) continue;
                best = i;
                forward = d;
                score = value;
            }
        }
        if (best >= 0) Plates[best] = new PlateSite(forward, boulder);
    }

    CryptWing Bypass(CryptRoom room, int side, Random random)
    {
        // Prefer adjacent bays separated by a long walk, avoiding the portal chamber.
        int best = -1, score = -1;
        for (int i = side == 1 ? Width-1 : 0; i < Count-Width; i += Width)
        {
            if (i == Exit || i + Width == Exit) continue;
            int detour = Distances(new[] { i })[i+Width];
            int value = 100 * detour + random.Next(100);
            if (value > score) { best = i; score = value; }
        }
        return new CryptWing(room,side,best,best+Width);
    }

    public CryptRoom Entrance(int cell, int side)
    {
        foreach (var wing in Wings)
            if (wing.Side == side && (wing.First == cell || wing.Second == cell)) return wing.Room;
        return CryptRoom.None;
    }

    public bool WingBay(int cell)
    {
        foreach (var wing in Wings)
            if (cell == wing.First || cell == wing.Second) return true;
        return false;
    }

    public int Next(int cell, int direction)
    {
        switch (direction)
        {
            case 0: return cell + Width < Count ? cell + Width : -1;
            case 1: return cell % Width == Width - 1 ? -1 : cell + 1;
            case 2: return cell >= Width ? cell - Width : -1;
            case 3: return cell % Width == 0 ? -1 : cell - 1;
            default: throw new ArgumentOutOfRangeException(nameof(direction));
        }
    }

    public bool Open(int cell, int direction) => ((int)Doors[cell] & (1 << direction)) != 0;
    public bool LeadsToExit(int cell, int direction) =>
        distanceToExit[cell] <= 3 && Open(cell, direction) &&
        distanceToExit[Next(cell, direction)] < distanceToExit[cell];

    public int Degree(int cell)
    {
        int count = 0;
        for (int d = 0; d < 4; d++) if (Open(cell, d)) count++;
        return count;
    }

    void Join(int i, int d)
    {
        Doors[i] |= (Openings)(1 << d);
        Doors[Next(i, d)] |= (Openings)(1 << ((d + 2) % 4));
    }

    void Carve(Random random)
    {
        Join(Start, 0);
        var path = new Stack<int>();
        path.Push(Next(Start, 0));
        var candidates = new int[4];
        while (path.Count > 0)
        {
            int i = path.Peek(), n = 0;
            for (int d = 0; d < 4; d++)
            {
                int j = Next(i, d);
                if (j >= 0 && Doors[j] == Openings.None) candidates[n++] = d;
            }
            if (n == 0) { path.Pop(); continue; }
            int choice = candidates[random.Next(n)];
            Join(i, choice);
            path.Push(Next(i, choice));
        }
    }

    void AddLoops(Random random, int count)
    {
        var walls = new List<(int cell, int dir)>();
        for (int i = 0; i < Count; i++)
        for (int d = 0; d < 2; d++)
        {
            int j = Next(i, d);
            if (i != Start && j >= 0 && j != Start && !Open(i, d)) walls.Add((i, d));
        }
        while (walls.Count > 0 && count-- > 0)
        {
            int pick = random.Next(walls.Count);
            var wall = walls[pick];
            walls.RemoveAt(pick);
            Join(wall.cell, wall.dir);
        }
    }

    int[] Distances(IEnumerable<int> sources, int[] parent = null)
    {
        var result = new int[Count];
        for (int i = 0; i < Count; i++) result[i] = -1;
        var queue = new Queue<int>();
        foreach (int i in sources) { queue.Enqueue(i); result[i] = 0; }
        while (queue.Count > 0)
        {
            int i = queue.Dequeue();
            for (int d = 0; d < 4; d++)
            {
                if (!Open(i, d)) continue;
                int j = Next(i, d);
                if (result[j] >= 0) continue;
                result[j] = result[i] + 1;
                if (parent != null) parent[j] = i;
                queue.Enqueue(j);
            }
        }
        return result;
    }
}
