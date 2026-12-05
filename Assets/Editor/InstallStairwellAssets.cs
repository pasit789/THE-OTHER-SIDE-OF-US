using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InstallStairwellAssets
{
    const string Folder = "Assets/Models/StairwellLowPoly";
    public static void Run()
    {
        AssetDatabase.Refresh();
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] {Folder}))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            foreach (var source in model.GetComponentsInChildren<Renderer>().SelectMany(r=>r.sharedMaterials).Distinct())
            {
                string matPath = Folder + "/" + source.name + ".mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (!mat)
                {
                    mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                    mat.name = source.name;
                    mat.SetColor("_BaseColor", source.color);
                    mat.SetFloat("_Smoothness", .15f);
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),source.name),mat);
            }
            importer.SaveAndReimport();
        }
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Hallway_Prototype.unity");
        if (!GameObject.Find("Authored stairwell")) {
        string[] old = {"Staircase - 12 steps","Upper landing","Landing end wall","Stair side left","Stair side right","Stairwell roof","Stairwell upper left","Stairwell upper right","Stairwell front infill","Roof door - open leaf"};
        foreach (var t in UnityEngine.Object.FindObjectsByType<Transform>())
            if (old.Contains(t.name)) t.gameObject.SetActive(false);
        var root = new GameObject("Authored stairwell").transform;
        Place("SchoolStaircase",root,new Vector3(0,0,26));
        Place("StairLandingDoor",root,new Vector3(0,2.16f,31.7f));
        var exit = GameObject.Find("Rooftop stair exit");
        exit.transform.position = new Vector3(0,3.36f,31.35f);
        exit.GetComponent<BoxCollider>().size = new Vector3(1.4f,2.4f,.35f);
        Physics.SyncTransforms();
        for(int i=0;i<12;i++)
        {
            if(!Physics.Raycast(new Vector3(0,5,26+i*.32f+.16f),Vector3.down,out var hit,6)
               || Mathf.Abs(hit.point.y-(i+1)*.18f)>.03f) throw new Exception("Step surface failed "+i);
        }
        EditorSceneManager.SaveScene(scene); }
        scene = EditorSceneManager.OpenScene("Assets/Scenes/Rooftop_Prototype.unity");
        GameObject.Find("Stairwell access")?.SetActive(false);
        GameObject.Find("Doors and windows")?.SetActive(false);
        var roofRoot = new GameObject("Authored rooftop access").transform;
        Place("RooftopAccessHouse",roofRoot,new Vector3(0,0,-7.7f));
        var back = GameObject.Find("Return to hallway").GetComponent<WalkSceneExit>();
        back.arrivalPosition = new Vector3(0,2.21f,30.2f);
        Physics.SyncTransforms();
        if(Physics.Raycast(new Vector3(0,1,-6),Vector3.back,3,~0,QueryTriggerInteraction.Ignore)) throw new Exception("Rooftop doorway blocked");
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("STAIR_INSTALL_PASS: 12 step heights, open rooftop doorway, return on landing.");
    }
    static void Place(string name,Transform root,Vector3 position)
    {
        var parent = new GameObject(name+" placement").transform;
        parent.SetParent(root); parent.position=position;
        var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/"+name+".fbx"));
        model.transform.SetParent(parent,false);
        foreach(var mesh in model.GetComponentsInChildren<MeshFilter>())
            mesh.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;
    }
}

