using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// 기말보고서 (12주차 PDF 35~36쪽) — Web 빌드에서 세 조건 측정.
///   조건 — Ⓐ 최종(모두 켬) · Ⓑ 에디터 비용이 가장 큰 것(그림자 조명, 8주차 #6) 끔 · Ⓒ 두 번째(노멀 맵, 7주차 #3-2)까지 끔
///          = 씬의 점 조명 4개(Torch · Street Lamp 1 · 2 · Player Lantern) Inspector의 Shadows · Normal Maps 값만 바꾼다
///   측정 — Development Build + Autoconnect Profiler로 Build And Run 한 Web 플레이어가 Profiler에 붙은 상태에서
///          30초 동안 들어온 프레임을 읽어 평균 프레임 ms · FPS · 가장 느린 프레임 ms · 그 프레임 GC Alloc을 적는다
///          (Profiler → CPU Usage 그래프 · Hierarchy에서 보는 값과 같은 데이터)
/// </summary>
[InitializeOnLoad]
public static class FinalReportLab
{
    const string MENU = "CG2 Lab/기말보고서/";
    const string OUT = "final-report/measurements/";
    const double SECONDS = 30.0, WARMUP = 3.0;
    const string ARM = "CG2FinalReport.Armed";
    static FinalReportLab() { EditorApplication.update += Watch; }

    [MenuItem(MENU + "측정 대기 — Web 플레이어가 붙으면 30초 자동 측정", priority = 19)]
    static void Arm()
    {
        SessionState.SetBool(ARM, true);
        EditorWindow.GetWindow<ProfilerWindow>();
        ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true;
        Debug.Log($"[기말] 측정 대기 — 조건 {Label(Current())} · Build And Run 후 플레이어가 붙으면 자동으로 30초 잰다");
    }

    static int _lastSeen = -1; static double _lastChange; static bool _gap;
    static void Watch()
    {
        if (_running || !SessionState.GetBool(ARM, false)) { _lastSeen = -1; _gap = false; return; }
        if (!ProfilerDriver.enabled) ProfilerDriver.enabled = true;
        string id = ProfilerDriver.GetConnectionIdentifier(ProfilerDriver.connectedProfiler) ?? "";
        bool player = !(id.Contains("Editor") || id.Contains("Mode") || id.Length == 0);
        int last = ProfilerDriver.lastFrameIndex; double now = EditorApplication.timeSinceStartup;
        if (last != _lastSeen) { _lastSeen = last; _lastChange = now; if (_gap && player) { SessionState.SetBool(ARM, false); _gap = false; Measure(); } return; }
        if (!_gap && (!player || now - _lastChange > 1.5)) { _gap = true; Debug.Log("[기말] 이전 플레이어가 끊겼다 — 새로 붙으면 측정 시작"); }
    }

    // ───────────────────────────────────────────── 조건 바꾸기

    [MenuItem(MENU + "조건 Ⓐ 최종 — 모두 켬", priority = 1)] static void CondA() => Apply(true, true, "Ⓐ");
    [MenuItem(MENU + "조건 Ⓑ 그림자 끔", priority = 2)] static void CondB() => Apply(false, true, "Ⓑ");
    [MenuItem(MENU + "조건 Ⓒ 그림자 + 노멀 맵 끔", priority = 3)] static void CondC() => Apply(false, false, "Ⓒ");

    static IEnumerable<Light2D> PointLights() =>
        Object.FindObjectsByType<Light2D>(FindObjectsInactive.Include, FindObjectsSortMode.None)
              .Where(l => l.lightType != Light2D.LightType.Global).OrderBy(l => l.name);

    static void Apply(bool shadows, bool normals, string label)
    {
        var sb = new StringBuilder($"[기말] 조건 {label} 적용 — Shadows {(shadows ? "켬" : "끔")} · Normal Maps {(normals ? "Accurate" : "Disabled")}\n");
        foreach (var l in PointLights())
        {
            var so = new SerializedObject(l);
            so.FindProperty("m_ShadowsEnabled").boolValue = shadows;
            so.FindProperty("m_NormalMapQuality").intValue = normals ? 1 : 2;   // 0 Fast · 1 Accurate · 2 Disabled
            so.ApplyModifiedProperties();
            sb.AppendLine($"  {l.name}: Shadows {(so.FindProperty("m_ShadowsEnabled").boolValue ? "✓" : "—")} · Normal Maps {(NormalMap(l))}");
        }
        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log(sb.ToString().TrimEnd());
    }

    static string NormalMap(Light2D l) => new SerializedObject(l).FindProperty("m_NormalMapQuality").intValue switch { 0 => "Fast", 1 => "Accurate", _ => "Disabled" };

    static string Current()
    {
        var ls = PointLights().ToList();
        bool sh = ls.All(l => new SerializedObject(l).FindProperty("m_ShadowsEnabled").boolValue);
        bool nm = ls.All(l => NormalMap(l) == "Accurate");
        bool noSh = ls.All(l => !new SerializedObject(l).FindProperty("m_ShadowsEnabled").boolValue);
        bool noNm = ls.All(l => NormalMap(l) == "Disabled");
        if (sh && nm) return "A"; if (noSh && nm) return "B"; if (noSh && noNm) return "C"; return "X";
    }

    // ───────────────────────────────────────────── 측정 (연결된 Web 플레이어 · 30초)

    static bool _running;

    [MenuItem(MENU + "측정 — 연결된 Web 플레이어 30초", priority = 20)]
    static void Measure()
    {
        if (_running) { Debug.LogWarning("[기말] 측정이 이미 진행 중이다"); return; }
        string cond = Current();
        string target = ProfilerDriver.GetConnectionIdentifier(ProfilerDriver.connectedProfiler);
        Directory.CreateDirectory(OUT);
        int run = 1; while (File.Exists($"{OUT}{cond}-{run}.txt")) run++;
        string name = $"{cond}-{run}";

        var pw = EditorWindow.GetWindow<ProfilerWindow>();
        ProfilerDriver.profileEditor = false;
        ProfilerDriver.ClearAllFrames();
        ProfilerDriver.enabled = true;
        pw.Repaint();

        int next = -1, frames = 0, hits = 0, slowFrame = -1;
        ulong bootNs = 0, spikeEndNs = 0, firstNs = 0, lastNs = 0, prevNs = 0; var csv = new StringBuilder("frame,start_s,cpu_ms,gc_bytes\n");
        double msSum = 0, msMax = 0, gcSum = 0, gcSlow = 0, gcMax = 0, intervalSum = 0; int intervals = 0;
        var msList = new List<double>();
        double started = EditorApplication.timeSinceStartup;
        bool done = false;

        void Drain()
        {
            int last = ProfilerDriver.lastFrameIndex;
            if (ProfilerDriver.firstFrameIndex < 0) return;
            if (next < 0 || next < ProfilerDriver.firstFrameIndex) next = ProfilerDriver.firstFrameIndex;
            for (; next <= last - 1 && !done; next++)
            {
                using var view = ProfilerDriver.GetHierarchyFrameDataView(next, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnGcMemory, false);
                if (view == null || !view.valid) continue;
                ulong ns = view.frameStartTimeNs;
                if (prevNs != 0 && ns < prevNs)   // 시계가 되돌아갔다 = 새로고침으로 새 플레이어가 붙었다 → 처음부터 다시 잰다
                {
                    bootNs = spikeEndNs = firstNs = lastNs = prevNs = 0; frames = hits = intervals = 0; slowFrame = -1;
                    msSum = msMax = gcSum = gcSlow = gcMax = intervalSum = 0; msList.Clear(); csv.Clear(); csv.AppendLine("frame,start_s,cpu_ms,gc_bytes");
                    Debug.Log($"[기말] {name} — 새 플레이어로 바뀌어 처음부터 다시 잰다");
                }
                if (bootNs == 0) bootNs = ns;
                if (firstNs == 0) prevNs = ns;
                if (firstNs == 0)   // 로딩 · 씬 시작 구간은 뺀다: 첫 프레임 3초 뒤, 그리고 100 ms 넘는 로딩 프레임이 끝나고 3초 뒤부터
                {
                    if (view.frameTimeMs > 100) spikeEndNs = ns + (ulong)(view.frameTimeMs * 1e6);
                    if ((ns - bootNs) / 1e9 < WARMUP || (spikeEndNs > 0 && ns < spikeEndNs + (ulong)(WARMUP * 1e9))) continue;
                }
                if (firstNs == 0) firstNs = ns;
                if ((ns - firstNs) / 1e9 >= SECONDS) { done = true; break; }
                double ms = view.frameTimeMs;
                var kids = new List<int>(); view.GetItemChildren(view.GetRootItemID(), kids);
                double gc = 0; foreach (var k in kids) gc += view.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnGcMemory);
                hits += CountCalls(view, "CG2 Hit FX");
                frames++; msSum += ms; gcSum += gc; msList.Add(ms); csv.AppendLine($"{next},{(ns - firstNs) / 1e9:0.000},{ms:0.000},{gc:0}");
                if (gc > gcMax) gcMax = gc;
                if (ms > msMax) { msMax = ms; gcSlow = gc; slowFrame = next; }
                if (prevNs != 0) { intervalSum += (ns - prevNs) / 1e6; intervals++; }
                prevNs = ns; lastNs = ns;
            }
        }
        void Tick()
        {
            Drain();
            double waited = EditorApplication.timeSinceStartup - started;
            if (!done && frames == 0 && waited > 150) { Finish(false); return; }
            if (done || (frames > 0 && waited > SECONDS + 200)) Finish(true);
        }
        void Finish(bool ok)
        {
            EditorApplication.update -= Tick; _running = false;
            ProfilerDriver.enabled = false;
            if (!ok || frames == 0) { Debug.LogWarning($"[기말] {name} — 프레임이 들어오지 않았다. Profiler 대상이 Web 플레이어인지 확인 (지금: {target})"); return; }
            if (slowFrame >= ProfilerDriver.firstFrameIndex) pw.selectedFrameIndex = slowFrame;
            pw.Repaint();
            msList.Sort();
            double avg = msSum / frames, p95 = msList[(int)(msList.Count * 0.95)];
            double realFps = intervals > 0 ? 1000.0 / (intervalSum / intervals) : 0;
            var sb = new StringBuilder();
            sb.AppendLine($"[기말] {name} — 조건 {Label(cond)} · Web 플레이어(Development Build · Autoconnect Profiler) · {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Profiler 대상: {target} · 로딩이 끝나고 {WARMUP:0}초 뒤부터 · 받은 프레임 {frames}개 · 구간 {(lastNs - firstNs) / 1e9:0.0}초");
            sb.AppendLine("| 지표 | 값 |\n|---|---|");
            sb.AppendLine($"| 평균 프레임 (CPU) | {avg:0.00} ms · {1000 / avg:0} FPS |");
            sb.AppendLine($"| 화면 갱신 간격 평균 | {intervalSum / System.Math.Max(1, intervals):0.00} ms · {realFps:0.0} FPS |");
            sb.AppendLine($"| 가장 느린 프레임 | {msMax:0.00} ms (95% 지점 {p95:0.00} ms) |");
            sb.AppendLine($"| 그 프레임 GC Alloc | {gcSlow / 1024:0.00} KB |");
            sb.AppendLine($"| GC Alloc 평균 · 최대 | {gcSum / frames / 1024:0.00} · {gcMax / 1024:0.00} KB/프레임 |");
            sb.AppendLine($"| 명중(CG2 Hit FX) | {hits}번 |");
            File.WriteAllText($"{OUT}{name}.txt", sb.ToString()); File.WriteAllText($"{OUT}{name}-frames.csv", csv.ToString());
            ProfilerDriver.SaveProfile($"ProfilerCaptures/final-{name}.data");
            Debug.Log(sb.ToString().TrimEnd());
            if (run == 1) { SessionState.SetBool(ARM, true); Debug.Log($"[기말] {cond}-2 측정 대기 — 브라우저를 새로고침하면 다시 30초 잰다"); }
        }

        _running = true;
        EditorApplication.update += Tick;
        Debug.Log($"[기말] {name} 측정 시작 — 조건 {Label(cond)} · Profiler 대상 {target} · 30초 동안 플레이 (폭발이 겹치는 구간 포함)");
    }

    static string Label(string c) => c switch { "A" => "Ⓐ 최종", "B" => "Ⓑ 그림자 끔", "C" => "Ⓒ 그림자 + 노멀 맵 끔", _ => "? (조건이 섞여 있다)" };

    static int CountCalls(HierarchyFrameDataView view, string marker)
    {
        int calls = 0; var stack = new Stack<int>(); stack.Push(view.GetRootItemID()); var tmp = new List<int>();
        while (stack.Count > 0)
        {
            int id = stack.Pop();
            if (view.GetItemName(id) == marker) { calls += (int)view.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnCalls); continue; }
            tmp.Clear(); view.GetItemChildren(id, tmp); foreach (var t in tmp) stack.Push(t);
        }
        return calls;
    }

    // ───────────────────────────────────────────── 크기 · 첫 화면용 빌드 (Development Build 끔)

    [MenuItem(MENU + "Development Build 끈 빌드 3개 (Ⓐ · Ⓑ · Ⓒ) — 크기 · 첫 화면용", priority = 40)]
    static void ReleaseBuilds()
    {
        var sb = new StringBuilder("[기말] Development Build 끈 빌드 (크기 · 첫 화면용)\n| 조건 | 결과 | 빌드 폴더 크기 |\n|---|---|---|\n");
        foreach (var (c, shadows, normals) in new[] { ("A", true, true), ("B", false, true), ("C", false, false) })
        {
            Apply(shadows, normals, c == "A" ? "Ⓐ" : c == "B" ? "Ⓑ" : "Ⓒ");
            string dir = $"BuildWebRelease{c}";
            var opt = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(e => e.enabled).Select(e => e.path).ToArray(),
                locationPathName = dir, target = BuildTarget.WebGL, targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None   // Development Build · Autoconnect Profiler 끔
            };
            var rep = BuildPipeline.BuildPlayer(opt);
            long bytes = Directory.Exists(dir) ? new DirectoryInfo(dir).GetFiles("*", SearchOption.AllDirectories).Sum(f => f.Length) : 0;
            sb.AppendLine($"| {Label(c)} | {rep.summary.result} · {rep.summary.totalTime.TotalSeconds:0}초 · Development {((rep.summary.options & BuildOptions.Development) != 0 ? "켬" : "끔")} | {bytes / 1048576.0:0.00} MB |");
        }
        Apply(true, true, "Ⓐ");   // 최종으로 되돌린다
        Directory.CreateDirectory(OUT);
        File.WriteAllText($"{OUT}release-builds.txt", sb.ToString());
        Debug.Log(sb.ToString().TrimEnd());
    }
}
