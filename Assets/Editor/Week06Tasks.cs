using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Linq;
public static class Week06Tasks
{
    public static void PrepareLab() {
        Directory.CreateDirectory("week06");
        Application.logMessageReceived += Log;
        EditorSceneManager.OpenScene("Assets/StarterProject/Scenes/SampleScene.unity");
        Week6Theme.Audit();
        EditorSceneManager.SaveOpenScenes();
        Week6ColorSpaceLab.OpenLab();
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log("[Week06] Lab prepared, color space="+PlayerSettings.colorSpace);
    }
    static void Begin() { Directory.CreateDirectory("week06"); Application.logMessageReceived += Log; }
    [MenuItem("Week06/Apply PDF palette and UI")]
    public static void SetupGame() {
        Begin(); EditorSceneManager.OpenScene("Assets/StarterProject/Scenes/SampleScene.unity");
        var p=PaletteStudioWindow.EnsureMyPalette();
        foreach(CG2Palette.Harmony h in Enum.GetValues(typeof(CG2Palette.Harmony))) {
            p.Generate(PaletteStudioWindow.GroundColor(),h); PaletteStudioWindow.LogPalette(p);
        }
        p.Generate(PaletteStudioWindow.GroundColor(),CG2Palette.Harmony.Complementary);
        EditorUtility.SetDirty(p); PaletteStudioWindow.LogPalette(p);
        Week6Theme.ApplyUI(); Week6Font.Create(); Week6Font.ApplyToScene(); Week6Theme.ApplyTone();
        EditorSceneManager.SaveOpenScenes(); AssetDatabase.SaveAssets();
        Debug.Log("[Week06] Game theme setup saved.");
    }
    [MenuItem("Week06/Open shop for UI verification (85 test gold)")]
    public static void TestShop() {
        if (!EditorApplication.isPlaying) return;
        GameManager.Instance.AddScore(85-GameManager.Instance.Score);
        UnityEngine.Object.FindAnyObjectByType<ShopPanel>().Toggle();
        Debug.Log("[Week06] UI verification only: 85 test gold; excluded from performance runs.");
    }
    [MenuItem("Week06/Capture current game")]
    public static void Capture() {
        if (!EditorApplication.isPlaying) return;
        Directory.CreateDirectory("week06/screenshots");
        ScreenCapture.CaptureScreenshot("week06/screenshots/game-"+DateTime.Now.ToString("HHmmss")+".png");
    }
    [MenuItem("Week06/Capture week5-week6 comparison")]
    public static void CapturePair() {
        if (!EditorApplication.isPlaying) return;
        new GameObject("Week06 capture").AddComponent<Week06CaptureRunner>().StartCoroutine(Pair());
    }
    static System.Collections.IEnumerator Pair() {
        Week6Theme.Compare();
        for(int i=0;i<5;i++) yield return null;
        yield return new WaitForEndOfFrame(); SaveShot("week5-colors");
        Week6Theme.Compare();
        for(int i=0;i<5;i++) yield return null;
        yield return new WaitForEndOfFrame(); SaveShot("week6-colors");
    }
    static void SaveShot(string name) {
        var t=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes("week06/screenshots/"+name+".png",t.EncodeToPNG());
        UnityEngine.Object.Destroy(t);
    }
    [MenuItem("Week06/Verify button events and capture states")]
    public static void VerifyButtons() {
        if (!EditorApplication.isPlaying) return;
        new GameObject("Week06 button verification").AddComponent<Week06CaptureRunner>().StartCoroutine(ButtonStates());
    }
    static System.Collections.IEnumerator ButtonStates() {
        TestShop();
        var shop=UnityEngine.Object.FindAnyObjectByType<ShopPanel>();
        var buttons=(Button[])typeof(ShopPanel).GetField("itemButtons",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(shop);
        var p=UnityEngine.Object.FindAnyObjectByType<CG2Theme>().palette;
        var b=buttons[0]; var e=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left};
        EventSystem.current.SetSelectedGameObject(null);
        yield return new WaitForSecondsRealtime(.2f);
        yield return new WaitForEndOfFrame(); SaveShot("ui-normal");
        b.OnPointerEnter(e); yield return new WaitForSecondsRealtime(.2f);
        yield return new WaitForEndOfFrame(); SaveShot("ui-hover");
        b.OnPointerDown(e); yield return new WaitForSecondsRealtime(.2f);
        yield return new WaitForEndOfFrame(); SaveShot("ui-pressed");
        b.OnPointerUp(e); b.OnPointerClick(e); b.OnPointerExit(e);
        yield return new WaitForSecondsRealtime(.2f);
        yield return new WaitForEndOfFrame(); SaveShot("ui-selected-disabled");
        if(GameManager.Instance.Score!=55 || buttons[1].interactable || buttons[3].interactable) throw new Exception("Purchase/disabled verification failed");
        var ring=b.transform.Find("FocusRing").GetComponent<Image>();
        if(!ring.enabled) throw new Exception("Selected focus ring missing");
        b.OnMove(new AxisEventData(EventSystem.current){moveDir=MoveDirection.Down,moveVector=Vector2.down});
        yield return new WaitForSecondsRealtime(.2f);
        yield return new WaitForEndOfFrame(); SaveShot("ui-navigation");
        if(EventSystem.current.currentSelectedGameObject!=buttons[2].gameObject) throw new Exception("Navigation should skip disabled item");
        File.WriteAllText("week06/measurements/ui-verification.txt", "Unity Play Mode integration verification (EventSystem callbacks)\nNormal, Hover, Pressed, Selected, Disabled screenshots captured.\n85 test gold - 30 potion = 55. 60-gold items disabled.\nSelected focus ring enabled. Down navigation skipped disabled item to boots.\nUI-only test credit; performance runs used normal gameplay.\n");
        Debug.Log("[Week06] Button event verification PASS");
    }
    [InitializeOnLoadMethod]
    static void FinalizeRequested() {
        if(!File.Exists("Library/week06-finalize-request")) return;
        EditorApplication.delayCall += () => {
            if(EditorApplication.isPlayingOrWillChangePlaymode) {
                EditorApplication.playModeStateChanged += FinishAfterPlay;
                EditorApplication.isPlaying=false;
            } else FinalizeSubmission();
        };
    }
    static void FinishAfterPlay(PlayModeStateChange state) {
        if(state!=PlayModeStateChange.EnteredEditMode) return;
        EditorApplication.playModeStateChanged -= FinishAfterPlay;
        EditorApplication.delayCall += FinalizeSubmission;
    }
    public static void FinalizeSubmission() {
        Begin();
        EditorSceneManager.OpenScene("Assets/StarterProject/Scenes/SampleScene.unity");
        Week6Theme.Audit(); Week6ArtGuide.Export(); Week6ArtGuide.Check();
        EditorSceneManager.SaveOpenScenes(); AssetDatabase.SaveAssets();
        File.Delete("Library/week06-finalize-request");
        File.WriteAllText("week06/measurements/finalized.txt",DateTime.Now.ToString("O"));
    }
    static void Log(string message,string stack,LogType type) {
        if(message.StartsWith("[측정")||message.StartsWith("[검증")||message.StartsWith("[Week06"))
            File.AppendAllText("week06/unity-measurements.txt",message+"\n\n");
    }
}

public class Week06CaptureRunner : MonoBehaviour {}
