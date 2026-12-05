using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Opt-in scene dressing. Existing interaction targets remain untouched.</summary>
public static class DressRooftop
{
    const string Folder="Assets/Models/RooftopDecor";
    static Transform root;
    static Material plaster,steel,wood,soil,leaf,leafLight,terra,petal,tile;
    static Mesh foliage;
    public static void Run()
    {
        if(EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Rooftop_Prototype.unity");
        if(GameObject.Find("Rooftop garden dressing"))throw new InvalidOperationException("Dressing already installed.");
        System.IO.Directory.CreateDirectory(Folder); AssetDatabase.Refresh();
        plaster=Mat("Warm concrete",new Color(.66f,.68f,.63f));
        steel=Mat("Slate steel",new Color(.19f,.29f,.32f));
        wood=Mat("Honey wood",new Color(.55f,.32f,.14f));
        soil=Mat("Potting soil",new Color(.16f,.11f,.07f));
        leaf=Mat("Sage foliage",new Color(.25f,.40f,.21f));
        leafLight=Mat("Fresh foliage",new Color(.43f,.55f,.26f));
        terra=Mat("Terracotta",new Color(.62f,.30f,.18f));
        petal=Mat("Warm flowers",new Color(.90f,.66f,.29f));
        tile=Mat("Paving joints",new Color(.37f,.42f,.42f));
        foliage=new Mesh{name="Faceted foliage"};
        foliage.vertices=new[]{new Vector3(0,1,0),new Vector3(-.7f,0,0),new Vector3(0,0,-.7f),new Vector3(.7f,0,0),new Vector3(0,0,.7f),new Vector3(0,-.5f,0)};
        foliage.triangles=new[]{0,2,1,0,3,2,0,4,3,0,1,4,5,1,2,5,2,3,5,3,4,5,4,1};
        // Split normals for the intended low-poly appearance.
        var v=foliage.vertices;var indices=foliage.triangles;
        foliage.vertices=indices.Select(i=>v[i]).ToArray();
        foliage.triangles=Enumerable.Range(0,indices.Length).ToArray();foliage.RecalculateNormals();foliage.RecalculateBounds();
        AssetDatabase.CreateAsset(foliage,Folder+"/Faceted foliage.asset");
        root=new GameObject("Rooftop garden dressing").transform;

        // Keep the center route and existing notebook bench clear.
        for(int x=-14;x<=14;x+=2)Box("Paving joint",new Vector3(x,.003f,0),new Vector3(.018f,.006f,35.3f),tile,false);
        for(int z=-16;z<=16;z+=2)Box("Paving joint",new Vector3(0,.003f,z),new Vector3(31.3f,.006f,.018f),tile,false);
        for(int x=-14;x<=14;x+=4){Fence(new Vector3(x,0,17.55f),0);Fence(new Vector3(x,0,-17.55f),0);}
        for(int z=-16;z<=16;z+=4){Fence(new Vector3(-15.55f,0,z),90);Fence(new Vector3(15.55f,0,z),90);}
        foreach(float x in new[]{-11f,-6f,6f,11f})Planter(new Vector3(x,0,15.8f));
        foreach(float z in new[]{-10f,-3f,5f,12f}){Planter(new Vector3(13.7f,0,z),90);Planter(new Vector3(-13.7f,0,z),90);}
        Bench(new Vector3(-9,0,10),0);Bench(new Vector3(9,0,12),0);
        Bench(new Vector3(-10,0,-3),90);Bench(new Vector3(10,0,-4),-90);
        // Open pergola over the west seating corner, without blocking the approach.
        foreach(float x in new[]{-12f,-6f})foreach(float z in new[]{8f,13f})
            Box("Pergola post",new Vector3(x,1.45f,z),new Vector3(.14f,2.9f,.14f),steel);
        foreach(float x in new[]{-12f,-6f})Box("Pergola beam",new Vector3(x,2.92f,10.5f),new Vector3(.18f,.18f,5.5f),wood);
        for(float z=7.8f;z<=13.3f;z+=.65f)Box("Pergola slat",new Vector3(-9,3.05f,z),new Vector3(6.5f,.12f,.18f),wood,false);
        // Flower pots and a watering can suggest a school gardening club.
        for(int i=0;i<3;i++)Pot(new Vector3(4+i*.8f,0,-10.4f),.7f+i*.1f);
        Box("Watering can body",new Vector3(4,.25f,-8.8f),new Vector3(.42f,.4f,.26f),steel);
        var spout=Box("Watering can spout",new Vector3(4.3f,.38f,-8.8f),new Vector3(.38f,.07f,.07f),steel,false);spout.transform.rotation=Quaternion.Euler(0,0,30);
        Box("Can handle",new Vector3(3.78f,.48f,-8.8f),new Vector3(.06f,.36f,.06f),steel,false);
        foreach(float x in new[]{-4.2f,-3.2f}){
            Box("Recycling bin",new Vector3(x,.46f,-11.3f),new Vector3(.65f,.92f,.65f),steel);
            Box("Bin lid",new Vector3(x,.95f,-11.3f),new Vector3(.72f,.07f,.72f),plaster);
        }
        // Add detail to existing greybox utilities instead of replacing their interaction colliders.
        for(int i=0;i<3;i++){
            float z=i*3;
            Box("Vent cap",new Vector3(-6,1.24f,z),new Vector3(1.85f,.10f,1.45f),steel);
            for(int j=0;j<5;j++)Box("Vent grille",new Vector3(-5.14f,.35f+j*.16f,z),new Vector3(.03f,.05f,1.05f),steel,false);
        }
        for(int j=0;j<2;j++)Box("Tank ladder rail",new Vector3(5.5f+j*.7f,1.6f,5.50f),new Vector3(.055f,2.5f,.055f),steel,false);
        for(int j=0;j<7;j++)Box("Tank ladder rung",new Vector3(5.85f,.45f+j*.32f,5.50f),new Vector3(.7f,.045f,.055f),steel,false);
        foreach(var name in new[]{"Roof slab","Parapet north","Parapet south","Parapet west","Parapet east"})
            GameObject.Find(name).GetComponent<Renderer>().sharedMaterial=plaster;
        Physics.SyncTransforms();
        // Capsule-sized clearance along the authored public route, ignoring the player.
        foreach(var p in new[]{new Vector3(0,0,-6),new Vector3(0,0,0),new Vector3(0,0,7),new Vector3(0,0,12),new Vector3(-3,0,10),new Vector3(3,0,10)}){
            var hits=Physics.OverlapCapsule(p+Vector3.up*.4f,p+Vector3.up*1.4f,.30f,~0,QueryTriggerInteraction.Ignore);
            if(hits.Any(c=>c.transform.IsChildOf(root)))throw new Exception("Dressing obstructs route "+p);
        }
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Debug.Log("ROOFTOP_DRESS_PASS: garden, 4 benches, pergola, fencing, service props; 6 route-clearance samples.");
    }
    static Material Mat(string name,Color color){
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};
        m.SetColor("_BaseColor",color);m.SetFloat("_Smoothness",.15f);AssetDatabase.CreateAsset(m,Folder+"/"+name+".mat");return m;
    }
    static GameObject Box(string name,Vector3 p,Vector3 size,Material m,bool collide=true,Transform parent=null){
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;
        g.transform.SetParent(parent?parent:root,false);g.transform.localPosition=p;g.transform.localScale=size;
        g.GetComponent<Renderer>().sharedMaterial=m;if(!collide)UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());return g;
    }
    static void Fence(Vector3 p,float yaw){
        var f=new GameObject("Safety fence panel").transform;f.SetParent(root);f.position=p;f.rotation=Quaternion.Euler(0,yaw,0);
        for(int i=0;i<=8;i++)Box("Fence vertical",new Vector3(-2+i*.5f,2.05f,0),new Vector3(i%8==0?.055f:.018f,1.55f,.025f),steel,false,f);
        for(int i=0;i<5;i++)Box("Fence horizontal",new Vector3(0,1.3f+i*.38f,0),new Vector3(4,.018f,.025f),steel,false,f);
    }
    static void Planter(Vector3 p,float yaw=0){
        var f=new GameObject("Flower planter").transform;f.SetParent(root);f.position=p;f.rotation=Quaternion.Euler(0,yaw,0);
        Box("Planter trough",new Vector3(0,.23f,0),new Vector3(2.8f,.46f,.8f),terra,true,f);
        Box("Soil bed",new Vector3(0,.47f,0),new Vector3(2.65f,.025f,.65f),soil,false,f);
        for(int i=0;i<5;i++){Foliage(new Vector3(-1+i*.5f,.70f,0),new Vector3(.6f,.48f,.5f),i%2==0?leaf:leafLight,f);Foliage(new Vector3(-1+i*.5f,1.02f,.03f),Vector3.one*.14f,petal,f);}
    }
    static void Foliage(Vector3 p,Vector3 scale,Material m,Transform parent){
        var g=new GameObject("Faceted plant");g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=scale;
        g.AddComponent<MeshFilter>().sharedMesh=foliage;g.AddComponent<MeshRenderer>().sharedMaterial=m;
    }
    static void Pot(Vector3 p,float size){
        var f=new GameObject("Garden pot").transform;f.SetParent(root);f.position=p;
        Box("Pot",new Vector3(0,.25f,0),new Vector3(.5f,.5f,.5f),terra,true,f);
        Foliage(new Vector3(0,.75f,0),new Vector3(size,size,size),leaf,f);
    }
    static void Bench(Vector3 p,float yaw){
        var f=new GameObject("Slatted school bench").transform;f.SetParent(root);f.position=p;f.rotation=Quaternion.Euler(0,yaw,0);
        foreach(float x in new[]{-1f,1f}){Box("Bench leg",new Vector3(x,.25f,0),new Vector3(.12f,.5f,.55f),steel,true,f);Box("Back upright",new Vector3(x,.7f,.27f),new Vector3(.07f,1,.07f),steel,true,f);}
        for(int i=0;i<3;i++)Box("Seat slat",new Vector3(0,.49f,-.22f+i*.2f),new Vector3(2.6f,.08f,.17f),wood,true,f);
        for(int i=0;i<3;i++)Box("Back slat",new Vector3(0,.78f+i*.18f,.28f),new Vector3(2.6f,.14f,.07f),wood,true,f);
    }
}
