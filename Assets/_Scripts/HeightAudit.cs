#if LD58_GAME_AUDIT && !UNITY_EDITOR
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public sealed partial class LD58GameAudit
{
    IEnumerator HeightTest()
    {
        for (int floor = 1; floor <= 3; floor++)
        {
            if (floor > 1)
            {
                G.Game.OnGameEnd(true);
                Click(lobby,"Surface/Descend");
                yield return new WaitForSeconds(.35f);
            }
            var plan = dungeon.Plan;
            CheckPassages();
            CheckStairSurfaces(plan);

            int climbs = 0, descents = 0;
            for (int k=1; k<plan.Route.Count; k++)
            {
                int a = plan.Route[k-1], b = plan.Route[k];
                if (plan.Level(a) == plan.Level(b)) continue;
                bool up = plan.Level(a) < plan.Level(b);
                int occurrence = up ? ++climbs : ++descents;
                var from = CryptArchitecture.Center(plan,a);
                var to = CryptArchitecture.Center(plan,b);
                // Isolate the movement test from fear across repeated attempts.
                stats.Fear = 0;
                if (climbs+descents==1) yield return StopOnStairs(from,to);
                yield return CrossStairs(from,to,false,$"{floor}-{k}");
                yield return CrossStairs(to,from,false,$"{floor}-{k}");
                if (occurrence == 1)
                {
                    yield return CrossStairs(from,to,true,null);
                    yield return CrossStairs(to,from,true,null);
                }
            }
            Check(climbs > 0 && descents > 0, $"floor {floor} route: {climbs} up, {descents} down");
        }
    }

    void CheckStairSurfaces(CryptPlan plan)
    {
        int flights = 0, gaps = 0;
        for (int i=0; i<plan.Count; i++)
        for (int d=0; d<2; d++)
        {
            if (!plan.Open(i,d)) continue;
            int j = plan.Next(i,d);
            if (plan.Level(i) == plan.Level(j)) continue;
            flights++;
            var axis = CryptArchitecture.Axes[d];
            var a = CryptArchitecture.Center(plan,i) + axis*(CryptArchitecture.Pitch/2);
            var b = CryptArchitecture.Center(plan,j) - axis*(CryptArchitecture.Pitch/2);
            for (int lane=-1; lane<=1; lane++)
            for (int k=-1; k<=21; k++)
            {
                var p = Vector3.Lerp(a,b,k/20f) + Vector3.Cross(Vector3.up,axis)*(lane*.72f);
                if (k<0 || k>20) p += axis*(k<0 ? -.03f : .03f);
                if (!Physics.Raycast(p+Vector3.up*.4f,Vector3.down,out var hit,.8f,1,QueryTriggerInteraction.Ignore)
                    || Mathf.Abs(hit.point.y-p.y)>.01f || Vector3.Angle(hit.normal,Vector3.up)>player.slopeLimit)
                    gaps++;
            }
        }
        Check(flights>=2 && gaps==0, $"floor {plan.Floor}, {flights} staircases, {gaps} missing or steep samples");
    }

    IEnumerator StopOnStairs(Vector3 from, Vector3 to)
    {
        var axis = Vector3.ProjectOnPlane(to-from,Vector3.up).normalized;
        var start = from + axis*2;
        player.transform.rotation = Quaternion.LookRotation(axis);
        Move(start);
        yield return new WaitForSeconds(.22f);
        yield return Keypress(Key.W,.84f);
        var stop = player.transform.position;
        yield return new WaitForSeconds(.8f);
        bool steady = player.isGrounded && Vector3.Distance(stop,player.transform.position)<.03f;
        yield return Keypress(Key.S,.9f);
        Check(steady && Mathf.Abs(stop.y-(from.y+to.y)/2)<.25f &&
              Vector3.Distance(start,player.transform.position)<.5f,
            $"floor {dungeon.Plan.Floor}, stop halfway and walk backwards to landing");
    }

    IEnumerator CrossStairs(Vector3 from, Vector3 to, bool sprint, string shot)
    {
        var axis = Vector3.ProjectOnPlane(to-from,Vector3.up).normalized;
        var side = Vector3.Cross(Vector3.up,axis);
        bool climb = to.y>from.y;
        var foot = from + axis*(CryptArchitecture.Pitch/2);
        var end = to - axis*(CryptArchitecture.Pitch/2);
        var lateral = side*(sprint ? .63f : -.26f);
        player.transform.rotation = Quaternion.LookRotation(axis);
        if (shot!=null)
        {
            Move(foot-axis*(climb ? 2.05f : .14f)+side*.69f);
            lookAt = climb ? end + Vector3.up*.48f : Vector3.Lerp(foot,end,.74f);
            yield return new WaitForSeconds(.22f);
            yield return Shot(shot + (climb ? "-arch" : "-edge"),"Heights");
            yield return null;
        }
        Move(foot-axis*1.28f+lateral);
        lookAt = end + Vector3.up*(climb ? .52f : .08f);
        yield return new WaitForSeconds(.22f);
        if (shot!=null) yield return Shot(shot + (climb ? "-up" : "-down"),"Heights");
        lookAt = null;

        // Use the same input bindings and gravity as a run. Never press Space
        // or reposition the controller until it has walked onto the far landing.
        var input = sprint ? new KeyboardState(Key.W,Key.LeftShift) : new KeyboardState(Key.W);
        InputSystem.QueueStateEvent(testKeyboard,input);
        float began = Time.time;
        float maxError = 0;
        int samples = 0, airborne = 0;
        while (Time.time-began < 3 && G.CanPlay)
        {
            yield return null;
            var p = player.transform.position;
            float distance = Vector3.Dot(p-foot,axis);
            if (distance > CryptArchitecture.StairRun+.6f) break;
            float expected = Mathf.Lerp(foot.y,end.y,distance/CryptArchitecture.StairRun) + player.skinWidth;
            maxError = Mathf.Max(maxError,Mathf.Abs(p.y-expected));
            if (!player.isGrounded) airborne++;
            samples++;
        }
        float time = Time.time-began;
        InputSystem.QueueStateEvent(testKeyboard,new KeyboardState());
        yield return null;
        yield return null;
        var finish = player.transform.position;
        bool arrived = Vector3.Dot(finish-end,axis)>.5f && Mathf.Abs(finish.y-end.y)<.1f;
        Check(arrived && samples>0 && airborne==0 && maxError<.06f,
            $"floor {dungeon.Plan.Floor} {(sprint ? "sprint" : "walk")} {(climb ? "up" : "down")} " +
            $"{time:F2}s, airborne {airborne}/{samples}, deviation {maxError:F3}m, at {finish}, target {end}");
    }
}
#endif
