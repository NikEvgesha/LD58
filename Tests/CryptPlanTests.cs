// Standalone test: compile this file with DirectionUtils.cs and CryptPlan.cs. No engine required.
using System;
using System.Collections.Generic;
using System.Linq;

static class CryptPlanTests
{
    static void Require(bool ok, int floor, int seed, string what)
    {
        if (!ok) throw new Exception($"Floor {floor}, seed {seed}: {what}");
    }

    static void Main(string[] args)
    {
        int seeds = args.Length == 0 ? 1000 : int.Parse(args[0]);
        if (seeds < 1) throw new ArgumentOutOfRangeException(nameof(seeds));
        for(int f = 1; f <= 3; f++)
        {
            int min = int.MaxValue, max = 0;
            int volleys=0, rocks=0, fewer=0, routePlates=0;
            int flights=0, routeFlights=0;
            for(int seed = 0; seed < seeds; seed++)
            {
                var p = new CryptPlan(f, seed);
                var copy = new CryptPlan(f, seed);
                Require(p.Doors.SequenceEqual(copy.Doors), f, seed, "Unstable layout");
                Require(p.Plates.SequenceEqual(copy.Plates),f,seed,"Unstable plates");
                Require(p.Level(p.Start)==0 && p.ExtraX(p.Start)==0 && p.ExtraZ(p.Start)==0,
                    f,seed,"Spawn shifted");
                Require(p.ExtraX(p.Width-1)-p.ExtraX(0)+p.ExtraZ(p.Count-1)==f+1,
                    f,seed,"Unexpected number of terraced boundaries");
                int active=0, boulders=0;
                for (int i=0;i<p.Count;i++)
                {
                    Require(p.Level(i)==copy.Level(i) && p.ExtraX(i)==copy.ExtraX(i) &&
                        p.ExtraZ(i)==copy.ExtraZ(i),f,seed,"Unstable terraces");
                    for (int d=0;d<2;d++)
                    {
                        int j=p.Next(i,d);
                        if (j<0) continue;
                        int rise=Math.Abs(p.Level(j)-p.Level(i));
                        Require(rise<=1 && p.ExtraX(j)-p.ExtraX(i)==(d==1 ? rise : 0) &&
                            p.ExtraZ(j)-p.ExtraZ(i)==(d==0 ? rise : 0),f,seed,"Misaligned landing");
                        if (p.Open(i,d)) flights+=rise;
                    }
                    if (!(p.Plates[i] is PlateSite site)) continue;
                    active++;
                    Require(!p.Hearth[i] && i!=p.Exit && !p.WingBay(i) && p.Distance[i]>=2 &&
                        p.Degree(i)>=2 && p.Open(i,site.Forward),f,seed,"Unsafe plate");
                    for(int d=0;d<4;d++)
                        Require(!p.Open(i,d) || !p.Plates[p.Next(i,d)].HasValue,f,seed,"Back-to-back plates");
                    if (site.Boulder)
                    {
                        rocks++;
                        boulders++;
                        Require(f>1 && p.Open(i,(site.Forward+2)%4),f,seed,"No rolling lane");
                    }
                    else
                    {
                        volleys++;
                        Require(!p.Open(i,site.Right),f,seed,"Missing arrow wall");
                    }
                }
                if (p.Route.Any(i=>p.Plates[i].HasValue)) routePlates++;
                if (active < (1<<(f-1))) fewer++;
                Require(active==(1<<(f-1)) && boulders==f-1,f,seed,"Missing test layout hazards");
                Require(p.Wings.SequenceEqual(copy.Wings),f,seed,"Unstable wings");
                Require(p.Wings.Length==4 && p.Wings.Select(w=>w.Room).Distinct().Count()==4 &&
                        p.Wings.Select(w=>w.Side).Distinct().Count()==4,f,seed,"Missing wing");
                int entrances=0;
                foreach (var w in p.Wings)
                {
                    bool paired=w.Room==CryptRoom.Library || w.Room==CryptRoom.Cemetery;
                    Require(w.Through==paired && (!paired || (w.Second==w.First+p.Width &&
                            (w.Side==1 || w.Side==3))),f,seed,"Invalid bypass");
                    if (paired)
                        Require(p.Level(w.First)==p.Level(w.Second) && p.ExtraZ(w.First)==p.ExtraZ(w.Second),
                            f,seed,"Bypass doors split by stairs");
                    if(w.Room==CryptRoom.Cathedral)
                        Require(w.First==p.Start && w.Side==2,f,seed,"Wrong cathedral");
                    if(w.Room==CryptRoom.Treasury)
                        Require(w.Side==0 && w.First%p.Width>0 && w.First%p.Width<p.Width-1,
                                f,seed,"Treasury at corner");
                    foreach(int i in w.Through ? new[]{w.First,w.Second} : new[]{w.First})
                    {
                        Require(i>=0 && i<p.Count && i!=p.Exit && p.Next(i,w.Side)==-1 &&
                                p.WingBay(i) && !p.Open(i,w.Side) && p.Entrance(i,w.Side)==w.Room,
                                f,seed,"Invalid exterior entrance");
                        entrances++;
                    }
                }
                Require(entrances==6 && Enumerable.Range(0,p.Count).Count(p.WingBay)==6,
                        f,seed,"Overlapping entrances");
                Require(p.Exit != p.Start && !p.Hearth[p.Exit] && p.Hearth[p.Start],f,seed,"Bad endpoints");
                Require(p.Degree(p.Start)==1 && p.Open(p.Start,0) && p.Degree(p.Exit)<4,f,seed,"Bad gates");
                int edges = 0;
                var toExit = new int[p.Count];
                // Independently walk from every room, checking exits and distance to a fire.
                for(int i=0;i<p.Count;i++)
                {
                    int[] distance = Enumerable.Repeat(-1,p.Count).ToArray();
                    var queue = new Queue<int>();
                    distance[i]=0;
                    queue.Enqueue(i);
                    int nearest = int.MaxValue;
                    while (queue.Count>0)
                    {
                        int current=queue.Dequeue();
                        if (p.Hearth[current]) nearest=Math.Min(nearest,distance[current]);
                        for(int d=0;d<4;d++)
                        {
                            if (!p.Open(current,d)) continue;
                            int next=p.Next(current,d);
                            Require(next>=0 && p.Next(next,(d+2)%4)==current &&
                                    p.Open(next,(d+2)%4),f,seed,"One-way or exterior passage");
                            if (i==0) edges++;
                            if (distance[next]>=0) continue;
                            distance[next]=distance[current]+1;
                            queue.Enqueue(next);
                        }
                    }
                    Require(nearest<=p.SafeSteps,f,seed,"Fire out of reach");
                    Require(distance[p.Exit]>=0 && distance[p.Start]==p.Distance[i],f,seed,"Disconnected room");
                    toExit[i] = distance[p.Exit];
                    if (i == p.Start)
                        Require(distance[p.Exit]==p.Route.Count-1,f,seed,"Wrong route length");
                }
                for(int i=0;i<p.Count;i++)
                for(int d=0;d<4;d++)
                {
                    bool expected = p.Open(i,d) && toExit[i]<=3 && toExit[p.Next(i,d)]==toExit[i]-1;
                    Require(p.LeadsToExit(i,d)==expected,f,seed,"Incorrect portal rune");
                }
                Require(edges/2-p.Count+1==2*f,f,seed,"Unexpected loop count");
                bool up=false, down=false;
                for(int k=1;k<p.Route.Count;k++)
                {
                    int a=p.Route[k-1], b=p.Route[k];
                    Require(Enumerable.Range(0,4).Any(d=>p.Open(a,d) && p.Next(a,d)==b),f,seed,"Route crosses wall");
                    up |= p.Level(b)>p.Level(a);
                    down |= p.Level(b)<p.Level(a);
                    if (p.Level(a)!=p.Level(b)) routeFlights++;
                }
                Require(up && down,f,seed,"Route must include ascent and descent");
                min=Math.Min(min,p.Route.Count-1);
                max=Math.Max(max,p.Route.Count-1);
            }
            Console.WriteLine($"Floor {f} passed {seeds} seeds, shortest routes: {min}..{max} edges.");
            Console.WriteLine($"Arrows {volleys}, rocks {rocks}, under target {fewer}, with route trap {routePlates}.");
            Console.WriteLine($"Stair flights {flights}, on main routes {routeFlights}.");
        }
    }
}
