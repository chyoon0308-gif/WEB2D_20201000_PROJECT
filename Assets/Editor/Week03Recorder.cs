using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Records real rendered Play Mode frames without adding an in-game overlay.
// The course DrawCallLab source is kept unchanged.
[InitializeOnLoad]
public static class Week03Recorder
{
    static int lastFrame = -1, samples;
    static double seconds, draws, passes;
    static bool recorded, armed;
    [MenuItem("Week03/Record next Play")]
    static void Arm() { armed = true; Debug.Log("[Week03] Next Play measurement armed (3s warmup, 5s sampled frames)."); }
    static Week03Recorder()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !armed) return;
            lastFrame = -1; samples = 0; seconds = draws = passes = 0; recorded = false;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
        };
        EditorApplication.update += Sample;
    }

    static object Field(Component c, string name) =>
        c.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(c);

    static void Sample()
    {
        if (!armed || !EditorApplication.isPlaying || EditorApplication.isPaused || recorded ||
            Time.timeSinceLevelLoad < 3f || Time.frameCount == lastFrame) return;
        lastFrame = Time.frameCount;
        samples++;
        seconds += Time.unscaledDeltaTime;
        draws += UnityStats.drawCalls;
        passes += UnityStats.setPassCalls;
        if (seconds < 5) return;
        recorded = true; armed = false;
        var all = UnityEngine.Object.FindObjectsByType<SpriteRenderer>();
        var textures = all.Where(s => s.sprite != null).Select(s => s.sprite.texture).Distinct().ToArray();
        long bytes = textures.Sum(t => (long)t.width * t.height * 4);
        var lab = UnityEngine.Object.FindObjectsByType<MonoBehaviour>()
            .FirstOrDefault(c => c.GetType().Name == "DrawCallLab");
        var rp = GraphicsSettings.currentRenderPipeline;
        var srp = rp.GetType().GetProperty("useSRPBatcher")?.GetValue(rp);
        string condition = lab == null ? "week02-game" :
            $"count={Field(lab,"count")};mode={Field(lab,"mode")};variants={Field(lab,"materialVariants")}";
        var cam = Camera.main;
        string line = string.Join(",", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
            condition, srp, all.Length, textures.Length, bytes / 1024,
            (draws / samples).ToString("F2", CultureInfo.InvariantCulture),
            (passes / samples).ToString("F2", CultureInfo.InvariantCulture),
            (samples / seconds).ToString("F2", CultureInfo.InvariantCulture),
            samples, $"{cam.pixelWidth}x{cam.pixelHeight}");
        Directory.CreateDirectory("docs/week03");
        const string path = "docs/week03/measurements.csv";
        if (!File.Exists(path))
            File.WriteAllText(path, "timestamp,condition,srp,renderers,textures,estimated_rgba_kib,mean_draw_calls,mean_setpass,fps,sampled_frames,resolution\n");
        File.AppendAllText(path, line + "\n");
        Debug.Log("[Week03 measured] " + line);
    }
}
