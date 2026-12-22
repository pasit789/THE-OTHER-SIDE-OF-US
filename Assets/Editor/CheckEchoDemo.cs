using System;
using UnityEngine;
using UnityEditor;

public static class CheckEchoDemo
{
    public static void Run()
    {
        foreach (string name in new[] {"LostBag", "LonelyMask"})
        {
            var prefab = Resources.Load<GameObject>("Echoes/" + name);
            var renderer = prefab.GetComponentInChildren<Renderer>();
            var importer = (ModelImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(prefab));
            foreach (var source in renderer.sharedMaterials)
            {
                string path = "Assets/Resources/Echoes/" + source.name + ".mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!mat)
                {
                    mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                    mat.color = source.color;
                    mat.SetFloat("_Smoothness", .15f);
                    AssetDatabase.CreateAsset(mat,path);
                }
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),source.name),mat);
            }
            Debug.Log("ECHO_MODEL " + name + " " + renderer.bounds);
            importer.SaveAndReimport();
        }
        foreach (bool boss in new[]{false,true})
        foreach (var action in new[]{EchoBattle.Move.Talk,EchoBattle.Move.Attack})
        {
            var battle = new EchoBattle(boss,0);
            if (battle.Play(EchoBattle.Move.Memory,false)) throw new Exception("Missing memory");
            for (int i=0;i<20 && !battle.Won;i++)
                battle.Play(battle.Intent == 6 ? EchoBattle.Move.Defend : action,false);
            if (!battle.Won || battle.Peace != (action == EchoBattle.Move.Talk) || battle.Play(action,false))
                throw new Exception("Bad outcome");
        }
        var test = new EchoBattle(true,0);
        if (!test.Play(EchoBattle.Move.Memory,true) || test.Play(EchoBattle.Move.Memory,true)) throw new Exception("Reuse");
        for (int i=0;i<8;i++) test.Play(EchoBattle.Move.Attack,false);
        if (test.Health != 0) throw new Exception("Defeat");
        Debug.Log("ECHO_RULES_PASS");
    }
}
