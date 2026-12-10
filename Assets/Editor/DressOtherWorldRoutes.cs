using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class DressOtherWorldRoutes
{
    public static void Run()
    {
        Dress("Hallway");
        Dress("Rooftop");
    }

    static void Dress(string area)
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + area + "_Prototype.unity");
        var settings = new SerializedObject(UnityEngine.Object.FindFirstObjectByType<HallwayPlayer>());
        var field = settings.FindProperty("worldBScenery");
        if (field.objectReferenceValue) return;
        var root = new GameObject("World B - " + area + " scatter").transform;
        var originals = new List<GameObject>();
        if (area == "Hallway")
        {
            // Three spills sit against the outer walls of the four-metre corridor modules.
            foreach (var spill in new[] { new Vector3(-1.36f,0,6), new Vector3(10,0,13.34f), new Vector3(14.62f,0,20.9f) })
            {
                PlaceBook(root, "LibraryCardBox", spill, 34, 84);
                PlaceBook(root, "LibraryBooks_Stack", spill + new Vector3(.31f,0,-.45f), -29, 0);
                PlaceBook(root, "LibraryBook_Single", spill + new Vector3(.53f,0,-.84f), 57, 0);
                PlaceBook(root, "LibraryBook_Single", spill + new Vector3(.19f,0,-1.25f), 11, 0);
            }
        }
        else
        {
            var garden = GameObject.Find("Blender rooftop garden").transform;
            foreach (Transform prop in garden)
            {
                var p = prop.position;
                bool pot = prop.name == "FlowerPot placement";
                bool can = prop.name == "WateringCan placement";
                bool bench = prop.name == "GardenBench placement" && p.x > 8;
                if (!(pot || can || bench)) continue;
                var copy = UnityEngine.Object.Instantiate(prop.gameObject, root).transform;
                originals.Add(prop.gameObject);
                float dx = pot ? (p.x - 4) * .65f : -.55f;
                copy.position += new Vector3(dx,0,pot ? Mathf.Cos(p.x * 4) * .55f : .7f);
                copy.rotation = Quaternion.Euler(0,pot ? p.x * 37 : -27,0) * prop.rotation *
                    Quaternion.Euler(bench && p.z < 0 ? 83 : 0,0,bench ? 0 : 75);
                Ground(copy);
            }
            if (originals.Count != 6) throw new Exception("Expected two peripheral benches, three pots and a watering can");
        }
        root.gameObject.SetActive(false);
        field.objectReferenceValue = root.gameObject;
        var props = settings.FindProperty("worldAGardenProps");
        props.arraySize = originals.Count;
        for (int i=0; i<originals.Count; i++) props.GetArrayElementAtIndex(i).objectReferenceValue = originals[i];
        settings.ApplyModifiedPropertiesWithoutUndo();
        if (!EditorSceneManager.SaveScene(scene)) throw new Exception("Could not save " + area);
        Debug.Log("SCATTER_INSTALLED " + area + " props=" + root.childCount);
    }

    static void PlaceBook(Transform root, string model, Vector3 position, float yaw, float roll)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/LibraryLowPoly/" + model + ".fbx");
        var placement = new GameObject(model).transform;
        placement.SetParent(root);
        placement.SetPositionAndRotation(position, Quaternion.Euler(0,yaw,roll));
        PrefabUtility.InstantiatePrefab(asset, placement);
        Ground(placement);
    }

    static void Ground(Transform prop)
    {
        float bottom = prop.GetComponentsInChildren<Renderer>().Min(r => r.bounds.min.y);
        prop.position += Vector3.up * (.012f - bottom);
    }
}
