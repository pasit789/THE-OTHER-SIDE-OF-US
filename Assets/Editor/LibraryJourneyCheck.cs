using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Opt-in integration check from the authored classroom spawn, without teleporting the player.</summary>
[InitializeOnLoad]
public static partial class LibraryJourneyCheck
{
    private static readonly Queue<Func<bool>> steps = new Queue<Func<bool>>();
    private static readonly List<string> results = new List<string>();
    private static CharacterController controller;
    private static PrototypeThirdPerson motor;
    private static MonoBehaviour owner;
    private static Keyboard keyboard;
    private static int frame = -1;
    private static double deadline;
    private static bool initialized;
    static LibraryJourneyCheck() { EditorApplication.update += Update; }

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Classroom_Prototype.unity");
        SessionState.SetBool("LibraryJourney", true);
        EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
        EditorApplication.isPlaying = true;
    }

    private static void BuildSteps()
    {
        Walk(1.3f,-5); Walk(1.3f,-1);
        Once(() => Note("Note","พลิกไปอีกหน้า",Key.Digit2,false));
        Once(() => Note("Note","ข้ามไปอีกโลก",Key.Digit1,true));
        Once(() => Note("Note","กลับโลกเดิม",Key.Digit2,true));
        Once(CheckQ);
        Walk(1.3f,-5); Walk(4.6f,-5.5f);
        Once(() => Door("Door")); WaitScene("Hallway_Prototype");
        Walk(0,4); Walk(8,4); Walk(8,12); Walk(16,12); Walk(16,24);
        Walk(16,27.5f); Walk(18,27.5f); Walk(18,34.6f); Walk(19,34.6f);
        Once(() => Note("World notebook","กลับโลกเดิม",Key.Digit1,false));
        Once(() => Note("World notebook","ข้ามไปอีกโลก",Key.Digit2,false));
        Once(CheckQ);
        Once(() => Note("World notebook","ข้ามไปอีกโลก",Key.Digit1,true));
        Walk(18,34.6f); Walk(18,27.5f); Walk(16,27.5f); Walk(16,24);
        Walk(16,12); Walk(8,12); Walk(8,4); Walk(0,4); Walk(-.8f,1);
        Once(() => Door("Classroom 201")); WaitScene("Classroom_Prototype");
        Once(() => {
            if (Vector3.Distance(controller.transform.position,new Vector3(4.6f,.05f,-5.5f))>.3f)
                throw new Exception("Incorrect classroom return spawn");
            if (!PrototypeProgress.OtherWorld) throw new Exception("World lost during scene travel");
            Pass("Classroom return spawn and world persistence");
        });
    }

    private static void Bind()
    {
        controller=Camera.main ? Camera.main.GetComponentInParent<CharacterController>() : null;
        if (!controller) return;
        motor=controller.GetComponent<PrototypeThirdPerson>();
        if (!motor) {controller=null;return;}
        owner=UnityEngine.Object.FindAnyObjectByType<ClassroomPrototype>();
        if (!owner) owner=controller.GetComponent<HallwayPlayer>();
        if (owner) owner.enabled=false;
        if (owner is HallwayPlayer) owner.SendMessage("SetCursor",true);
        var door=controller.GetComponent<PrototypeDoorTravel>();
        if (door) door.enabled=false;
    }

    private static void Update()
    {
        if (!SessionState.GetBool("LibraryJourney",false)||!EditorApplication.isPlaying) return;
        EditorApplication.QueuePlayerLoopUpdate();
        if (frame==Time.frameCount) return;
        frame=Time.frameCount;
        try {
            if (!controller) {Bind();if(!controller)return;}
            if (!initialized) {
                Application.runInBackground=true;
                keyboard=InputSystem.AddDevice<Keyboard>();
                if (Timed) BuildDemo(); else BuildSteps();
                initialized=true;deadline=EditorApplication.timeSinceStartup+30;
                Pass("Started at authored classroom spawn "+controller.transform.position);
            }
            if(EditorApplication.timeSinceStartup>deadline) throw new Exception("Movement/action timeout at "+controller.transform.position);
            if(controller.transform.position.y<-.3f) throw new Exception("Fell below floor");
            if(!steps.Peek()())return;
            steps.Dequeue();deadline=EditorApplication.timeSinceStartup+30;
            if(steps.Count==0){Pass(Timed ? "DEMO_PASS" : "JOURNEY_PASS: classroom-library-classroom, notebook choices, Q disabled, no player teleports");Finish(0);}
        } catch(Exception e){Debug.LogException(e);results.Add("FAIL: "+e);Finish(1);}
    }

    private static void Walk(float x,float z)
    {
        steps.Enqueue(()=>{
            Vector3 d=new Vector3(x,controller.transform.position.y,z)-controller.transform.position;
            if(d.magnitude<.13f){KeyState();Pass("Walk "+SceneManager.GetActiveScene().name+" "+controller.transform.position);return true;}
            controller.transform.rotation=Quaternion.LookRotation(d);
            KeyState(Key.W);motor.Tick(keyboard);return false;
        });
    }
    private static void Once(Action action){steps.Enqueue(()=>{action();return true;});}
    private static void WaitScene(string name){steps.Enqueue(()=>SceneManager.GetActiveScene().name==name&&controller&&owner);}
    private static void KeyState(params Key[] keys)
    {
        InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
        // EditorApplication.update defaults to the editor input phase. Exercise the gameplay phase explicitly.
        typeof(InputSystem).GetMethod("Update",BindingFlags.Static|BindingFlags.NonPublic,
            null,new[]{typeof(InputUpdateType)},null).Invoke(null,new object[]{InputUpdateType.Dynamic});
    }
    private static void Input(Key key){KeyState();KeyState(key);Debug.Log("JOURNEY_INPUT "+key+" pressed="+keyboard[key].wasPressedThisFrame+" current="+(Keyboard.current==keyboard)+" cursor="+Cursor.lockState);owner.SendMessage("Update");KeyState();}
    private static void Aim(Collider target)
    {
        var camera=controller.GetComponentInChildren<Camera>();
        camera.transform.position=controller.transform.position+Vector3.up*1.6f;
        camera.transform.LookAt(target.bounds.center);
        if(!PrototypeThirdPerson.InteractionRay(camera,out var hit)||hit.collider!=target)
            throw new Exception("Interaction ray blocked for "+target.name+" by "+(hit.collider?hit.collider.name:"nothing"));
    }
    private static void Note(string name,string expected,Key choice,bool world)
    {
        Aim(GameObject.Find(name).GetComponent<Collider>());
        Cursor.lockState=CursorLockMode.Locked;
        Input(Key.E);
        var value=(string)owner.GetType().GetField("notebookChoice",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(owner);
        if(value!=expected) throw new Exception("Notebook label: expected "+expected+", got "+value);
        Input(choice);
        if(PrototypeProgress.OtherWorld!=world)throw new Exception("Notebook world choice mismatch");
        Pass("Notebook "+name+": "+expected+" / "+choice+" / world B="+world);
    }
    private static void CheckQ(){bool before=PrototypeProgress.OtherWorld;Input(Key.Q);if(before!=PrototypeProgress.OtherWorld)throw new Exception("Q switched world");Pass("Q does not switch world");}
    private static void Door(string name)
    {
        Aim(GameObject.Find(name).GetComponent<Collider>());
        if(!controller.GetComponent<PrototypeDoorTravel>().TryTravel())throw new Exception("Door rejected: "+name);
        controller=null;owner=null;motor=null;Pass("Door travel "+name);
    }
    private static void Pass(string text){if (Timed) text = $"{EditorApplication.timeSinceStartup-startTime:F2}s {text}"; results.Add(text);Debug.Log("LIBRARY_JOURNEY "+text);}
    private static void Finish(int code)
    {
        Directory.CreateDirectory("Docs/Previews");File.WriteAllLines(Timed ? "Docs/Previews/DemoTiming.txt" : "Docs/Previews/Library-JourneyCheck.txt",results);
        SessionState.SetBool("TimedDemo",false);
        SessionState.SetBool("LibraryJourney",false);
        if(keyboard!=null)InputSystem.RemoveDevice(keyboard);
        EditorApplication.Exit(code);
    }
}
