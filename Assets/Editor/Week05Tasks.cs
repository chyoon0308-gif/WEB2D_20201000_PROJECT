using System;
using System.IO;
using System.Linq;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

[InitializeOnLoad]
public static class Week05Tasks
{
    static string label;
    static double next, elapsed;
    static int frames, lastFrame;
    static Week05Tasks()
    {
        EditorApplication.playModeStateChanged += s => {
            if(s==PlayModeStateChange.EnteredPlayMode) { next=.5; elapsed=0; frames=0; lastFrame=-1; }
            if(s==PlayModeStateChange.ExitingPlayMode) label=null;
        };
        RenderPipelineManager.endFrameRendering += Sample;
    }
    [MenuItem("Week05/Prepare camera handover")]
    static void Handover() {
        if(EditorApplication.isPlaying) return;
        foreach(var b in Camera.main.GetComponents<Behaviour>())
            if(b is CameraFollow || b is Week04CameraBounds) {
                Undo.RecordObject(b,"Cinemachine handover"); b.enabled=false; EditorUtility.SetDirty(b);
            }
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Week05] All legacy follow and week4 bounds disabled; Cinemachine owns camera.");
    }
    [MenuItem("Week05/Toggle Confiner in Play")]
    static void Confiner() {
        if(!EditorApplication.isPlaying) return;
        var rig=GameObject.Find("CG2 CameraRig").GetComponent("CG2CameraRig");
        var s=new SerializedObject(rig);var p=s.FindProperty("confiner");p.boolValue=!p.boolValue;
        s.ApplyModifiedProperties();rig.SendMessage("Apply");
        Debug.Log("[Week05 Confiner] enabled="+p.boolValue);
    }
    [MenuItem("Week05/Record baseline 1")] static void B1()=>Arm("baseline-1");
    [MenuItem("Week05/Record baseline 2")] static void B2()=>Arm("baseline-2");
    [MenuItem("Week05/Record AI 1")] static void A1()=>Arm("ai-1");
    [MenuItem("Week05/Record AI 2")] static void A2()=>Arm("ai-2");
    static void Arm(string name) {
        if(EditorApplication.isPlaying) return;
        label=name;Debug.Log("[Week05] Armed 0.5s samples through 11s: "+label);
    }
    static void Sample(ScriptableRenderContext context, Camera[] cameras) {
        if(label==null || !EditorApplication.isPlaying || Time.frameCount==lastFrame) return;
        lastFrame=Time.frameCount; frames++; elapsed+=Time.unscaledDeltaTime;
        if(Time.timeSinceLevelLoad<next) return;
        var level=UnityEngine.Object.FindAnyObjectByType<LevelUpPanel>();
        if(level && level.IsOpen) { Debug.LogWarning("[Week05] Popup opened; end combat samples.");label=null;return; }
        Directory.CreateDirectory("docs/week05");
        string path="docs/week05/editor-samples.csv";
        if(!File.Exists(path)) File.WriteAllText(path,"run,game_seconds,drawcalls,setpass,tris,verts,fps,frames,frame_seconds,resolution\n");
        var c=CultureInfo.InvariantCulture;
        File.AppendAllText(path,string.Join(",",label,Time.timeSinceLevelLoad.ToString("F3",c),
            UnityStats.drawCalls,UnityStats.setPassCalls,UnityStats.triangles,UnityStats.vertices,
            (frames/elapsed).ToString("F2",c),frames,elapsed.ToString("F5",c),$"{Screen.width}x{Screen.height}")+"\n");
        frames=0;elapsed=0;next+=.5;
        if(next>11.01) {Debug.Log("[Week05 measured] Finished "+label);label=null;}
    }
    [MenuItem("Week05/Log UI state")]
    static void LogUI() {
        var g=GameManager.Instance;var l=UnityEngine.Object.FindAnyObjectByType<LevelUpPanel>();
        Debug.Log($"[Week05 UI] timeScale={Time.timeScale} score={g?.Score} level={g?.Level} levelPopup={l?.IsOpen} pause={CG2Pause.IsPaused} draws={UnityStats.drawCalls} passes={UnityStats.setPassCalls} tris={UnityStats.triangles}");
    }
    [MenuItem("Week05/Test award two levels (Play only)")]
    static void Award() {
        if(EditorApplication.isPlaying) { Debug.Log("[Week05 UI TEST] Injecting 90 XP to test two queued level events.");GameManager.Instance.AddExp(90); }
    }
    [MenuItem("Week05/Build baseline Web")]
    static void BuildBaseline()=>Build("baseline");
    [MenuItem("Week05/Build AI Web")]
    static void BuildAI()=>Build("ai");
    static void Build(string variant) {
        if(EditorApplication.isPlaying) return;
        EditorSceneManager.SaveOpenScenes();
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
        Directory.CreateDirectory("Builds/week05/"+variant);
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{"Assets/StarterProject/Scenes/SampleScene.unity"},
            locationPathName="Builds/week05/"+variant,
            target=BuildTarget.WebGL,options=BuildOptions.Development
        });
        Directory.CreateDirectory("docs/week05");
        File.WriteAllText("docs/week05/build-"+variant+".txt",
            $"result={report.summary.result}\ntime={report.summary.totalTime}\nerrors={report.summary.totalErrors}\nwarnings={report.summary.totalWarnings}\nbytes={report.summary.totalSize}\n");
        Debug.Log("[Week05 Web] "+variant+" "+report.summary.result);
    }
}
