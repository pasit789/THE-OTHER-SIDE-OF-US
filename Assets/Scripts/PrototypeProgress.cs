using UnityEngine;

// Progress lasts for one play session, including travel between prototype scenes.
public static class PrototypeProgress
{
    public static bool OtherWorld { get; set; }
    public static bool NotebookRead {get; set;}
    public static string OpenNotebook()
    {
        string label = NotebookRead ? (OtherWorld ? "กลับโลกเดิม" : "ข้ามไปอีกโลก") : "พลิกไปอีกหน้า";
        NotebookRead = true;
        return label;
    }

    public static bool LightRequestRead { get; set; }
    public static bool HallwayLightsSolved { get; set; }
    public static bool LightReplyRead { get; set; }
    public static int LightSequenceStep { get; set; }
    public static int LightMistakes { get; set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        NotebookRead = false;
        OtherWorld = false;
        LightRequestRead = false;
        HallwayLightsSolved = false;
        LightReplyRead = false;
        LightSequenceStep = 0;
        LightMistakes = 0;
    }
}
