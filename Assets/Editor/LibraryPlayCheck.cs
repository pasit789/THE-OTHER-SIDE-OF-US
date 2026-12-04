using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

/// <summary>Opt-in Play Mode route check. Uses the real movement motor and physics.</summary>
[InitializeOnLoad]
public static class LibraryPlayCheck
{
    private static HallwayPlayer player;
    private static PrototypeThirdPerson motor;
    private static CharacterController controller;
    private static Keyboard keyboard;
    private static int step, lastFrame = -1;
    private static double deadline;
    private static bool secondWorld;
    private static readonly Vector3[] Route = {
        new Vector3(16,0,27.5f), new Vector3(18,0,27.5f),
        new Vector3(18,0,34.6f), new Vector3(19,0,34.6f),
        new Vector3(18,0,34.6f), new Vector3(18,0,27.5f),
        new Vector3(16,0,27.5f), new Vector3(16,0,24)
    };

    static LibraryPlayCheck() { EditorApplication.update += Update; }

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Hallway_Prototype.unity");
        SessionState.SetBool("LibraryCheck", true);
        EditorApplication.isPlaying = true;
    }

    private static void Update()
    {
        if (!SessionState.GetBool("LibraryCheck", false) || !EditorApplication.isPlaying) return;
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
                player.transform.position = new Vector3(16,.05f,24);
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
            Debug.Log("LIBRARY_WAYPOINT " + (secondWorld ? "B" : "A") + " " + step + " " + player.transform.position);
            if (step == 3)
            {
                var book = GameObject.Find("World notebook");
                if (!book || Mathf.Abs(book.transform.position.y - .805f) > .025f)
                    throw new Exception("Notebook no longer sits on reading table");
                Capture(secondWorld ? "Library-WorldB.png" : "Library-WorldA.png");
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
            Debug.Log("LIBRARY_PLAY_PASS: 16 waypoints, both worlds, entrance return, notebook height, no falling.");
            Finish(0);
        }
        catch (Exception e) { Debug.LogException(e); Finish(1); }
    }

    private static void Capture(string file)
    {
        var camera = player.GetComponentInChildren<Camera>();
        Vector3 p = camera.transform.position; Quaternion q = camera.transform.rotation;
        camera.transform.position = new Vector3(21.4f, 2.9f, 27.8f);
        camera.transform.LookAt(new Vector3(16.4f, 1, 32.7f));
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
        if (file == "Library-WorldA.png") File.WriteAllBytes("Docs/Previews/Library-Unity.png",image.EncodeToPNG());
        camera.targetTexture = null; RenderTexture.active = prior;
        UnityEngine.Object.DestroyImmediate(image); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
        camera.transform.SetPositionAndRotation(p,q);
        camera.fieldOfView = priorFov;
        if (body) body.enabled = bodyVisible;
    }

    private static void Finish(int code)
    {
        SessionState.SetBool("LibraryCheck",false);
        if (keyboard != null) InputSystem.RemoveDevice(keyboard);
        EditorApplication.Exit(code);
    }
}
