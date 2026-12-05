using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

[InitializeOnLoad]
public static class StairwellPlayCheck
{
    static HallwayPlayer player;
    static PrototypeThirdPerson motor;
    static Keyboard keyboard;
    static int stage,lastFrame=-1;
    static double deadline,ready;
    static StairwellPlayCheck(){EditorApplication.update+=Update;}
    public static void Run(){
        EditorSceneManager.OpenScene("Assets/Scenes/Hallway_Prototype.unity");
        SessionState.SetBool("StairCheck",true); EditorApplication.isPlaying=true;
    }
    static void Update(){
        if(!SessionState.GetBool("StairCheck",false)||!EditorApplication.isPlaying)return;
        EditorApplication.QueuePlayerLoopUpdate();
        if(lastFrame==Time.frameCount)return;lastFrame=Time.frameCount;
        try{
            if(keyboard==null){keyboard=InputSystem.AddDevice<Keyboard>();deadline=EditorApplication.timeSinceStartup+100;Application.runInBackground=true;}
            if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Stair route timeout stage "+stage+" pos "+(player?player.transform.position.ToString():"none"));
            if(SceneFadeTransition.IsTransitioning)return;
            if(!player){
                var cam=Camera.main;
                if(!cam)return;
                player=cam.GetComponentInParent<HallwayPlayer>();
                if(!player||!player.GetComponent<PrototypeThirdPerson>()){player=null;return;}
                motor=player.GetComponent<PrototypeThirdPerson>();player.enabled=false;
                if(stage==0){
                    var cc=player.GetComponent<CharacterController>();cc.enabled=false;
                    player.transform.position=new Vector3(0,.05f,25.3f);cc.enabled=true;
                    stage=1;
                }
                ready=EditorApplication.timeSinceStartup+2;return;
            }
            if(EditorApplication.timeSinceStartup<ready)return;
            string scene=SceneManager.GetActiveScene().name;
            if(stage==1){Capture("Stairwell-Unity.png",new Vector3(1,3,25),new Vector3(0,3.2f,31));stage=2;}
            if(stage==2&&scene=="Rooftop_Prototype"){
                Capture("RooftopAccess-Unity.png",new Vector3(-7,4,-2),new Vector3(0,1.4f,-9));
                stage=3; Debug.Log("STAIR_ASCENT_PASS: reached rooftop through fade trigger");
            }
            if(stage==3&&scene=="Hallway_Prototype"){stage=4;Debug.Log("STAIR_RETURN_PASS: arrived on upper landing "+player.transform.position);}
            Vector3 target=stage==2?new Vector3(0,0,31.5f):stage==3?new Vector3(0,0,-9):new Vector3(0,0,25.3f);
            Vector3 d=target-player.transform.position;d.y=0;
            if(stage==4&&d.magnitude<.15f){
                if(player.transform.position.y>.35f)throw new Exception("Descent did not reach ground");
                File.WriteAllText("Docs/Previews/Stairwell-PlayCheck.txt","PASS: staged at hallway stair approach; real movement motor ascended 12 steps, trigger faded to rooftop, walked through access door back to landing, descended to hallway. World A only. Puzzle and full classroom route not replayed.");
                Debug.Log("STAIR_PLAY_PASS");Finish(0);return;
            }
            player.transform.rotation=Quaternion.LookRotation(d);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W));InputSystem.Update();motor.Tick(keyboard);
        }catch(Exception e){Debug.LogException(e);Finish(1);}
    }
    static void Capture(string file,Vector3 position,Vector3 target){
        var cam=Camera.main;var p=cam.transform.position;var q=cam.transform.rotation;
        cam.transform.position=position;cam.transform.LookAt(target);
        var rt=new RenderTexture(1280,720,24);cam.targetTexture=rt;cam.Render();
        RenderTexture.active=rt;var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();
        Directory.CreateDirectory("Docs/Previews");File.WriteAllBytes("Docs/Previews/"+file,image.EncodeToPNG());
        cam.targetTexture=null;RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(image);rt.Release();UnityEngine.Object.DestroyImmediate(rt);cam.transform.SetPositionAndRotation(p,q);
    }
    static void Finish(int code){SessionState.SetBool("StairCheck",false);if(keyboard!=null)InputSystem.RemoveDevice(keyboard);EditorApplication.Exit(code);}
}
