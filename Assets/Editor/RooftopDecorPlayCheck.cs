using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

/// <summary>Opt-in Play Mode route check. Uses the real movement motor and physics.</summary>
[InitializeOnLoad]
public static class RooftopDecorPlayCheck
{
    private static HallwayPlayer player;
    private static PrototypeThirdPerson motor;
    private static CharacterController controller;
    private static Keyboard keyboard;
    private static int step, lastFrame = -1;
    private static double deadline;
    private static bool secondWorld;
    private static readonly Vector3[] Route = {
        new Vector3(0,0,-6), new Vector3(0,0,0),new Vector3(-3,0,4),
        new Vector3(-3,0,10),new Vector3(0,0,12),new Vector3(3,0,10),
        new Vector3(3,0,0),new Vector3(0,0,-6)
    };

    static RooftopDecorPlayCheck() { EditorApplication.update += Update; }

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Rooftop_Prototype.unity");
        SessionState.SetBool("RooftopDecorCheck", true);
        EditorApplication.isPlaying = true;
    }

    private static void Update()
    {
        if (!SessionState.GetBool("RooftopDecorCheck", false) || !EditorApplication.isPlaying) return;
        EditorApplication.QueuePlayerLoopUpdate();
        if (Time.frameCount == lastFrame) return;
        lastFrame = Time.frameCount;
        try
        {
            if (!player)
            {
                player = UnityEngine.Object.FindAnyObjectByType<HallwayPlayer>();
                if (!player || !player.GetComponent<PrototypeThirdPerson>()) { player = null; return; }
                Application.runInBackground = true;
                motor = player.GetComponent<PrototypeThirdPerson>();
                controller = player.GetComponent<CharacterController>();
                // Only the starting position is staged. Every route segment uses actual movement.
                controller.enabled = false;
                player.transform.position = new Vector3(0,.05f,-6);
                controller.enabled = true;
                player.enabled = false; // Avoid applying input twice; Tick below is the same gameplay motor.
                keyboard = InputSystem.AddDevice<Keyboard>();
                deadline = EditorApplication.timeSinceStartup + 25;
                return;
            }
            if (EditorApplication.timeSinceStartup > deadline)
                throw new Exception("Route timed out at step " + step + ": " + player.transform.position);
            if (player.transform.position.y < -.3f) throw new Exception("Player fell through library floor");
            Vector3 direction = Route[step] - player.transform.position;
            direction.y = 0;
            if (direction.magnitude > .12f)
            {
                player.transform.rotation = Quaternion.LookRotation(direction);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
                InputSystem.Update();
                motor.Tick(keyboard);
                return;
            }
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            InputSystem.Update();
            Debug.Log("ROOFTOP_DECOR_WAYPOINT " + (secondWorld ? "B" : "A") + " " + step + " " + player.transform.position);
            if (step == 3)
            {
                var book = GameObject.Find("World notebook");
                if (!book || Mathf.Abs(book.transform.position.y - .535f) > .04f)
                    throw new Exception("Notebook no longer sits on meeting bench");
                Capture(secondWorld ? "Rooftop-Decor-WorldB.png" : "Rooftop-Decor-WorldA.png");
            }
            step++;
            deadline = EditorApplication.timeSinceStartup + 25;
            if (step < Route.Length) return;
            if (!secondWorld)
            {
                if (!player.TrySwitchWorld() || !player.IsOtherWorld) throw new Exception("World B switch failed");
                secondWorld = true; step = 0;
                return;
            }
            if (!player.TrySwitchWorld() || player.IsOtherWorld) throw new Exception("Return to world A failed");
            File.WriteAllText("Docs/Previews/Rooftop-Decor-Check.txt","PASS: 16 walking waypoints in A/B using the gameplay motor; notebook bench height; no falling. World switching called through TrySwitchWorld, not the notebook menu. Human playtest pending.");
            Debug.Log("ROOFTOP_DECOR_PLAY_PASS: 16 waypoints, both worlds, entrance return, notebook height, no falling.");
            Finish(0);
        }
        catch (Exception e) { Debug.LogException(e); Finish(1); }
    }

    private static void Capture(string file)
    {
        var camera = player.GetComponentInChildren<Camera>();
        Vector3 p = camera.transform.position; Quaternion q = camera.transform.rotation;
        camera.transform.position = new Vector3(12, 9, -14);
        camera.transform.LookAt(new Vector3(-2, 0, 6));
        float priorFov = camera.fieldOfView;
        camera.fieldOfView = 68;
        var body = player.GetComponentInChildren<Renderer>();
        bool bodyVisible = body && body.enabled;
        if (body) body.enabled = false;
        var rt = new RenderTexture(1280,720,24);
        var prior = RenderTexture.active;
        camera.targetTexture = rt;
        camera.Render();
        RenderTexture.active = rt;
        var image = new Texture2D(1280,720,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,1280,720),0,0); image.Apply();
        Directory.CreateDirectory("Docs/Previews");
        File.WriteAllBytes("Docs/Previews/" + file,image.EncodeToPNG());
        
        camera.targetTexture = null; RenderTexture.active = prior;
        UnityEngine.Object.DestroyImmediate(image); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
        camera.transform.SetPositionAndRotation(p,q);
        camera.fieldOfView = priorFov;
        if (body) body.enabled = bodyVisible;
    }

    private static void Finish(int code)
    {
        SessionState.SetBool("RooftopDecorCheck",false);
        if (keyboard != null) InputSystem.RemoveDevice(keyboard);
        EditorApplication.Exit(code);
    }
}
