#if LD58_GAME_AUDIT && !UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public sealed partial class LD58GameAudit
{
    static void Focus(bool held) =>
        InputSystem.QueueStateEvent(testMouse, new MouseState().WithButton(MouseButton.Left, held));

    IEnumerator Shot(string name, string folder = "Scales")
    {
        yield return new WaitForEndOfFrame();
        // Windows can discard a hidden player's swap chain. Render the same frame
        // into a texture, including the gameplay overlay, independently of the desktop.
        var camera = Camera.main;
        // Gameplay postprocessing uses scene depth. An overlay must be drawn after
        // that pass or the ambient shadows will darken the shop labels in the PNG.
        var overlay = new GameObject("Audit overlay").AddComponent<Camera>();
        overlay.enabled = false;
        overlay.orthographic = true;
        overlay.clearFlags = CameraClearFlags.Depth;
        overlay.cullingMask = LayerMask.GetMask("UI");
        overlay.farClipPlane = 2;
        overlay.allowHDR = false;
        var canvases = new List<(Canvas canvas, RenderMode mode, Camera worldCamera, float distance)>();
        void Include(Canvas canvas)
        {
            if (!canvas || !canvas.isActiveAndEnabled) return;
            canvas = canvas.rootCanvas;
            if (canvases.Exists(entry => entry.canvas == canvas)) return;
            canvases.Add((canvas, canvas.renderMode, canvas.worldCamera, canvas.planeDistance));
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = overlay;
            canvas.planeDistance = 1;
        }
        var previous = RenderTexture.active;
        var oldTarget = camera.targetTexture;
        var target = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
        var screenshot = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target;
            overlay.targetTexture = target;
            camera.Render();
            Include(ui.GetComponentInParent<Canvas>());
            if (G.IsPaused) Include(lobby.GetComponentInParent<Canvas>());
            Canvas.ForceUpdateCanvases();
            overlay.Render();
            RenderTexture.active = target;
            screenshot.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            screenshot.Apply();
            var directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Tests", folder));
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(Path.Combine(directory, name + ".png"), screenshot.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture = oldTarget;
            overlay.targetTexture = null;
            Destroy(overlay.gameObject);
            foreach (var entry in canvases)
            {
                entry.canvas.worldCamera = entry.worldCamera;
                entry.canvas.planeDistance = entry.distance;
                entry.canvas.renderMode = entry.mode;
            }
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Destroy(screenshot);
        }
    }

    IEnumerator ScalesTest()
    {
        var hall = HallOfScales.Active;
        var knight = hall.Knight;
        var entry = hall.Entrance;
        Check(hall && knight && !hall.Open, "sealed hall before treasury");
        var gate = hall.Gate.GetComponent<BoxCollider>();
        void Stand(float x,float z, float yaw = 0)
        {
            aim = null;
            Move(entry + new Vector3(x,0,z));
            player.transform.rotation = Quaternion.Euler(0,yaw,0);
        }
        Stand(-.45f,.45f);
        aim=knight.GetComponent<BoxCollider>();
        yield return new WaitForSeconds(.32f);
        yield return Shot("01-knight");
        Check(knight.Lit && !knight.Stunned && !knight.CanCapture, "ordinary light stops a swing only");
        Focus(true);
        yield return new WaitForSeconds(.69f);
        Check(knight.FocusProgress > .25f && knight.FocusProgress < 1, "LMB is charging");
        yield return Shot("02-focus");
        yield return new WaitForSeconds(2f);
        Focus(false);
        Check(knight.Stunned && hall.Exposed && !hall.Open,"forced retreat holds plate");
        yield return Shot("07-plate");
        aim = hall.Crystal;
        yield return new WaitForSeconds(.14f);
        Focus(true);
        yield return new WaitForSeconds(.47f);
        Check(hall.Progress>0 && !hall.Open,"brief light is not enough");
        yield return Shot("03-prism");
        yield return new WaitForSeconds(.65f);
        Focus(false);
        Check(hall.Open, "crystal latches vault");
        Stand(-1.04f,3.25f,10);
        yield return new WaitForSeconds(1.26f);
        yield return Shot("04-gate");
        Check(gate.bounds.min.y - entry.y > 2.2f,"raised gate clears player");
        Stand(0,8.89f);
        yield return Keypress(Key.W,1.28f);
        Check(player.transform.position.z > entry.z + HallOfScales.Length + .4f, "walk through portcullis");
        yield return Shot("05-treasure");
        yield return new WaitForSeconds(1.2f);
        Check(hall.Open && !knight.Stunned,"gate stays open after knight recovers");

        // Repeat in another instance. No purchase is required to solve either route.
        stats.Damage(100);
        yield return null;
        Check(G.Game.IsSurface && G.CanPlay && dungeon.Plan==null,"defeat leaves the scales behind");
        G.Game.EnterCave();
        yield return new WaitForSeconds(.5f);
        hall = HallOfScales.Active;
        knight = hall.Knight;
        entry = hall.Entrance;
        Check(!hall.Open && !hall.Latched,"new maze resets gate and chain");
        Stand(0,8.85f);
        yield return Keypress(Key.W,.89f);
        Check(player.transform.position.z < entry.z+HallOfScales.Length, "closed bars block entry");
        Stand(0,6.2f);
        aim = hall.Crystal;
        Focus(true);
        yield return new WaitForSeconds(1.29f);
        Check(hall.Exposed && hall.Progress==0 && !hall.Open,"standing on plate cannot light prism through pier");
        Focus(false);
        Stand(-.92f,3.12f,180);
        float deadline = Time.time + 3;
        while (knight.AttackProgress < .1f && Time.time < deadline) yield return null;
        Check(!stats.Refuge && knight.AttackProgress > 0,"warning outside the brazier");
        float swing = knight.AttackProgress;
        yield return Keypress(Key.B);
        float frozen = knight.AttackProgress;
        yield return new WaitForSecondsRealtime(.25f);
        Check(!G.CanPlay && EnemyAuraTrap.Threat==knight && frozen>=swing &&
            knight.AttackProgress==frozen,"the bag freezes a pending strike without parrying it");
        yield return Keypress(Key.Escape);
        Check(G.CanPlay && knight.AttackProgress>=frozen && knight.AttackProgress>0,
            "the pending strike resumes after closing the bag");
        aim = knight.GetComponent<BoxCollider>();
        yield return new WaitForSeconds(.32f);
        // Lit is sampled in LateUpdate, after the controller has applied the mouse.
        yield return new WaitForEndOfFrame();
        Check(knight.Lit && knight.AttackProgress == 0 && !knight.Stunned,
            $"looking back interrupts the attack without LMB, lit={knight.Lit} attack={knight.AttackProgress}");
        aim = null;
        player.transform.rotation = Quaternion.Euler(0,180,0);
        yield return new WaitForSeconds(.18f);
        float fear = stats.Fear;
        yield return new WaitForSeconds(1.3f);
        Check(stats.Fear-fear >= 25,"strike from behind adds fear");
        Stand(.48f,1.1f);
        yield return new WaitForSeconds(.35f);
        Check(stats.Refuge && stats.Fear==0,"hall refuge clears fear");
        aim = knight.GetComponent<BoxCollider>();
        Focus(true);
        yield return new WaitForSeconds(.45f);
        yield return Keypress(Key.Escape);
        Check(!LanternFocus.Held && !G.CanPlay,"pause interrupts focus");
        yield return Keypress(Key.Escape);
        yield return new WaitForSeconds(.35f);
        Check(!LanternFocus.Held && knight.FocusProgress==0,"held click cannot resume through menu");
        Focus(false);
        yield return null;
        var trap=Good(ConsumableType.GhostTrap);
        bag.AddConsumable(trap);
        Focus(true);
        yield return new WaitForSeconds(2.86f);
        Focus(false);
        Check(knight.CanCapture && hall.Exposed,"capture available after repelling with trap");
        yield return Keypress(Key.E,.6f);
        aim=null;
        yield return new WaitForSeconds(1.1f);
        Check(!knight && !hall.Exposed && !hall.Open, "capturing removes weight from plate");
        Stand(3.15f,6.28f,80);
        aim=hall.Handle;
        yield return new WaitForSeconds(.2f);
        yield return Shot("06-chain");
        yield return Keypress(Key.E);
        yield return new WaitForSeconds(1.2f);
        Check(hall.Latched && hall.Exposed, "E releases counterweight");
        Stand(0,2.26f,-90);
        aim=hall.Crystal;
        Focus(true);
        yield return new WaitForSeconds(1.25f);
        Focus(false);
        Check(hall.Open,"vault opens without a living knight");
    }
}
#endif
