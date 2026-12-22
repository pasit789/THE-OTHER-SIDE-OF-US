using UnityEngine;
using UnityEngine.InputSystem;

public sealed class LibraryMemories : MonoBehaviour
{
    // Stable bit positions in the checkpoint, independent of discovery order.
    static readonly (float x, bool north, bool worldB, string from, string to)[] cards =
    {
        (12, false, true, "หนังสือ", "ดอกไม้"),
        (20, true, false, "อาทิตย์", "นาฬิกา"),
        (20, false, true, "ดอกไม้", "จันทร์"),
        (12, true, false, "นาฬิกา", "หนังสือ")
    };
    readonly Collider[] targets = new Collider[cards.Length];
    readonly int[] order = new int[cards.Length];
    int count;
    Collider focus;
    Material paper;
    string feedback = "";
    float until;
    public bool Open { get; private set; }
    DemoCheckpoint Data => DemoCheckpoint.Current;
    public bool Ready => Data.libraryCards == 15 && !Data.librarySolved;
    public string Objective
    {
        get
        {
            if (Ready) return "กลับไปที่สมุดบนโต๊ะห้องสมุด แล้วเลือกเรียงความทรงจำ";
            int found = 0;
            bool here = false;
            for (int i = 0; i < cards.Length; i++)
            {
                if (Found(i)) found++;
                else if (cards[i].worldB == PrototypeProgress.OtherWorld) here = true;
            }
            return (here ? "ค้นบัตรสีทองที่ปลายชั้นหนังสือในห้องสมุด" : "ใช้สมุดห้องสมุดเปลี่ยนโลกเพื่อหาบัตรที่เหลือ") + $"  {found}/4";
        }
    }

    bool Found(int i) => (Data.libraryCards & (1 << i)) != 0;
    static string Pair(int i) => cards[i].from + "  →  " + cards[i].to;

    public void Setup()
    {
        paper = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        paper.color = new Color(1,.74f,.22f);
        paper.EnableKeyword("_EMISSION");
        paper.SetColor("_EmissionColor",new Color(.75f,.36f,.06f));
        for (int i=0;i<cards.Length;i++)
        {
            var card = cards[i];
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = "Library memory " + i;
            obj.transform.position = new Vector3(card.x,1.32f,card.north ? 32.24f : 29.76f);
            obj.transform.localScale = new Vector3(.26f,.35f,.027f);
            obj.transform.rotation = Quaternion.Euler(0,0,i%2==0 ? 6 : -7);
            obj.GetComponent<Renderer>().sharedMaterial = paper;
            targets[i] = obj.GetComponent<Collider>();
        }
        Refresh();
    }

    public void Refresh()
    {
        focus = null;
        for (int i=0;i<cards.Length;i++)
            targets[i].gameObject.SetActive(!Data.librarySolved && !Found(i) && cards[i].worldB == PrototypeProgress.OtherWorld);
    }

    public bool Search(Camera view, Keyboard keys)
    {
        focus = null;
        if (!PrototypeThirdPerson.InteractionRay(view,out var hit)) return false;
        int index = System.Array.IndexOf(targets,hit.collider);
        if (index < 0) return false;
        focus = hit.collider;
        if (!keys.eKey.wasPressedThisFrame) return false;
        Data.libraryCards |= 1 << index;
        feedback = "พบความทรงจำ  ·  " + Pair(index);
        until = Time.time + 2.5f;
        Refresh();
        DemoCheckpoint.Save();
        return true;
    }

    public void Begin()
    {
        if (!Ready) return;
        count = 0;
        feedback = "";
        Open = true;
    }

    void Select(int index)
    {
        if (!Open || System.Array.IndexOf(order,index,0,count) >= 0) return;
        order[count++] = index;
        feedback = "";
        if (count < cards.Length) return;
        bool linked = cards[order[0]].from == "อาทิตย์";
        for (int i=1;i<count;i++)
            linked &= cards[order[i-1]].to == cards[order[i]].from;
        if (!linked)
        {
            feedback = "รอยต่อไม่ตรงกัน ลองเรียงใหม่";
            count = 0;
            return;
        }
        Data.librarySolved = true;
        Data.memory = true;
        feedback = "เชื่อมความทรงจำแล้ว  ·  ใช้ความทรงจำในการต่อสู้ได้";
        until = Time.time + 3;
        Open = false;
        DemoCheckpoint.Save();
    }

    public void Handle(Keyboard keys)
    {
        if (keys.escapeKey.wasPressedThisFrame) Open = false;
        else if (keys.backspaceKey.wasPressedThisFrame) count = Mathf.Max(0,count-1);
        else for (int i=0;i<cards.Length;i++)
            if (keys[Key.Digit1+i].wasPressedThisFrame)
            {
                Select(i);
                break;
            }
    }

    public void Draw(Camera view, GUIStyle text, GUIStyle button)
    {
        float width = Mathf.Min(620,Screen.width-24);
        float left = (Screen.width-width)/2;
        if (!Open)
        {
            if (Data.libraryCards != 0)
            {
                GUI.Label(new Rect(18,93,320,35),"M  ·  กดค้างดูบัตรความทรงจำ",text);
                if (Keyboard.current != null && Keyboard.current.mKey.isPressed)
                {
                    GUILayout.BeginArea(new Rect(left,(Screen.height-260)/2,width,260),GUI.skin.box);
                    GUILayout.Label(Data.librarySolved ? "เชื่อมความทรงจำแล้ว" : "บัตรจากห้องสมุด",text);
                    for (int i=0;i<cards.Length;i++)
                    {
                        string world = cards[i].worldB ? "B" : "A";
                        string clue = Found(i) ? Pair(i) : "ยังไม่พบ";
                        GUILayout.Label($"โลก {world}    {clue}",text,GUILayout.Height(42));
                    }
                    GUILayout.EndArea();
                    return;
                }
            }
            if (focus) PrototypeThirdPerson.DrawInteractionKey(view,focus);
            if (Time.time < until)
            {
                var banner = new Rect(left,Screen.height-86,width,60);
                GUI.Box(banner,"");
                GUI.Label(banner,feedback,text);
            }
            return;
        }
        GUILayout.BeginArea(new Rect(left,(Screen.height-340)/2,width,340),GUI.skin.box);
        GUILayout.Label("เรียงบัตรจากอาทิตย์ถึงจันทร์ ให้ท้ายบัตรตรงกับต้นใบถัดไป",text);
        string chain = "";
        for (int i=0;i<count;i++) chain += (i==0 ? "" : "   |   ") + Pair(order[i]);
        GUILayout.Label(count==0 ? feedback : chain,text,GUILayout.Height(42));
        for (int i=0;i<cards.Length;i++)
        {
            GUI.enabled = System.Array.IndexOf(order,i,0,count)<0;
            if (GUILayout.Button($"{i+1}   {Pair(i)}",button,GUILayout.Height(44))) Select(i);
        }
        GUI.enabled = true;
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("ย้อนหนึ่งใบ",button)) count = Mathf.Max(0,count-1);
        if (GUILayout.Button("ปิด",button)) Open = false;
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }

    void OnDestroy()
    {
        if (paper) Destroy(paper);
        foreach (var target in targets) if (target) Destroy(target.gameObject);
    }
}
