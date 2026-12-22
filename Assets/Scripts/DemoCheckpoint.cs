using UnityEngine;

[System.Serializable]
public class DemoCheckpoint
{
    public int stage, trust, affection, pieces, fitted, nails;
    public bool other, read, sent, memory, peaceful;
    public int libraryCards;
    public bool librarySolved;
    public string scene;
    static string Key => Application.isBatchMode ? "SchoolDemo.batch" : "SchoolDemo.v1";
    public static DemoCheckpoint Current { get; private set; } = new();
    public static bool Exists => PlayerPrefs.HasKey(Key);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => Current = new();

    public static void Save()
    {
        var data = Current;
        data.scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        data.other = PrototypeProgress.OtherWorld;
        data.read = PrototypeProgress.NotebookRead;
        data.sent = ClassroomPrototype.MessageSent;
        DeskRepair.Capture(data);
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public static void Resume()
    {
        var data = JsonUtility.FromJson<DemoCheckpoint>(PlayerPrefs.GetString(Key));
        Current = data;
        PrototypeProgress.OtherWorld = data.other;
        PrototypeProgress.NotebookRead = data.read;
        ClassroomPrototype.MessageSent = data.sent;
        DeskRepair.Restore(data);
        UnityEngine.SceneManagement.SceneManager.LoadScene(data.scene);
    }
}
