using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class Week05CustomArt
{
    [MenuItem("Week05/Apply custom robot and drone")]
    static void Apply()
    {
        if(EditorApplication.isPlaying) return;
        var reports = new List<string>();
        Sprite Make(string name,int px) {
            var s=ArtStudioWindow.ProcessToAsset("Assets/CG2Week5/MyArt/_Raw/"+name+".png",px,false,1,1,0,.12f,true,
                new Color(.08f,.07f,.1f,1),name,out string report);
            reports.Add(name+": "+report);return s;
        }
        var player=Make("player_robot",64);
        var enemy=Make("enemy_drone",48);
        if(!player || !enemy) throw new System.Exception("Custom art processing failed");
        var sr=GameObject.FindGameObjectWithTag("Player").GetComponent<SpriteRenderer>();
        Undo.RecordObject(sr,"Custom player art");sr.sprite=player;EditorUtility.SetDirty(sr);
        const string path="Assets/StarterProject/Prefabs/Enemy.prefab";
        var root=PrefabUtility.LoadPrefabContents(path);
        try {root.GetComponent<SpriteRenderer>().sprite=enemy; PrefabUtility.SaveAsPrefabAsset(root,path);}
        finally {PrefabUtility.UnloadPrefabContents(root);}
        var icons=AssetDatabase.LoadAssetAtPath<CG2IconSet>("Assets/CG2Week5/Art/CG2IconSet.asset");
        int replaced=0;
        foreach(var img in Object.FindObjectsByType<Image>(FindObjectsInactive.Include,FindObjectsSortMode.None)) {
            if(!img.sprite) continue;
            string old=AssetDatabase.GetAssetPath(img.sprite);
            if(!old.StartsWith("Assets/CG2Week5/Art/Placeholder/icon_")) continue;
            string key=Path.GetFileNameWithoutExtension(old).Substring(5);
            var next=icons.Get(key);if(!next) continue;
            Undo.RecordObject(img,"Replace hidden icon reference");img.sprite=next;EditorUtility.SetDirty(img);replaced++;
        }
        reports.Add("Hidden old icon references replaced: "+replaced);
        Week5AtlasAndReview.BuildAtlases();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
        Directory.CreateDirectory("docs/week05");File.WriteAllLines("docs/week05/custom-art-processing.txt",reports);
        Debug.Log("[Week05 custom] "+string.Join("\n",reports));
    }
}
