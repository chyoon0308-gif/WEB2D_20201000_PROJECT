using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.Tilemaps;

// Reproducible Inspector presets; the provided TilemapLab remains unchanged.
public static class Week04Setup
{
    [MenuItem("Week04/Install game camera bounds")]
    static void Bounds() {
        if(EditorApplication.isPlaying) return;
        var ground=GameObject.Find("Tilemap_Ground")?.GetComponent<Tilemap>();
        var camera=Camera.main;
        if(!ground || !camera) { Debug.LogError("Open the generated game scene first."); return; }
        var bounds=camera.GetComponent<Week04CameraBounds>();
        if(!bounds) bounds=Undo.AddComponent<Week04CameraBounds>(camera.gameObject);
        Undo.RecordObject(bounds,"Set map bounds"); bounds.ground=ground;
        EditorUtility.SetDirty(bounds);
        EditorSceneManager.SaveScene(camera.gameObject.scene);
        Debug.Log("[Week04 camera] Bound viewport to ground cell bounds: "+ground.cellBounds);
    }
    [MenuItem("Week04/Inspect ground texture")]
    static void InspectTexture() => Selection.activeObject=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/CG2Week4/Art/tile_ground_32.png");
    [MenuItem("Week04/Log game state")]
    static void GameState() {
        var p=GameObject.FindGameObjectWithTag("Player");
        var c=Camera.main;
        if(!p || !c) return;
        var wall=GameObject.Find("Tilemap_Wall").GetComponent<CompositeCollider2D>();
        Debug.Log($"[Week04 gameplay] time={Time.time:F2} player={p.transform.position:F4} camera={c.transform.position:F4} size={c.orthographicSize} aspect={c.aspect:F6} wallContact={p.GetComponent<Collider2D>().IsTouching(wall)}");
    }
    [MenuItem("Week04/Open game scene")]
    static void OpenGame() {
        if (EditorApplication.isPlaying || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/StarterProject/Scenes/SampleScene.unity");
    }
    static void Configure(int id) {
        if (EditorApplication.isPlaying) return;
        var lab=Object.FindAnyObjectByType<TilemapLab>();
        if(!lab) return;
        // Atlas OFF for baseline cases, ON for the sixth case.
        EditorSettings.spritePackerMode=id==6?SpritePackerMode.SpriteAtlasV2:SpritePackerMode.Disabled;
        var s=new SerializedObject(lab);
        s.FindProperty("mapSize").intValue=id==5?50:80;
        s.FindProperty("renderMode").intValue=(int)(id==2?TilemapRenderer.Mode.Individual:TilemapRenderer.Mode.Chunk);
        s.FindProperty("textureSpread").enumValueIndex=(id==3||id==6)?1:0;
        s.FindProperty("autoChunkCulling").boolValue=id!=4;
        s.FindProperty("manualCullingBounds").vector3Value=new Vector3(4,4,4);
        s.FindProperty("useSpriteRenderersInstead").boolValue=id==5;
        s.FindProperty("randomSeed").intValue=20260401;
        s.FindProperty("showOverlay").boolValue=false;
        s.ApplyModifiedProperties();
        QualitySettings.vSyncCount=0;
        EditorSceneManager.SaveScene(lab.gameObject.scene);Selection.activeGameObject=lab.gameObject;
        Debug.Log("[Week04 condition] #"+id);
    }
    [MenuItem("Week04/1 Chunk Single Auto")] static void A()=>Configure(1);
    [MenuItem("Week04/2 Individual Single Auto")] static void B()=>Configure(2);
    [MenuItem("Week04/3 Chunk Mixed Auto")] static void C()=>Configure(3);
    [MenuItem("Week04/4 Chunk Single Manual")] static void D()=>Configure(4);
    [MenuItem("Week04/5 SpriteRenderer 50")] static void E()=>Configure(5);
    [MenuItem("Week04/6 Chunk Mixed Atlas")] static void F()=>Configure(6);
    [MenuItem("Week04/Create TileAtlas")]
    static void Atlas() {
        if(EditorApplication.isPlaying) return;
        const string path="Assets/CG2Week4/TileAtlas.spriteatlasv2";
        EditorSettings.spritePackerMode=SpritePackerMode.SpriteAtlasV2;
        var asset=new SpriteAtlasAsset();
        asset.Add(new[]{AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/CG2Week4/Art")});
        SpriteAtlasAsset.Save(asset,path);AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        var importer=(SpriteAtlasImporter)AssetImporter.GetAtPath(path);
        importer.packingSettings=new SpriteAtlasPackingSettings{enableRotation=false,enableTightPacking=false,padding=4};
        importer.textureSettings=new SpriteAtlasTextureSettings{readable=false,generateMipMaps=false,sRGB=true,filterMode=FilterMode.Point};
        importer.SetPlatformSettings(new TextureImporterPlatformSettings{name="DefaultTexturePlatform",maxTextureSize=2048,textureCompression=TextureImporterCompression.Uncompressed});
        importer.includeInBuild=true;importer.SaveAndReimport();
        SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget);
        Selection.activeObject=AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);
    }
}
