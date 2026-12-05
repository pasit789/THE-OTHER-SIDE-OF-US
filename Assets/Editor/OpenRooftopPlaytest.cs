using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>Open the authored rooftop spawn for manual testing; no automated input or scene edits.</summary>
public static class OpenRooftopPlaytest
{
    [MenuItem("Tools/The Other Side/Playtest Rooftop")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/Scenes/Rooftop_Prototype.unity");
        var gameView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if (gameView != null) EditorWindow.GetWindow(gameView).Focus();
        EditorApplication.isPlaying = true;
    }
}
