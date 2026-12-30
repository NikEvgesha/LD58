#if LD58_GAME_AUDIT && !UNITY_EDITOR
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class LD58GameAudit
{
    IEnumerator PlateTest()
    {
        for (int floor=1; floor<=3; floor++)
        {
            if (floor>1)
            {
                G.Game.OnGameEnd(true);
                Click(lobby,"Surface/Descend");
                yield return new WaitForSeconds(.35f);
            }
            CheckPassages();
            var traps = FindObjectsByType<PressureTrap>(FindObjectsSortMode.None);
            Check(traps.Count(t=>t.IsBoulder)==floor-1 && traps.Count(t=>!t.IsBoulder)==(floor==3 ? 2 : 1),
                $"floor {floor} trap mix");
            if (floor==3)
            {
                Move(traps[0].transform.position);
                yield return null;
                Check(PressureTrap.Alert,"trap pending on floor III");
                stats.Damage(500);
                yield return new WaitForSecondsRealtime(.6f);
                Check(!PressureTrap.Alert && !FindFirstObjectByType<PressureTrap>() && G.Game.IsSurface,
                    "death removes armed trap and returns to surface");
                yield break;
            }
            var trap = traps.Single(t => t.IsBoulder==(floor==2));
            var root = trap.transform;
            bool rock = trap.IsBoulder;
            string kind = rock ? "boulder" : "volley";
            Check(trap.DodgeHint(root.right)==(rock ? "Traps/Boulder" : "Traps/Arrows") &&
                trap.DodgeHint(-root.right)==trap.DodgeHint(root.right),kind+" hint along the corridor");
            Check(trap.DodgeHint(root.forward)==(rock ? "Traps/BoulderAcross" : "Traps/ArrowsSide") &&
                trap.DodgeHint(-root.forward)==trap.DodgeHint(root.forward),kind+" hint across the corridor");
            int side = rock ? -1 : 1;
            Vector3 Local(float x,float y,float z) => root.TransformPoint(x,y,z);
            player.transform.rotation=Quaternion.LookRotation(-side*root.forward);
            Move(Local(-.94f,0,0));
            yield return new WaitForSeconds(.25f);
            Check(trap.Ready,kind+" safe at edge");
            Move(Local(-.48f,0,side*2.38f));
            lookAt=Local(rock ? 0 : .46f,.27f,0);
            yield return new WaitForSeconds(.28f);
            yield return Shot(rock ? "03-seal" : "01-volley","Plates");
            // Shot returns at end of frame, after the plate has already sampled the feet.
            yield return null;
            float hp=stats.HP;
            Move(Local(0,0,side*1.1f));
            yield return Keypress(Key.W,.32f);
            Check(PressureTrap.Alert==trap,kind+" warns before launch at "+root.InverseTransformPoint(player.transform.position));
            if (PressureTrap.Alert!=trap) yield break;
            Move(Local(rock ? 1.04f : -.57f,0,side*2.46f));
            if (!rock)
            {
                yield return Keypress(Key.B);
                float before=trap.Progress;
                yield return new WaitForSecondsRealtime(.75f);
                Check(!G.CanPlay && trap.Progress==before && !trap.Flying,"inventory pauses countdown");
                yield return Keypress(Key.Escape);
                yield return new WaitForSeconds(.14f);
                yield return Shot("02-warning","Plates");
            }
            float deadline = Time.realtimeSinceStartup+2;
            while (!trap.Flying && Time.realtimeSinceStartup<deadline) yield return null;
            Check(trap.Flying,kind+" launches even when the player has left the plate");
            if (!trap.Flying) yield break;
            if (rock)
            {
                yield return Keypress(Key.Escape);
                var before=trap.Projectile.localPosition;
                yield return new WaitForSecondsRealtime(.75f);
                Check(!G.CanPlay && trap.Projectile.localPosition==before,"menu freezes falling stone");
                yield return Keypress(Key.Escape);
                while (trap.Flying && trap.Projectile.localPosition.z>.15f) yield return null;
            }
            else while (trap.Flying && trap.Projectile.localPosition.x>.12f) yield return null;
            yield return Shot(rock ? "04-roll" : "05-flight","Plates");
            while (!trap.Ready) yield return null;
            Check(stats.HP==hp && !PressureTrap.Alert,kind+" dodge and recharge");
            lookAt=null;
            Move(root.position);
            yield return null;
            Check(PressureTrap.Alert==trap,kind+" reactivates before evasion");
            if (rock) yield return Keypress(Key.D,.39f);
            else yield return Keypress(Key.W,.40f);
            yield return new WaitForSeconds(2f);
            Check(stats.HP==hp && !trap.Flying,kind+" evade using movement key, HP="+stats.HP);
            Move(Local(0,0,side*2.3f));
            while (!trap.Ready) yield return null;
            Move(root.position);
            yield return new WaitForSeconds(5f);
            Check(stats.HP==hp-(rock ? 22 : 12) && !trap.Ready && !trap.Flying && !PressureTrap.Alert,
                kind+" hits once and stays depressed underfoot, HP="+stats.HP);
            Move(Local(0,0,side*2.3f));
            yield return null;
            Check(trap.Ready,kind+" arms after release");
            if (rock)
            {
                hp=stats.HP;
                Move(Local(0,0,-1.15f));
                yield return Keypress(Key.W,1.68f);
                Check(!trap.Ready && root.InverseTransformPoint(player.transform.position).z>3 &&
                    stats.HP==hp,"continuous walk clears the first falling stone");
            }
        }
    }
}
#endif
