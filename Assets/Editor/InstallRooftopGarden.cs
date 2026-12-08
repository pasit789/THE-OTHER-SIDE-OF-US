using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InstallRooftopGarden
{
    const string Folder = "Assets/Models/RooftopGardenLowPoly";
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
                var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/ClassroomLowPoly/"+source.name+".mat");
                if(!mat)mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Models/StairwellLowPoly/"+source.name+".mat");
                if(!mat)mat=AssetDatabase.LoadAssetAtPath<Material>(matPath);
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

        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Rooftop_Prototype.unity");
        if(GameObject.Find("Blender rooftop garden")) throw new Exception("Already installed");
        GameObject.Find("Rooftop garden dressing")?.SetActive(false);
        for(int i=1;i<=3;i++)GameObject.Find("Vent "+i)?.SetActive(false);
        var root=new GameObject("Blender rooftop garden").transform;
        PlaceAt("GardenBench",root,new Vector3(-9,0,10));
        PlaceAt("GardenBench",root,new Vector3(9,0,12));
        PlaceAt("GardenBench",root,new Vector3(-10,0,-3),90);
        PlaceAt("GardenBench",root,new Vector3(10,0,-4),-90);
        PlaceAt("GardenPergola",root,new Vector3(-9,0,10.5f));
        foreach(float x in new[]{-11f,-6f,6f,11f})PlaceAt("FlowerTrough",root,new Vector3(x,0,15.8f));
        foreach(float z in new[]{-10f,-3f,5f,12f}){
            PlaceAt("FlowerTrough",root,new Vector3(13.7f,0,z),90);
            PlaceAt("FlowerTrough",root,new Vector3(-13.7f,0,z),90);
        }
        for(int i=0;i<3;i++)PlaceAt("FlowerPot",root,new Vector3(4+i*.8f,0,-10.4f));
        for(int x=-14;x<=14;x+=4){
            PlaceAt("GardenFencePanel",root,new Vector3(x,1.3f,17.55f),0,false);
            PlaceAt("GardenFencePanel",root,new Vector3(x,1.3f,-17.55f),0,false);
        }
        for(int z=-16;z<=16;z+=4){
            PlaceAt("GardenFencePanel",root,new Vector3(-15.55f,1.3f,z),90,false);
            PlaceAt("GardenFencePanel",root,new Vector3(15.55f,1.3f,z),90,false);
        }
        for(int x=-15;x<=15;x+=2)for(int z=-17;z<=17;z+=2)
            PlaceAt("RoofPaver",root,new Vector3(x,.008f,z),0,false);
        PlaceAt("WateringCan",root,new Vector3(4,0,-8.8f));
        foreach(float x in new[]{-4.2f,-3.2f})PlaceAt("RooftopBin",root,new Vector3(x,0,-11.3f));
        for(int i=0;i<3;i++)PlaceAt("RooftopVent",root,new Vector3(-6,0,i*3));
        PlaceAt("TankLadder",root,new Vector3(5.85f,.35f,5.5f),0,false);
        Physics.SyncTransforms();
        var bench=root.Find("GardenBench placement").GetComponentInChildren<Renderer>();
        if(bench.bounds.size.y<1 || bench.bounds.size.y>1.5f)throw new Exception("Bench axis/scale invalid");
        foreach(var r in root.GetComponentsInChildren<Renderer>())
            foreach(var m in r.sharedMaterials)
                if(!m||m.shader.name!="Universal Render Pipeline/Lit")throw new Exception("Invalid material");
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Debug.Log("ROOF_GARDEN_INSTALL_PASS: 10 reusable Blender assets; bench scale, URP materials verified.");
    }
    static void PlaceAt(string name,Transform root,Vector3 position,float yaw=0,bool collision=true)
    {
        var placement=new GameObject(name+" placement").transform;
        placement.SetParent(root);placement.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0));
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/"+name+".fbx");
        if(!asset)throw new Exception("Missing "+name);
        var instance=(GameObject)PrefabUtility.InstantiatePrefab(asset);
        instance.transform.SetParent(placement,false);
        if(collision)foreach(var mesh in instance.GetComponentsInChildren<MeshFilter>())
            mesh.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;
    }
}
