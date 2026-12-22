using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class EchoPlayCheck
{
    static int step;
    static bool force;
    static float victoryTime;
    static double deadline;
    static float next;
    static EchoDirector director;
    static EchoPlayCheck() => EditorApplication.update += Tick;

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Hallway_Prototype.unity");
        SessionState.SetBool("EchoCheck",true);
        EditorApplication.isPlaying = true;
    }

    static void Tick()
    {
        if (!SessionState.GetBool("EchoCheck",false) || !EditorApplication.isPlaying) return;
        EditorApplication.QueuePlayerLoopUpdate();
        if (deadline == 0) deadline = EditorApplication.timeSinceStartup + 100;
        try
        {
            if (EditorApplication.timeSinceStartup > deadline) throw new Exception("Timeout " + step);
            if (Time.time < next) return;
            var player = UnityEngine.Object.FindFirstObjectByType<HallwayPlayer>();
            if (!player || !player.GetComponent<EchoDirector>()) return;
            if (step == 0 || step == 2)
            {
                if (step == 2 && player.gameObject.scene.name != "Rooftop_Prototype") return;
                director = player.GetComponent<EchoDirector>();
                if (!player.IsOtherWorld && !player.TrySwitchWorld()) return;
                var data = DemoCheckpoint.Current;
                data.nails = 3;
                data.fitted = data.pieces = 31;
                data.memory = true;
                DeskRepair.Restore(data);
                player.GetComponent<DeskRepair>()?.Refresh();
                var controller = player.GetComponent<CharacterController>();
                controller.enabled = false;
                player.transform.position = new Vector3(0,.08f,step == 0 ? 23.9f : 8);
                controller.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                step++;
                next = Time.time + .2f;
                return;
            }
            if (step == 4)
            {
                if (DemoCheckpoint.Current.stage != 2 || player.IsOtherWorld != force) throw new Exception("Resume failed");
                if (DemoCheckpoint.Current.peaceful == force) throw new Exception("Outcome lost");
                if (!force)
                {
                    force = true;
                    DemoCheckpoint.Reset();
                    step = 0;
                    SceneManager.LoadScene("Hallway_Prototype");
                    next = Time.time + .4f;
                    return;
                }
                Debug.Log("ECHO_PLAY_PASS both endings and checkpoints");
                Finish(0);
                return;
            }
            if (!EchoDirector.Busy) return;
            if (DemoCheckpoint.Current.stage == (step == 1 ? 1 : 2))
            {
                if (step == 3)
                {
                    if (victoryTime == 0) victoryTime = Time.time;
                    if (Time.time - victoryTime < 3.5f) return;
                    victoryTime = 0;
                    Capture(force ? "Force" : "Peace");
                }
                director.Leave();
                if (step == 1) SceneManager.LoadScene("Rooftop_Prototype");
                else DemoCheckpoint.Resume();
                step++;
                next = Time.time + .3f;
                return;
            }
            var battle = (EchoBattle)typeof(EchoDirector).GetField("battle",System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(director);
            if (battle.Turn == 0 && !force) Capture(step == 1 ? "Bag" : "Mask");
            director.Act(battle.Intent == 6 ? EchoBattle.Move.Defend : force ? EchoBattle.Move.Attack :
                !battle.UsedMemory ? EchoBattle.Move.Memory : EchoBattle.Move.Talk);
            next = Time.time + .5f;
        }
        catch (Exception e) { Debug.LogException(e); Finish(1); }
    }

    static void Capture(string label)
    {
        var cam = Camera.main;
        var target = RenderTexture.GetTemporary(960,540,24);
        var prior = RenderTexture.active;
        cam.targetTexture = target;
        cam.Render();
        RenderTexture.active = target;
        var image = new Texture2D(960,540,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,960,540),0,0);
        image.Apply();
        System.IO.File.WriteAllBytes("Docs/Previews/Echo"+label+".png",image.EncodeToPNG());
        cam.targetTexture = null;
        RenderTexture.active = prior;
        RenderTexture.ReleaseTemporary(target);
        UnityEngine.Object.DestroyImmediate(image);
    }

    static void Finish(int code)
    {
        SessionState.SetBool("EchoCheck",false);
        EditorApplication.Exit(code);
    }
}
