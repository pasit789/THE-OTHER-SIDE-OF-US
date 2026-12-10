using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InstallSchoolClock
{
    const string Folder = "Assets/Models/SchoolClock/";
    public static void Run()
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "SchoolWallClock.fbx");
        var importer = (ModelImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(asset));
        foreach (var source in asset.GetComponentInChildren<Renderer>().sharedMaterials)
        {
            string path = Folder + source.name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.color = source.color;
                material.SetFloat("_Smoothness", .22f);
                AssetDatabase.CreateAsset(material, path);
            }
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), source.name), material);
        }
        importer.SaveAndReimport();
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Classroom_Prototype.unity");
        if (GameObject.Find("Mounted school clock")) return;
        var root = new GameObject("Mounted school clock").transform;
        var obj = (GameObject)PrefabUtility.InstantiatePrefab(asset, root);
        var filter = obj.GetComponentInChildren<MeshFilter>();
        var mesh = filter.sharedMesh;
        var vertices = mesh.vertices;
        // The front pin sits furthest from the backplate pivot along the depth axis.
        float front = 0;
        foreach (var point in vertices)
        {
            float z = filter.transform.TransformPoint(point).z;
            if (Mathf.Abs(z) > Mathf.Abs(front)) front = z;
        }
        var normal = Vector3.back;
        // Use yaw only, including when the face needs a half turn.
        root.rotation = Quaternion.Euler(0, Vector3.SignedAngle(Vector3.forward * Mathf.Sign(front), normal, Vector3.up), 0);
        root.position = new Vector3(0,3.48f,12.84f);
        var bounds = obj.GetComponentInChildren<Renderer>().bounds;
        if (Mathf.Abs(bounds.size.y - .44f) > .01f) throw new Exception("Unexpected clock size " + bounds);
        if (!EditorSceneManager.SaveScene(scene)) throw new Exception("Could not save classroom");
        Debug.Log("CLOCK_INSTALLED Classroom " + bounds);
    }
}
}
    }
}
