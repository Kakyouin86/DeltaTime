using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// (2026-12-26 #DT-TOUCH1) Puts the finger buttons into Stage 01 once: the "Touch Controls" canvas with its buttons, the
/// HUD pieces they move out of the way, the finger list of the pause's controls list; the import settings of the pictures
/// in Assets/Touch Controls; and the HUD canvas on Expand, so a phone wider than 16:9 keeps the whole pause on the screen.
/// <para>No menu: it was run once from the command line (-executeMethod DeltaTimeTouchControlsBuilder.Build, Unity closed).
/// After that, places, sizes and colours are changed in the scene itself.</para>
/// <para>(2026-12-30 #REVIEW-PHONE1) DO NOT RUN IT AGAIN: it rebuilds "Touch Controls" from scratch with the values of
/// 2026-12-26 and would undo what was changed in the scene after (the edges, the stick, the hand brake lever and its words,
/// the upright sizes). It stays only as the record of how the canvas was first made.</para>
/// </summary>
public static class DeltaTimeTouchControlsBuilder
{
    const string ScenePath = "Assets/Scenes/01 - Stage 01.unity";
    const string Pictures = "Assets/Touch Controls/";

    const string FingerList =
        "<size=140%><color=#FFD24A>ACTION<pos=40%>FINGERS</color>\n" +
        "ACCELERATE<pos=40%>BLUE BUTTON, BOTTOM RIGHT\n" +
        "BRAKE / REVERSE<pos=40%>RED BUTTON\n" +
        "STEER<pos=40%>THE ARROWS, BOTTOM LEFT\n" +
        "HANDBRAKE<pos=40%>YELLOW P\n" +
        "PAUSE<pos=40%>TOP RIGHT, FIRST\n" +
        "CAMERA<pos=40%>TOP RIGHT, SECOND\n" +
        "RESET CAR<pos=40%>TOP RIGHT, THIRD\n" +
        "NEXT SONG<pos=40%>TOP RIGHT, FOURTH\n" +
        "COMPUTER CAR<pos=40%>TOP RIGHT, AI\n" +
        "MUSIC VOLUME<pos=40%>PAUSE, MUSIC";   // one line each, as the list of keys: with empty lines it ran under BACK

    struct Spec
    {
        public DeltaTimeTouchControls.Job job; public string picture; public Vector2 anchor; public Vector2 position; public float size;
        public Spec(DeltaTimeTouchControls.Job j, string p, Vector2 a, Vector2 pos, float s) { job = j; picture = p; anchor = a; position = pos; size = s; }
    }

    static readonly Spec[] Buttons =
    {
        new Spec(DeltaTimeTouchControls.Job.SteerLeft, "Touch Steer Left - 01", new Vector2(0, 0), new Vector2(150, 150), 200),
        new Spec(DeltaTimeTouchControls.Job.SteerRight, "Touch Steer Right - 01", new Vector2(0, 0), new Vector2(380, 150), 200),
        new Spec(DeltaTimeTouchControls.Job.Accelerate, "Touch Accelerate - 01", new Vector2(1, 0), new Vector2(-165, 175), 250),
        new Spec(DeltaTimeTouchControls.Job.BrakeAndReverse, "Touch Brake - 01", new Vector2(1, 0), new Vector2(-420, 120), 190),
        new Spec(DeltaTimeTouchControls.Job.Handbrake, "Touch Handbrake - 01", new Vector2(1, 0), new Vector2(-420, 330), 160),
        new Spec(DeltaTimeTouchControls.Job.Pause, "Touch Pause - 01", new Vector2(1, 1), new Vector2(-90, -90), 120),
        new Spec(DeltaTimeTouchControls.Job.Camera, "Touch Camera - 01", new Vector2(1, 1), new Vector2(-230, -90), 120),
        new Spec(DeltaTimeTouchControls.Job.ResetCar, "Touch Reset Car - 01", new Vector2(1, 1), new Vector2(-370, -90), 120),
        new Spec(DeltaTimeTouchControls.Job.NextSong, "Touch Next Song - 01", new Vector2(1, 1), new Vector2(-510, -90), 120),
        new Spec(DeltaTimeTouchControls.Job.ComputerCar, "Touch Computer Car - 01", new Vector2(1, 1), new Vector2(-650, -90), 120),
    };

    public static void Build()
    {
        foreach (Spec s in Buttons)
            SetUpPicture(Pictures + s.picture + ".png");
        AssetDatabase.Refresh();

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        GameObject[] roots = scene.GetRootGameObjects();

        GameObject ui = roots.First(r => r.name == "UI");
        Canvas uiCanvas = ui.GetComponent<Canvas>();
        CanvasScaler uiScaler = ui.GetComponent<CanvasScaler>();
        uiScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        EditorUtility.SetDirty(uiScaler);

        foreach (GameObject old in roots.Where(r => r.name == "Touch Controls"))
            Object.DestroyImmediate(old);

        var root = new GameObject("Touch Controls", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        SceneManager_Move(root, scene);
        root.layer = ui.layer;
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = uiCanvas.sortingOrder + 1;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        var buttonsRoot = new GameObject("Buttons", typeof(RectTransform));
        buttonsRoot.layer = ui.layer;
        var br = buttonsRoot.GetComponent<RectTransform>();
        br.SetParent(root.transform, false);
        br.anchorMin = Vector2.zero; br.anchorMax = Vector2.one; br.offsetMin = Vector2.zero; br.offsetMax = Vector2.zero;

        var touch = root.AddComponent<DeltaTimeTouchControls>();
        touch.buttonsRoot = buttonsRoot;
        touch.buttons = new DeltaTimeTouchControls.TouchButton[Buttons.Length];
        for (int i = 0; i < Buttons.Length; i++)
        {
            Spec s = Buttons[i];
            var go = new GameObject(ButtonName(s.job), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.layer = ui.layer;
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(br, false);
            rt.anchorMin = rt.anchorMax = s.anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = s.position;
            rt.sizeDelta = new Vector2(s.size, s.size);
            var img = go.GetComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Pictures + s.picture + ".png");
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.color = touch.restColor;
            touch.buttons[i] = new DeltaTimeTouchControls.TouchButton { job = s.job, area = rt, picture = img };
        }
        buttonsRoot.SetActive(false);   // as in Play with keys or a gamepad: they show with the first finger

        Transform lapLabel = ui.transform.Find("Lap Label");
        Transform lapDisplay = ui.transform.Find("Lap Display (lapCounterText)");
        Transform songName = ui.transform.Find("Song Name");
        touch.makeRoom = new[]
        {
            Room(lapLabel, new Vector2(0, 1), new Vector2(187, -405)),
            Room(lapDisplay, new Vector2(0, 1), new Vector2(187, -530)),
            Room(songName, new Vector2(1, 1), new Vector2(-370, -210)),
        };

        UIManager manager = Object.FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);
        touch.controlsListText = manager != null && manager.controlsPanel != null
            ? manager.controlsPanel.GetComponentsInChildren<TMP_Text>(true).FirstOrDefault(t => t.text.Contains("ACTION<pos=30%>KEYBOARD"))
            : null;
        touch.fingerList = FingerList;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[#DT-TOUCH1] Touch Controls built: " + Buttons.Length + " buttons; lap " + (lapDisplay != null) + ", song " + (songName != null)
            + ", controls list " + (touch.controlsListText != null) + "; UI canvas on Expand.");
    }

    static void SceneManager_Move(GameObject go, UnityEngine.SceneManagement.Scene scene)
    {
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, scene);
    }

    static DeltaTimeTouchControls.MakeRoom Room(Transform t, Vector2 anchor, Vector2 position)
    {
        if (t == null)
            Debug.LogError("[#DT-TOUCH1] A HUD piece to move was not found.");
        return new DeltaTimeTouchControls.MakeRoom { target = t as RectTransform, touchAnchor = anchor, touchPosition = position };
    }

    static string ButtonName(DeltaTimeTouchControls.Job job)
    {
        return ObjectNames.NicifyVariableName(job.ToString()) + " Button";
    }

    static void SetUpPicture(string path)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("[#DT-TOUCH1] Picture missing: " + path);
            return;
        }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}
