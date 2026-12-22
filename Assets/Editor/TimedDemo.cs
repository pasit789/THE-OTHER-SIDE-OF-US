using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public static partial class LibraryJourneyCheck
{
    static double startTime;
    static bool Timed => SessionState.GetBool("TimedDemo",false);
    const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    public static void TimeDemo()
    {
        SessionState.SetBool("TimedDemo",true);
        Run();
    }

    static void BuildDemo()
    {
        startTime = EditorApplication.timeSinceStartup;
        Walk(1.3f,-5); Walk(1.3f,-1);
        Once(() => Note("Note","พลิกไปอีกหน้า",Key.Digit1,true));
        Once(() => {
            Aim(GameObject.Find("Reply").GetComponent<Collider>());
            Input(Key.E);
            Input(Key.Digit1);
            if (!DemoCheckpoint.Current.memory) throw new Exception("Reply missed");
            Pass("Memory");
        });
        Walk(1.3f,-5); Walk(4.6f,-5.5f);
        Once(() => Door("Door")); WaitScene("Hallway_Prototype");
        Walk(0,3); Pickup("I");
        Walk(0,4); Walk(8,4); Walk(8,8); Pickup("II");
        Walk(8,4); Walk(22,4); Pickup("III");
        Walk(24,4); Walk(24,12); Walk(32,12); Walk(32,19); Pickup("IV");
        Walk(32,12); Walk(16,12); Walk(16,23); Pickup("V");
        Walk(16,27.5f); Walk(12,28.5f); Card(0);
        Walk(20,28.5f); Card(2);
        Walk(18,28.5f); Walk(18,34.6f); Walk(19,34.6f);
        Once(() => Note("World notebook","กลับโลกเดิม",Key.Digit1,false));
        Walk(20,33.5f); Card(1);
        Walk(12,33.5f); Card(3);
        Walk(19,34.6f);
        Once(() => {
            Aim(GameObject.Find("World notebook").GetComponent<Collider>());
            Input(Key.E);
            Input(Key.Digit3);
            var library = controller.GetComponent<LibraryMemories>();
            if (!library.Open) throw new Exception("Ordering did not open");
            foreach (var key in new[]{Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4}) Input(key);
            if (DemoCheckpoint.Current.librarySolved || !library.Open) throw new Exception("Invalid sequence accepted");
            foreach (var key in new[]{Key.Digit2,Key.Digit4,Key.Digit1,Key.Digit3}) Input(key);
            if (!DemoCheckpoint.Current.librarySolved || library.Open) throw new Exception("Correct order rejected");
            Pass("Library solved after one wrong order");
        });
        Once(() => Note("World notebook","ข้ามไปอีกโลก",Key.Digit1,true));
        Walk(18,34.6f); Walk(18,27.5f); Walk(16,27.5f); Walk(16,20);
        Walk(0,20); Walk(0,22);
        Once(() => {
            Aim(GameObject.Find("Sealed masonry wall").GetComponent<Collider>());
            Input(Key.E);
            if (!controller.GetComponent<DeskRepair>().Open) throw new Exception("Wall not open");
            Pass("Start assembly");
        });
        for (int i=0;i<5;i++)
        {
            int piece = i;
            Once(() => Place(piece));
        }
        steps.Enqueue(() => {
            var job = controller.GetComponent<DeskRepair>();
            if (!job.Open) throw new Exception("Repair closed early");
            float beat = (float)typeof(DeskRepair).GetMethod("Beat",Hidden).Invoke(job,null);
            float target = (float)typeof(DeskRepair).GetField("targetCenter",Hidden).GetValue(null);
            if (Mathf.Abs(beat-target) < .06f) Input(Key.Space);
            if (job.Open) return false;
            Pass("Wall cleared");
            return true;
        });
        Approach(25); Fight(1);
        Approach(32);
        steps.Enqueue(() => SceneManager.GetActiveScene().name == "Rooftop_Prototype" && !SceneFadeTransition.IsTransitioning);
        Once(() => Pass("Roof reached"));
        Approach(11); Fight(2);
    }

    static void Card(int index)
    {
        Once(() => {
            var card = GameObject.Find("Library memory " + index);
            Aim(card.GetComponent<Collider>());
            Input(Key.E);
            if (card.activeSelf || (DemoCheckpoint.Current.libraryCards & (1<<index)) == 0)
                throw new Exception("Card missed " + index);
            Pass("Library card " + index);
        });
    }

    static void Pickup(string id)
    {
        Once(() => {
            var shard = GameObject.Find("Masonry fragment "+id);
            Aim(shard.GetComponent<Collider>());
            Input(Key.E);
            if (shard.activeSelf) throw new Exception("Missed "+id);
            Pass("Picked up "+id);
        });
    }

    static void Place(int i)
    {
        var job = controller.GetComponent<DeskRepair>();
        Vector2 Point(string field) => ((Vector2[])typeof(DeskRepair).GetField(field,Hidden).GetValue(job))[i];
        void MouseEvent(EventType type,int button,Vector2 pos)
        {

            typeof(DeskRepair).GetMethod("Drag",Hidden).Invoke(job,new object[]{type,button,pos});
        }
        MouseEvent(EventType.MouseDown,0,Point("tray"));
        MouseEvent(EventType.MouseDown,1,Point("tray"));
        MouseEvent(EventType.MouseUp,0,Point("slots"));
        int fitted = (int)typeof(DeskRepair).GetField("fitted",Hidden).GetValue(null);
        if ((fitted & (1<<i)) == 0) throw new Exception("Failed placement "+i);
    }

    static void Approach(float z)
    {
        steps.Enqueue(() => {
            if (EchoDirector.Busy || SceneFadeTransition.IsTransitioning) { KeyState(); return true; }
            var delta = new Vector3(0,controller.transform.position.y,z)-controller.transform.position;
            controller.transform.rotation = Quaternion.LookRotation(delta);
            KeyState(Key.W);
            motor.Tick(keyboard);
            return false;
        });
    }

    static void Fight(int stage)
    {
        steps.Enqueue(() => {
            var director = controller.GetComponent<EchoDirector>();
            var battle = (EchoBattle)typeof(EchoDirector).GetField("battle",Hidden).GetValue(director);
            if (battle == null) return false;
            if (battle.Turn == 0) Pass("Encounter " + stage);
            if (battle.Won)
            {
                if (Time.time < (float)typeof(EchoDirector).GetField("nextTurn",Hidden).GetValue(director)) return false;
                if (DemoCheckpoint.Current.stage != stage || !battle.Peace) throw new Exception("Wrong outcome");
                Pass("Peaceful win "+stage);
                director.Leave();
                return true;
            }
            director.Act(battle.Intent == 6 ? EchoBattle.Move.Defend :
                battle.UsedMemory ? EchoBattle.Move.Talk : EchoBattle.Move.Memory);
            return false;
        });
    }
}
