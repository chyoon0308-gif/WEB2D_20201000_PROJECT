using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.Build.Reporting;
public static class CourseSetup
{
 public static void Setup()
 {
  PlayerSettings.productName="WEB2D_20201000_PROJECT";
  PlayerSettings.companyName="CG2";
  EditorSettings.serializationMode=SerializationMode.ForceText;
  foreach(var p in Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories)) AssetDatabase.ImportPackage(p,false);
  EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
  StarterSceneBuilder.AddTags(); StarterSceneBuilder.CreateSprites(); StarterSceneBuilder.BuildScene();
  Directory.CreateDirectory("Assets/StarterProject/Scenes");
  EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),"Assets/StarterProject/Scenes/SampleScene.unity");
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/StarterProject/Scenes/SampleScene.unity",true)};
  AssetDatabase.SaveAssets();
  Debug.Log("COURSE_SETUP_COMPLETE");
 }
 public static void BuildWeb()
 {
  PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
  PlayerSettings.defaultWebScreenWidth=1280; PlayerSettings.defaultWebScreenHeight=720;
  Directory.CreateDirectory("Builds/Web");
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/StarterProject/Scenes/SampleScene.unity"}, locationPathName="Builds/Web",target=BuildTarget.WebGL,options=BuildOptions.Development});
  Debug.Log("COURSE_BUILD_RESULT "+report.summary.result+" seconds="+report.summary.totalTime.TotalSeconds);
  if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Web build failed");
 }
}
