using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 2주차 실습 보조: 배치 모드(-executeMethod)에서 실행한다.
public static class Week02Tasks
{
    const string Scene = "Assets/StarterProject/Scenes/SampleScene.unity";
    const string PlayerSprite = "Assets/StarterProject/Art/spr_player.png";
    const string ShotDir = "docs/week02/screenshots";

    // TMP Essential Resources 임포트 (폰트가 비어 분홍 사각형/빈 글자가 되는 문제 해결)
    public static void ImportTMP()
    {
        foreach (var p in Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories))
            AssetDatabase.ImportPackage(p, false);
        AssetDatabase.Refresh();
        Debug.Log("WEEK02_TMP_IMPORTED");
    }

    // TMP 임포트 후 Step 3 재실행 + 저장
    public static void RebuildScene()
    {
        EditorSceneManager.OpenScene(Scene);
        StarterSceneBuilder.BuildScene();
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("WEEK02_SCENE_REBUILT");
    }

    // PDF 34쪽: 기준 / PPU 32 / Scale 2 비교 캡처
    public static void CapturePpuComparison()
    {
        Directory.CreateDirectory(ShotDir);
        Capture("baseline", 64, 1f);
        Capture("ppu32", 32, 1f);
        Capture("scale2", 64, 2f);
        SetPpu(64);
        Debug.Log("WEEK02_CAPTURE_DONE");
    }

    static void Capture(string name, float ppu, float scale)
    {
        SetPpu(ppu);
        EditorSceneManager.OpenScene(Scene);
        var player = GameObject.Find("Player");
        player.transform.localScale = new Vector3(scale, scale, 1f);

        // 크기 비교용: 적 프리팹 하나를 오른쪽에 고정 배치
        var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StarterProject/Prefabs/Enemy.prefab");
        var enemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
        enemy.transform.position = new Vector3(3f, 0f, 0f);

        var col = player.GetComponent<CircleCollider2D>();
        float colRadius = col.radius * scale;
        DrawCircle(player.transform.position, colRadius, Color.green);
        DrawCircle(enemy.transform.position, enemy.GetComponent<CircleCollider2D>().radius, Color.green);

        var sr = player.GetComponent<SpriteRenderer>();
        var cam = Camera.main;
        cam.transform.position = new Vector3(0f, 0f, -10f);

        var rt = new RenderTexture(1280, 720, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        tex.Apply();
        File.WriteAllBytes($"{ShotDir}/{name}.png", tex.EncodeToPNG());
        cam.targetTexture = null;
        RenderTexture.active = null;

        float pxPerUnit = 720f / (cam.orthographicSize * 2f);
        Debug.Log($"WEEK02_MEASURE {name} ppu={ppu} scale={scale} spriteWorldWidth={sr.bounds.size.x:F2} " +
                  $"colliderWorldRadius={colRadius:F2} spriteScreenPx={sr.bounds.size.x * pxPerUnit:F1} orthoSize={cam.orthographicSize}");

        // 씬은 저장하지 않고 다시 열어 원상태 유지
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
    }

    static void DrawCircle(Vector3 c, float r, Color color)
    {
        var go = new GameObject("ColliderOutline");
        var lr = go.AddComponent<LineRenderer>();
        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
        lr.sharedMaterial = new Material(shader);
        lr.startColor = lr.endColor = color;
        lr.startWidth = lr.endWidth = 0.04f;
        lr.loop = true;
        lr.useWorldSpace = true;
        lr.sortingOrder = 10;
        const int n = 64;
        lr.positionCount = n;
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2f / n;
            lr.SetPosition(i, c + new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * r);
        }
    }

    static void SetPpu(float ppu)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(PlayerSprite);
        if (Mathf.Approximately(ti.spritePixelsPerUnit, ppu)) return;
        ti.spritePixelsPerUnit = ppu;
        ti.SaveAndReimport();
    }
}
