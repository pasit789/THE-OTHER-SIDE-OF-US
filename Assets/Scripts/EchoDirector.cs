using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-50)]
public class EchoDirector : MonoBehaviour
{
    static bool started;
    public static bool Busy { get; private set; }
    bool boss, menu;
    GameObject echo;
    EchoPerformance performance;
    Color sky, ambient;
    float mist;
    public string EndingTitle => Data.peaceful ? "เช้าวันใหม่" : "ดาดฟ้าที่ว่างเปล่า";
    EchoBattle battle;
    Vector3 anchor;
    float nextTurn, reaction, savedUntil;
    EchoBattle.Move lastMove;
    GUIStyle text, button;
    DemoCheckpoint Data => DemoCheckpoint.Current;
    HallwayPlayer player;
    Camera view;
    Quaternion originalRotation;
    Vector3 originalPosition;
    PrototypeThirdPerson motor;
    Renderer avatar;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState() { started = Busy = false; }

    void Start()
    {
        player = GetComponent<HallwayPlayer>();
        view = GetComponentInChildren<Camera>();
        if (!player)
        {
            menu = !started && !Application.isBatchMode;
            Busy = menu;
            started = true;
            return;
        }
        boss = gameObject.scene.name == "Rooftop_Prototype";
        anchor = boss ? new Vector3(0,0,11) : new Vector3(0,0,25);
        var model = Resources.Load<GameObject>("Echoes/" + (boss ? "LonelyMask" : "LostBag"));
        echo = Instantiate(model, anchor, Quaternion.identity);
        performance = echo.AddComponent<EchoPerformance>();
        performance.Prepare(boss,anchor);
        echo.SetActive(false);
    }

    void OnDestroy()
    {
        Busy = false;
        if (echo) Destroy(echo);
    }

    void Update()
    {
        if (SceneFadeTransition.IsTransitioning) return;
        if (menu || battle != null)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }
        if (Keyboard.current != null && Keyboard.current.f5Key.wasPressedThisFrame &&
            Cursor.lockState == CursorLockMode.Locked)
        {
            DemoCheckpoint.Save();
            savedUntil = Time.time + 2;
        }
        if (!echo) return;
        bool visible = player.IsOtherWorld && Data.stage == (boss ? 1 : 0) && Data.nails == 3;
        echo.SetActive(visible);
        if (!visible) return;
        Vector3 delta = transform.position - anchor;
        delta.y = 0;
        // The central bench stops the controller 3.7 metres from the mask.
        float encounterRadius = boss ? 4.2f : 1.7f;
        if (delta.sqrMagnitude > encounterRadius * encounterRadius || !player.Exploring) return;
        battle = new EchoBattle(boss, Data.trust + Data.affection);
        sky = view.backgroundColor;
        ambient = RenderSettings.ambientLight;
        mist = RenderSettings.fogDensity;
        Busy = true;
        motor = GetComponent<PrototypeThirdPerson>();
        motor.enabled = false;
        avatar = transform.Find("Player capsule").GetComponent<Renderer>();
        avatar.enabled = false;
        originalPosition = view.transform.localPosition;
        originalRotation = view.transform.localRotation;
        view.transform.position = anchor + new Vector3(0,1.42f,boss ? -4.3f : -2.6f);
        view.transform.LookAt(anchor + Vector3.up * (boss ? .85f : .4f));
    }

    void LateUpdate()
    {
        if (!echo || !echo.activeSelf) return;
        float pulse = Mathf.Sin(Time.time * 3);
        float hit = Mathf.Clamp01((reaction - Time.time) / .45f);
        float fall = battle != null && battle.Won ? 1 - hit : 0;
        performance.Animate(hit,fall);
        if (boss && battle != null && battle.Won)
        {
            float t = Mathf.Clamp01((Time.time - reaction + .45f) / 3.5f);
            float blend = Mathf.SmoothStep(0,1,t);
            bool peace = battle.Peace;
            performance.Finale(t,peace);
            view.backgroundColor = Color.Lerp(sky,peace ? new Color(1,.74f,.48f) : new Color(.018f,.025f,.07f),blend);
            RenderSettings.fogColor = view.backgroundColor;
            RenderSettings.fogDensity = Mathf.Lerp(mist,peace ? .012f : .105f,blend);
            RenderSettings.ambientLight = Color.Lerp(ambient,peace ? new Color(.76f,.59f,.44f) : new Color(.08f,.1f,.19f),blend);
            view.transform.position = anchor + Vector3.Lerp(new Vector3(0,1.42f,-4.3f),
                peace ? new Vector3(-2,1.6f,-2) : new Vector3(1,4,-5),blend);
            view.transform.LookAt(anchor + Vector3.up * (.85f + (peace ? blend : -blend*.6f)));
        }
        float approach = battle == null ? Mathf.PingPong(Time.time * .24f, .36f) : 0;
        echo.transform.position = anchor + Vector3.up * (.04f + .035f * pulse) +
            Vector3.forward * (approach + hit * (lastMove == EchoBattle.Move.Attack ? .24f : -.28f));
        echo.transform.rotation = Quaternion.Euler(hit * 12,180,pulse * 3 + fall * 62);
        echo.transform.localScale = Vector3.one * (1 - fall * .92f);
    }

    public void Leave()
    {
        if (battle == null || !battle.Won) return;
        performance.ClearFinale();
        view.backgroundColor = sky;
        RenderSettings.fogColor = sky;
        RenderSettings.fogDensity = mist;
        RenderSettings.ambientLight = ambient;
        if (boss && battle.Peace && player.IsOtherWorld) player.TrySwitchWorld();
        if (boss) DemoCheckpoint.Save();
        view.transform.SetLocalPositionAndRotation(originalPosition, originalRotation);
        avatar.enabled = motor.enabled = true;
        battle = null;
        Busy = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnGUI()
    {
        if (text == null)
        {
            var font = Font.CreateDynamicFontFromOSFont(new[]{"Tahoma","Arial"},22);
            text = new GUIStyle(GUI.skin.label){font=font,fontSize=20,alignment=TextAnchor.MiddleCenter,wordWrap=true};
            button = new GUIStyle(GUI.skin.button){font=font,fontSize=19};
        }
        float x = Screen.width / 2f;
        if (menu)
        {
            GUI.Box(new Rect(x-205,Screen.height*.3f,410,220),"");
            GUILayout.BeginArea(new Rect(x-180,Screen.height*.3f+20,360,190));
            GUILayout.Label("THE OTHER SIDE OF US",text);
            if (GUILayout.Button("เริ่มเกม",button,GUILayout.Height(45)))
            {
                menu = Busy = false;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            if (DemoCheckpoint.Exists && GUILayout.Button("เล่นต่อจากจุดบันทึก",button,GUILayout.Height(45)))
                DemoCheckpoint.Resume();
            GUILayout.Label("F5  บันทึกระหว่างสำรวจ",text);
            GUILayout.EndArea();
            return;
        }
        if (Time.time < savedUntil) GUI.Label(new Rect(x-160,90,320,48),"บันทึกแล้ว",text);
        if (battle == null)
        {
            if (boss && Data.stage == 0)
                GUI.Label(new Rect(x-240,15,480,55),"กลับไปสำรวจหน้าบันไดในโลก B",text);
            if (boss && Data.stage == 1)
                GUI.Label(new Rect(x-220,15,440,55),player.IsOtherWorld ? "ไปที่ม้านั่งกลางดาดฟ้า" : "ใช้สมุดบนม้านั่งเพื่อไปโลก B",text);
            return;
        }
        float width = Mathf.Min(680,Screen.width-24);
        var panel = new Rect(x-width/2,Screen.height-182,width,170);
        GUI.Box(panel,"");
        GUILayout.BeginArea(new Rect(panel.x+10,panel.y+8,width-20,155));
        if (battle.Won)
        {
            GUILayout.Label(boss ? EndingTitle : "ทางขึ้นดาดฟ้าเปิดแล้ว",text);
            GUILayout.Label(boss ? player.EndingLine(battle.Peace) : battle.Peace ? "คลี่คลายความรู้สึกได้" : "เอาชนะด้วยการต่อสู้",text);
            GUI.enabled = Time.time >= nextTurn;
            if (GUILayout.Button("กลับไปสำรวจ",button,GUILayout.Height(45))) Leave();
            GUI.enabled = true;
        }
        else if (battle.Health <= 0)
        {
            GUILayout.Label("หมดแรง",text);
            if (GUILayout.Button("ลองอีกครั้ง",button,GUILayout.Height(48))) battle = new EchoBattle(boss,Data.trust + Data.affection);
        }
        else
        {
            GUILayout.Label((boss ? "หน้ากากแห่งความโดดเดี่ยว" : "กระเป๋าที่ถูกลืม") +
                $"    พลัง {battle.Health}/12    ต้านทาน {battle.Resistance}    สงบ {battle.Calm}/{battle.Goal}",text);
            GUILayout.Label(battle.Intent == 6 ? "กำลังพุ่งใส่  −6   ป้องกันเพื่อรับมือ" : "โจมตีเบา  −2",text);
            GUILayout.BeginHorizontal();
            foreach (EchoBattle.Move move in System.Enum.GetValues(typeof(EchoBattle.Move)))
            {
                GUI.enabled = Time.time >= nextTurn && (move != EchoBattle.Move.Memory || Data.memory && !battle.UsedMemory);
                string label = move switch { EchoBattle.Move.Attack=>"โจมตี", EchoBattle.Move.Defend=>"ป้องกัน",
                    EchoBattle.Move.Talk=>"พูดคุย", _=>"ความทรงจำ" };
                if (GUILayout.Button(label,button,GUILayout.Height(48))) Act(move);
            }
            GUI.enabled = true;
            GUILayout.EndHorizontal();
            GUILayout.Label(player.BattleLine(lastMove),text);
        }
        GUILayout.EndArea();
    }

    public void Act(EchoBattle.Move move)
    {
        if (battle == null || Time.time < nextTurn || !battle.Play(move,Data.memory)) return;
        performance.Cue(move,battle.Won,battle.Peace);
        lastMove = move;
        reaction = nextTurn = Time.time + .45f;
        if (!battle.Won) return;
        if (boss) nextTurn = Time.time + 3.5f;
        Data.stage++;
        Data.peaceful = battle.Peace;
        if (battle.Peace) Data.trust += 2;
        DemoCheckpoint.Save();
    }
}
