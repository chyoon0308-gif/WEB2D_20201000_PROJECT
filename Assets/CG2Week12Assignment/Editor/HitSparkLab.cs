using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEngine;
using C = Week12Common;

/// <summary>
/// 12주차 과제 — 전투 이펙트 1종: 피격 불꽃 FX_HitSpark (총알이 적에 맞은 자리에서 튀는 불똥).
///   만든 것 — 수업 3-1의 FX_Explosion을 복제해 Inspector 값만 바꿨다 (README의 표) · Projectile.cs가 명중할 때 Instantiate
///   이 파일은 기록용 도구 두 개뿐이다 (이펙트를 만들지 않는다)
///     A. 캡처 — 같은 시드로 Simulate해 시간별 모습을 그림으로 남긴다 (수업 측정 #3과 같은 방식)
///     B. 측정 — Play 중 Profiler 기록에서 'CG2 Hit FX'를 모은다 (수업 측정 #6과 같은 방식)
/// </summary>
public static class HitSparkLab
{
    const string MENU = "CG2 Lab/12주차 과제/";
    const string SPARK = C.ROOT + "/Prefabs/FX_HitSpark.prefab";
    const string MARK = "CG2 Hit FX";
    const string OUT = "week12/assignment/screenshots/";

    // ───────────────────────────────────────────── A. 캡처 (Play를 멈춘 상태)

    [MenuItem(MENU + "A. 캡처 — 피격 불꽃 시간별 · 수업 폭발과 크기 비교 (Simulate)", priority = 1)]
    static void Capture()
    {
        if (C.Busy("과제 캡처")) return;
        var spark = AssetDatabase.LoadAssetAtPath<GameObject>(SPARK);
        var boom = AssetDatabase.LoadAssetAtPath<GameObject>(C.EXPLOSION);
        if (spark == null || boom == null) { Debug.LogWarning("[과제] FX_HitSpark · FX_Explosion 프리팹이 필요하다"); return; }

        // ① 피격 불꽃만 — 총알이 → 방향으로 날아와 맞았을 때 (Projectile이 주는 회전 180°)
        var inst = Place(spark, 180f);
        var root = inst.GetComponent<ParticleSystem>();
        var flash = inst.transform.Find("Flash").GetComponent<ParticleSystem>();
        var debris = inst.transform.Find("Debris").GetComponent<ParticleSystem>();
        float[] ts = { 0.02f, 0.06f, 0.12f, 0.2f, 0.3f, 0.4f };
        var cam = C.Cam(C.STAGE, 1.0f);
        var shots = new List<Texture2D>();
        var sb = new StringBuilder("[과제] 피격 불꽃 FX_HitSpark — 같은 시드 · Simulate · 측정 무대(검은 배경) · 화면 2 × 2유닛 · 총알이 → 방향으로 맞았을 때\n");
        sb.AppendLine("| 시간 | " + string.Join(" | ", ts.Select(t => $"{t}초")) + " |");
        sb.AppendLine("|---|" + string.Concat(ts.Select(_ => "---|")));
        var nf = new List<int>(); var nd = new List<int>(); var cx = new List<string>();
        foreach (var t in ts)
        {
            root.Simulate(t, true, true, true);
            nf.Add(flash.particleCount); nd.Add(debris.particleCount);
            // 불똥이 퍼진 쪽: 파티클 x 평균 (− = 왼쪽 = 총알이 온 쪽)
            var buf = new ParticleSystem.Particle[debris.particleCount]; int n = debris.GetParticles(buf);
            cx.Add(n == 0 ? "—" : $"{buf.Take(n).Average(p => p.position.x - C.STAGE.x):+0.00;-0.00}");
            shots.Add(C.Shoot(cam, 160, 160));
        }
        Object.DestroyImmediate(cam.gameObject);
        sb.AppendLine("| Flash 섬광 파티클 | " + string.Join(" | ", nf) + " |");
        sb.AppendLine("| Debris 불똥 파티클 | " + string.Join(" | ", nd) + " |");
        sb.AppendLine("| 불똥 x 평균 (유닛, − = 총알이 온 쪽) | " + string.Join(" | ", cx) + " |");
        Save(C.Strip(shots.ToArray()), OUT + "a-1-hitspark-time.png", shots);
        Object.DestroyImmediate(inst);

        // ② 같은 화면 크기(7 × 7유닛)에서 수업 폭발과 나란히 — 0.1초
        var big = C.Cam(C.STAGE, 3.5f);
        var pair = new List<Texture2D>();
        int nBoom = 0, nSpark = 0;
        foreach (var (prefab, rot) in new[] { (boom, 0f), (spark, 180f) })
        {
            var g = Place(prefab, rot);
            var r = g.GetComponent<ParticleSystem>();
            r.Simulate(0.1f, true, true, true);
            int cnt = g.GetComponentsInChildren<ParticleSystem>().Sum(p => p.particleCount);
            if (prefab == boom) nBoom = cnt; else nSpark = cnt;
            pair.Add(C.Shoot(big, 220, 220));
            Object.DestroyImmediate(g);
        }
        Object.DestroyImmediate(big.gameObject);
        Save(C.Strip(pair.ToArray()), OUT + "a-2-explosion-vs-hitspark.png", pair);
        sb.AppendLine($"| 0.1초 파티클 수 (같은 7 × 7유닛 화면) | FX_Explosion {nBoom} · FX_HitSpark {nSpark} |");
        sb.Append($"        그림: {OUT}a-1-hitspark-time.png ({string.Join(" · ", ts.Select(t => t + "초"))}) · {OUT}a-2-explosion-vs-hitspark.png (왼쪽 수업 폭발 · 오른쪽 피격 불꽃)");
        Debug.Log(sb.ToString());
    }

    static GameObject Place(GameObject prefab, float rotZ)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        g.hideFlags = HideFlags.DontSave;
        g.transform.SetPositionAndRotation(C.STAGE, Quaternion.Euler(0, 0, rotZ));
        foreach (var ps in g.GetComponentsInChildren<ParticleSystem>(true))
        { ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); ps.useAutoRandomSeed = false; ps.randomSeed = 7; }
        return g;
    }

    static void Save(Texture2D strip, string path, List<Texture2D> parts)
    {
        C.SavePng(strip, path);
        foreach (var t in parts) Object.DestroyImmediate(t);
        Object.DestroyImmediate(strip);
    }

    // ───────────────────────────────────────────── B. 측정 (Play 중 · Profiler)

    const float SECONDS = 20f;
    static bool _running;

    [MenuItem(MENU + "B. 측정 — 피격 불꽃을 내는 비용 (Play 중 · Profiler 20초)", priority = 2)]
    static void Measure()
    {
        if (!EditorApplication.isPlaying || _running || (GameManager.Instance != null && GameManager.Instance.IsGameOver))
        { EditorUtility.DisplayDialog("과제 측정", _running ? "측정이 이미 진행 중입니다." : "Play 직후에 실행하세요(게임 오버 상태가 아니어야 한다).", "확인"); return; }
        var guard = GameObject.FindWithTag("Player")?.GetComponent<Health>();
        bool prevDriver = ProfilerDriver.enabled, prevProf = UnityEngine.Profiling.Profiler.enabled;
        int next = -1, frames = 0, hitFrames = 0, calls = 0, maxCalls = 0, lastHit = -1, maxLive = 0, maxParts = 0, made = 0;
        double gc = 0, ms = 0, msMax = 0, loopMs = 0, loopMsMax = 0, loopGc = 0, dtSum = 0, dtMax = 0, lifeSum = 0; int lifeN = 0;
        float t0 = -1, tEnd = -1;
        var born = new Dictionary<ParticleSystem, float>(); var seen = new HashSet<ParticleSystem>(); var kids = new List<ParticleSystem>(4);

        void Drain()
        {
            int last = ProfilerDriver.lastFrameIndex;
            if (next < 0) { if (ProfilerDriver.firstFrameIndex < 0) return; next = ProfilerDriver.firstFrameIndex; }   // 시작 때 버퍼를 비웠다 → 첫 프레임부터
            if (next < ProfilerDriver.firstFrameIndex) next = ProfilerDriver.firstFrameIndex;   // 버퍼가 넘쳐 밀려난 프레임은 건너뛴다
            for (; next <= last - 1; next++)
            {
                if (!ReadFrame(next, out var lg, out var lm, out var c, out var g, out var m)) continue;
                frames++; loopGc += lg; loopMs += lm; if (lm > loopMsMax) loopMsMax = lm;
                if (c > 0) { hitFrames++; calls += c; gc += g; ms += m; if (m > msMax) msMax = m; if (c > maxCalls) maxCalls = c; lastHit = next; }
            }
        }
        void Count()   // 지금 살아 있는 불꽃 오브젝트 · 파티클 · 각 불꽃이 사라지기까지의 시간
        {
            seen.Clear(); int parts = 0;
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude))
            {
                if (ps.transform.parent != null || !ps.name.StartsWith("FX_HitSpark")) continue;
                seen.Add(ps);
                if (!born.ContainsKey(ps)) { born[ps] = Time.time; made++; }
                ps.GetComponentsInChildren(kids); foreach (var k in kids) parts += k.particleCount;
            }
            foreach (var id in born.Keys.Where(id => !seen.Contains(id)).ToList()) { lifeSum += Time.time - born[id]; lifeN++; born.Remove(id); }
            if (seen.Count > maxLive) maxLive = seen.Count; if (parts > maxParts) maxParts = parts;
        }
        void StopRecording()   // Tick은 1초 더 돈다 — 마지막 불꽃이 사라지는지 보고 결과를 낸다
        {
            UnityEngine.Profiling.Profiler.enabled = prevProf;
            // 기록을 멈춰 명중 프레임이 밀려나지 않게 하고, 마지막 명중 프레임을 골라 둔다 → Hierarchy에서 'CG2 Hit FX' 검색만 하면 된다
            var pw = EditorWindow.GetWindow<ProfilerWindow>();
            typeof(ProfilerWindow).GetMethod("SetRecordingEnabled", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(pw, new object[] { false });
            ProfilerDriver.enabled = false;
            if (lastHit >= 0) pw.selectedFrameIndex = lastHit;
            pw.Repaint();
        }
        void Tick()
        {
            if (!EditorApplication.isPlaying) { EditorApplication.update -= Tick; _running = false; ProfilerDriver.enabled = prevDriver; Debug.LogWarning("[과제] Play가 끝나 측정을 중단했다"); return; }
            if (guard) guard.Heal(9999);
            // 적을 잡으면 레벨업 창이 게임을 멈춘다(timeScale 0) — 측정 동안만 시간을 흐르게 한다 (수업 측정 #4 · #6과 같다)
            if (Time.timeScale == 0 && !(GameManager.Instance != null && GameManager.Instance.IsGameOver)) Time.timeScale = 1;
            if (t0 < 0) { t0 = Time.time; return; }
            double dt = Time.unscaledDeltaTime;
            if (tEnd < 0) { dtSum += dt; if (dt > dtMax) dtMax = dt; }
            if (tEnd < 0) Drain(); Count();
            if (tEnd < 0 && Time.time - t0 >= SECONDS) { tEnd = Time.time; StopRecording(); }
            // 기록이 끝난 뒤 1초 더 — 마지막 불꽃이 Stop Action으로 사라졌는지 본다
            if (tEnd >= 0 && Time.time - tEnd >= 1f) { EditorApplication.update -= Tick; _running = false; Report(); }
        }
        void Report()
        {
            int left = born.Count;
            var sb = new StringBuilder($"[과제] 피격 불꽃 FX_HitSpark을 내는 비용 — 에디터 Play {SECONDS:0}초 · 무기 그대로(실제 명중) · 플레이어 무적 · Profiler 기록(PlayerLoop)\n");
            sb.AppendLine($"① 불꽃을 내는 구간 '{MARK}' (Profiler → CPU Usage → Hierarchy에서 같은 이름)");
            sb.AppendLine("| 항목 | 값 |\n|---|---|");
            sb.AppendLine($"| 명중 = 불꽃을 낸 횟수 | {calls}번 ({hitFrames}프레임 · 한 프레임 최대 {maxCalls}번) · 화면에서 센 새 불꽃 {made}개 |");
            if (calls > 0)
            {
                sb.AppendLine($"| 불꽃 1번의 GC Alloc | {gc / calls:0} B (합계 {gc / 1024:0.0} KB) |");
                sb.AppendLine($"| 불꽃 1번의 시간 평균 · 가장 긴 프레임 | {ms / calls:0.000} · {msMax:0.000} ms (60 fps 한 프레임 16.67 ms의 {msMax / 16.667 * 100:0.0}%) |");
            }
            sb.AppendLine($"| 동시에 있던 불꽃 최대 · 파티클 최대 | {maxLive}개 · {maxParts}개 |");
            sb.AppendLine($"| 불꽃 1개가 생겨서 사라지기까지 | 평균 {(lifeN > 0 ? lifeSum / lifeN : 0):0.00}초 ({lifeN}개) · 측정 끝 1초 뒤 남은 불꽃 {left}개 |");
            sb.AppendLine("② 게임 전체 (PlayerLoop · 한 프레임 평균)");
            sb.AppendLine("| 항목 | 값 |\n|---|---|");
            sb.AppendLine($"| CPU 시간 평균 · 최대 | {loopMs / Mathf.Max(1, frames):0.00} · {loopMsMax:0.00} ms ({frames}프레임) |");
            sb.AppendLine($"| GC Alloc | {loopGc / Mathf.Max(1, frames) / 1024:0.00} KB/프레임 |");
            sb.AppendLine($"| FPS 평균 · 최저 | {frames / System.Math.Max(0.001, dtSum):0} · {1 / System.Math.Max(0.0001, dtMax):0} |");
            bool ok = calls > 0 && left == 0;
            sb.Append($"        판정: {(calls > 0 ? "✓ 명중마다 불꽃이 났다" : "⚠ 명중이 없었다 — 적이 있을 때 다시")} · {(left == 0 ? "✓ 끝난 불꽃은 모두 사라졌다(Stop Action Destroy)" : "⚠ 사라지지 않은 불꽃이 있다")}" +
                      (lastHit >= 0 ? $"\n        Profiler 창: 기록을 멈추고 마지막 명중 프레임({lastHit})을 골라 두었다 → Hierarchy 검색 '{MARK}'" : ""));
            if (ok) Debug.Log(sb.ToString()); else Debug.LogWarning(sb.ToString());
        }

        ProfilerDriver.ClearAllFrames();
        ProfilerDriver.profileEditor = false;
        UnityEngine.Profiling.Profiler.enabled = true; ProfilerDriver.enabled = true;
        _running = true;
        EditorApplication.update += Tick;
        Debug.Log($"[과제] 측정 시작 — {SECONDS:0}초 동안 그대로 두세요");
    }

    /// <summary>Profiler 한 프레임: PlayerLoop 전체와 그 아래 'CG2 Hit FX' 구간의 호출 수 · GC Alloc(바이트) · 시간(ms)</summary>
    static bool ReadFrame(int frame, out double loopGc, out double loopMs, out int calls, out double gc, out double ms)
    {
        loopGc = loopMs = gc = ms = 0; calls = 0;
        using var view = ProfilerDriver.GetHierarchyFrameDataView(frame, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnGcMemory, false);
        if (view == null || !view.valid) return false;
        var kids = new List<int>(); view.GetItemChildren(view.GetRootItemID(), kids);
        foreach (var k in kids)
        {
            if (view.GetItemName(k) != "PlayerLoop") continue;
            loopGc = view.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnGcMemory);
            loopMs = view.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnTotalTime);
            var stack = new Stack<int>(); stack.Push(k); var tmp = new List<int>();
            while (stack.Count > 0)
            {
                int id = stack.Pop();
                if (view.GetItemName(id) == MARK)
                {
                    calls += (int)view.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnCalls);
                    gc += view.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnGcMemory);
                    ms += view.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnTotalTime);
                    continue;
                }
                tmp.Clear(); view.GetItemChildren(id, tmp); foreach (var t in tmp) stack.Push(t);
            }
            return true;
        }
        return false;
    }
}
