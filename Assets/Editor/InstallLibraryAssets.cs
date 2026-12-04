using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InstallLibraryAssets
{
    private const string Folder = "Assets/Models/LibraryLowPoly";

    public static void Review()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Hallway_Prototype.unity");
        Physics.SyncTransforms();
        if (!Physics.Raycast(new Vector3(18, 1, 30.35f), Vector3.left, out var hit, 2.3f) ||
            !hit.collider.GetComponent<MeshCollider>())
            throw new Exception("Library shelf collision missing");
        var tableCollider = GameObject.Find("Reading table").GetComponent<MeshCollider>();
        if (!tableCollider || !tableCollider.Raycast(new Ray(new Vector3(20, 2, 34.6f), Vector3.down), out hit, 1.5f))
            throw new Exception("Reading table collision missing; hit=" + (hit.collider ? hit.collider.name : "none") + "; point=" + hit.point);
        // DeskRepair hides this legacy puzzle prop at runtime; match that visibility for the preview only.
        var legacyPlank = GameObject.Find("Loose repair plank");
        if (legacyPlank) legacyPlank.SetActive(false);
        var camera = UnityEngine.Object.FindAnyObjectByType<Camera>();
        camera.transform.SetPositionAndRotation(new Vector3(21.4f, 2.9f, 27.8f), Quaternion.identity);
        camera.transform.LookAt(new Vector3(16.4f, 1, 32.7f));
        camera.fieldOfView = 68;
        var rt = new RenderTexture(1600,900,24);
        camera.targetTexture = rt;
        ShaderUtil.allowAsyncCompilation = false;
        camera.Render();
        RenderTexture.active = rt;
        var image = new Texture2D(1600,900,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,1600,900),0,0); image.Apply();
        System.IO.File.WriteAllBytes("Docs/Previews/Library-Unity.png",image.EncodeToPNG());
        camera.targetTexture=null; RenderTexture.active=null;
        UnityEngine.Object.DestroyImmediate(image);rt.Release();UnityEngine.Object.DestroyImmediate(rt);
        Debug.Log("LIBRARY_REVIEW_PASS: shelf and table collision rays; scene preview captured without saving camera changes.");
    }

    [MenuItem("Tools/The Other Side/Install Library Assets")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        AssetDatabase.Refresh();
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { Folder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            foreach (var source in model.GetComponentsInChildren<Renderer>().SelectMany(r => r.sharedMaterials).Distinct())
            {
                string materialPath = "Assets/Models/ClassroomLowPoly/" + source.name + ".mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (!material)
                {
                    materialPath = Folder + "/" + source.name + ".mat";
                    material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                    if (!material)
                    {
                        material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                        material.name = source.name;
                        material.SetColor("_BaseColor", source.color);
                        material.SetFloat("_Smoothness", .2f);
                        AssetDatabase.CreateAsset(material, materialPath);
                    }
                }
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), source.name), material);
            }
            importer.SaveAndReimport();
        }
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Hallway_Prototype.unity");
        if (GameObject.Find("Library low-poly furnishings"))
            throw new InvalidOperationException("Library kit is already installed; refusing to duplicate it.");
        // Retain authored greybox geometry inactive for rollback. Preserve room, lighting and routes.
        foreach (var t in UnityEngine.Object.FindObjectsByType<Transform>())
            if (new[] { "Bookcase end", "Book shelf", "Book spines", "Table support", "Library landmark shelf" }.Contains(t.name))
                t.gameObject.SetActive(false);
        var oldTable = GameObject.Find("Reading table");
        Vector3 tablePosition = oldTable.transform.position;
        oldTable.name = "Reading table - preserved greybox";
        oldTable.SetActive(false);
        var root = new GameObject("Library low-poly furnishings").transform;
        foreach (float x in new[] { 12f, 16f, 20f })
        foreach (float z in new[] { 30.35f, 31.65f })
            Place("LibraryShelf_Filled", root, new Vector3(x, 0, z), 90, true);
        Place("LibraryShelf_Empty", root, new Vector3(17.5f, 0, 24), 90, true);
        var table = Place("LibraryReadingTable", root, new Vector3(tablePosition.x, 0, tablePosition.z), 90, true);
        // Notebook code uses the named renderer's bounds to place its interaction collider.
        table.GetComponentInChildren<Renderer>().gameObject.name = "Reading table";
        Place("LibraryBooks_Stack", root, new Vector3(20, .78f, 35.18f), 90, false);
        Place("LibraryCardBox", root, new Vector3(20.2f, .78f, 34.0f), 90, false);
        Place("LibraryBookend", root, new Vector3(19.75f, .78f, 35.15f), 90, false);
        Place("LibraryBooks_Row", root, new Vector3(17.5f, .1425f, 24), 90, false);
        Place("LibraryBook_Single", root, new Vector3(20.2f, .78f, 35.12f), 90, false);
        Physics.SyncTransforms();
        foreach (var r in root.GetComponentsInChildren<Renderer>())
            foreach (var m in r.sharedMaterials)
                if (!m || m.shader.name != "Universal Render Pipeline/Lit") throw new Exception("Invalid library material");
        if (Mathf.Abs(GameObject.Find("Reading table").GetComponent<Renderer>().bounds.max.y - .78f) > .02f)
            throw new Exception("Unexpected table scale: " + GameObject.Find("Reading table").GetComponent<Renderer>().bounds);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("LIBRARY_INSTALLED: 7 shelves, reading table, 5 props; URP materials and table height checked.");
    }

    private static GameObject Place(string name, Transform parent, Vector3 position, float yaw, bool collision)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/" + name + ".fbx");
        if (!asset) throw new Exception("Missing " + name);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        // Keep the FBX's imported axis conversion; rotate a placement parent instead.
        var placement = new GameObject(name + " placement").transform;
        placement.SetParent(parent);
        placement.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
        instance.transform.SetParent(placement, false);
        if (collision)
            foreach (var mesh in instance.GetComponentsInChildren<MeshFilter>())
            {
                // Static concave furniture keeps the actual under-table space traversable.
                var collider = mesh.gameObject.AddComponent<MeshCollider>();
                collider.sharedMesh = mesh.sharedMesh;
            }
        return instance;
    }
}
