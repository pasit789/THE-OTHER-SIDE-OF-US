using System;
using System.Linq;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClassroomScatterCheck
{
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Classroom_Prototype.unity");
        var chairs = scene.GetRootGameObjects().Where(o => o.name.StartsWith("Student chair ")).ToArray();
        var originals = chairs.Select(o => new Pose(o.transform.position, o.transform.rotation)).ToArray();
        var room = UnityEngine.Object.FindFirstObjectByType<ClassroomPrototype>();
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(ClassroomPrototype).GetMethod("CaptureChairPoses", flags).Invoke(room, null);
        foreach (bool other in new[] {true, false, true})
        {
            typeof(ClassroomPrototype).GetField("otherWorld", flags).SetValue(room, other);
            typeof(ClassroomPrototype).GetMethod("ApplyWorld", flags).Invoke(room, null);
            int moved = chairs.Where((o, i) => o.transform.position != originals[i].position ||
                Quaternion.Angle(o.transform.rotation, originals[i].rotation) > .01f).Count();
            if (chairs.Length != 15 || moved != (other ? 7 : 0))
                throw new Exception($"Unexpected classroom layout: {moved}/{chairs.Length} displaced");
        }
        Debug.Log("CLASSROOM_SCATTER_PASS: B/A/B, seven displaced, all fifteen restored in A");
    }
}
