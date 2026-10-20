using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.U2D;
using UnityEditor.U2D;
public static class Week03Setup {
 static void Set(int count,int mode,bool srp,bool variants) {
  if(EditorApplication.isPlaying) return;
  var lab=Object.FindAnyObjectByType<DrawCallLab>();
  if(!lab) { Debug.LogWarning("Open Assets/DrawCallLab/DrawCallLab.unity first."); return; }
  var s=new SerializedObject(lab);
  s.FindProperty("count").intValue=count; s.FindProperty("mode").enumValueIndex=mode;
  s.FindProperty("srpBatcher").boolValue=srp; s.FindProperty("materialVariants").boolValue=variants;
  s.FindProperty("dynamicBatching").boolValue=false; s.FindProperty("forceInterleave").boolValue=false;
  s.ApplyModifiedProperties(); EditorSceneManager.SaveScene(lab.gameObject.scene); Selection.activeGameObject=lab.gameObject;
 }
 [MenuItem("Week03/0 Single 50 OFF")] static void Zero()=>Set(50,0,false,false);
 [MenuItem("Week03/1 Single 50 ON")] static void A()=>Set(50,0,true,false);
 [MenuItem("Week03/2 Random 50 OFF")] static void B()=>Set(50,1,false,false);
 [MenuItem("Week03/3 Random 50 ON")] static void C()=>Set(50,1,true,false);
 [MenuItem("Week03/4 Random 5000 ON Variants")] static void D()=>Set(5000,1,true,true);
 [MenuItem("Week03/5 Random 5000 OFF Variants")] static void E()=>Set(5000,1,false,true);
 [MenuItem("Week03/6 Create MainAtlas")] static void Atlas(){
  if(EditorApplication.isPlaying) return;
  EditorSettings.spritePackerMode=SpritePackerMode.SpriteAtlasV2;
  const string path="Assets/Sprites/MainAtlas.spriteatlasv2";
  var asset=new SpriteAtlasAsset();
  asset.Add(new[]{AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/Sprites")});
  SpriteAtlasAsset.Save(asset,path);
  AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
  var importer=(SpriteAtlasImporter)AssetImporter.GetAtPath(path);
  importer.packingSettings=new SpriteAtlasPackingSettings{enableRotation=false,enableTightPacking=false,padding=4};
  importer.textureSettings=new SpriteAtlasTextureSettings{readable=false,generateMipMaps=false,sRGB=true,filterMode=FilterMode.Point};
  importer.SetPlatformSettings(new TextureImporterPlatformSettings{name="DefaultTexturePlatform",maxTextureSize=2048,textureCompression=TextureImporterCompression.Uncompressed});
  importer.includeInBuild=true; importer.SaveAndReimport();
  SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget);
  Selection.activeObject=AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);
 }

 [MenuItem("Week03/7 Atlas OFF")] static void Off(){EditorSettings.spritePackerMode=SpritePackerMode.Disabled;AssetDatabase.Refresh();}
 [MenuItem("Week03/8 Atlas ON")] static void On(){EditorSettings.spritePackerMode=SpritePackerMode.SpriteAtlasV2;SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget);AssetDatabase.Refresh();}
}
