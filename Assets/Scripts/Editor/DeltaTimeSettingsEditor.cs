using UnityEditor;
using UnityEngine;

/// <summary>
/// (2026-12-19 #DT-SETTINGS1) Inspector of DeltaTimeSettings (Assets/Resources/DeltaTime Settings.asset), opened by
/// Tools ▸ DeltaTime Settings. Every field as DrawDefaultInspector draws it (headers and tooltips; "Restore Defaults"
/// on top, drawn in the header by SettingsResetDefaultsHeader), then "QA cheats (Play only)": every button of the cheat
/// panel except Go to scene, same sections, order and labels, as coloured rows. Each row calls DeltaTimeCheatPanel.Do /
/// PickSpeed, the same code the panel's buttons call, so the two can never drift. Repaints at ~10 Hz in Play only.
/// </summary>
[CustomEditor(typeof(DeltaTimeSettings))]
public class DeltaTimeSettingsEditor : Editor
{
    const string AssetPath = "Assets/Resources/" + DeltaTimeSettings.ResourcesName + ".asset";

    static readonly Color Sky = new Color(0.30f, 0.75f, 0.98f);
    static readonly Color Ember = new Color(0.98f, 0.55f, 0.18f);
    static readonly Color Gold = new Color(0.98f, 0.82f, 0.25f);
    static readonly Color Lilac = new Color(0.78f, 0.60f, 0.98f);   // Game keys (#DT-KEYS1)
    static readonly Color On = new Color(0.25f, 0.95f, 0.40f);

    const float TitleWidth = 80f;

    /// <summary>Tools > DeltaTime Settings: selects the settings asset, and makes it if it is missing.</summary>
    [MenuItem("Tools/DeltaTime Settings", false, 60)]
    static void Select()
    {
        DeltaTimeSettings asset = AssetDatabase.LoadAssetAtPath<DeltaTimeSettings>(AssetPath);
        if (asset == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            asset = CreateInstance<DeltaTimeSettings>();
            AssetDatabase.CreateAsset(asset, AssetPath);
            AssetDatabase.SaveAssets();
        }
        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }

    public override void OnInspectorGUI()
    {
        // Live ON switches and "Last:" line in Play at ~10 Hz; nothing in Edit mode.
        InspectorLiveRepaint.Keep(this);

        DrawFieldsWithPreviews();   // (#DT-UISFX2) DrawDefaultInspector, with each sound's Preview right under its list

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("QA cheats (Play only)", EditorStyles.boldLabel);
        DrawCheats();
    }

    /// <summary>(#DT-UISFX2) Every field as DrawDefaultInspector draws it (headers, tooltips, the script row), plus the Preview row
    /// right under the Win, Hover and Confirm Sound Clips lists (Leo: "Eso deberia estar inmediatamente ABAJO del array").</summary>
    void DrawFieldsWithPreviews()
    {
        serializedObject.Update();
        SerializedProperty p = serializedObject.GetIterator();
        bool enter = true;
        while (p.NextVisible(enter))
        {
            enter = false;
            // (2026-12-24 #SETTINGS-HIDE1) The key does nothing while the panel is off. Hidden only: its value stays.
            if (p.propertyPath == nameof(DeltaTimeSettings.cheatPanelKey) && ((DeltaTimeSettings)target).cheatPanel == DeltaTimeSettings.OnOff.Off)
                continue;
            if (p.propertyPath == nameof(DeltaTimeSettings.vibrationStrength) && ((DeltaTimeSettings)target).vibration == GameVibration.Mode.Off)
                continue;
            using (new EditorGUI.DisabledScope(p.propertyPath == "m_Script"))
                EditorGUILayout.PropertyField(p, true);
            if (p.propertyPath == "winSoundClips") DrawPreviewRow("Win Sound Preview", DeltaTimeSettings.WinSoundClip);
            else if (p.propertyPath == "hoverSoundClips") DrawPreviewRow("Hover Sound Preview", DeltaTimeSettings.HoverSoundClip);
            else if (p.propertyPath == "confirmSoundClips") DrawPreviewRow("Confirm Sound Preview", DeltaTimeSettings.ConfirmSoundClip);
        }
        serializedObject.ApplyModifiedProperties();
    }

    /// <summary>(2026-12-19 #DT-WIN2) Preview / Stop for a picked sound, in the editor (Edit mode or Play).</summary>
    static void DrawPreviewRow(string label, AudioClip clip)
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.PrefixLabel(label);
            using (new EditorGUI.DisabledScope(clip == null))
                if (GUILayout.Button(clip != null ? "Preview: " + clip.name : "No clip")) PreviewClip(clip);
            if (GUILayout.Button("Stop", GUILayout.Width(60))) StopPreview();
        }
    }

    // UnityEditor.AudioUtil is internal: reached by reflection (the Inspector's own audio preview uses it).
    static System.Type AudioUtil { get { return typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil"); } }

    static void PreviewClip(AudioClip clip)
    {
        StopPreview();
        var m = AudioUtil != null ? AudioUtil.GetMethod("PlayPreviewClip", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public) : null;
        if (m == null) { Debug.LogWarning("[Settings] Win sound preview is not available in this Unity version."); return; }
        var ps = m.GetParameters();
        var args = new object[ps.Length];
        args[0] = clip;
        for (int i = 1; i < ps.Length; i++) args[i] = ps[i].ParameterType == typeof(bool) ? (object)false : (ps[i].ParameterType == typeof(int) ? (object)0 : null);
        m.Invoke(null, args);
    }

    static void StopPreview()
    {
        var m = AudioUtil != null ? AudioUtil.GetMethod("StopAllPreviewClips", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public) : null;
        if (m != null) m.Invoke(null, null);
    }

    /// <summary>The cheat panel's sections in its order: Car, Game keys, Speed, Screen (Go to scene stays in the panel).</summary>
    static void DrawCheats()
    {
        bool ready = Application.isPlaying && DeltaTimeCheatPanel.Ready;
        string last = ready ? DeltaTimeCheatPanel.LastStatus : "";
        string note = "The same cheats as the cheat panel (the panel also has Go to scene).";
        if (!Application.isPlaying)
            note += "\nEnter Play, then use these.";
        else if (!ready)
            note += "\nCheat Panel is Off (now or when Play started): these need it On.";
        if (!string.IsNullOrEmpty(last))
            note += "\nLast: " + last;
        EditorGUILayout.HelpBox(note, ready ? MessageType.None : MessageType.Info);

        using (new EditorGUI.DisabledScope(!ready))
        {
            using (Row("Car", Ember))
            {
                Do(DeltaTimeCheatPanel.Cheat.ResetCar, Ember);
                Do(DeltaTimeCheatPanel.Cheat.NextGate, Ember);
                Do(DeltaTimeCheatPanel.Cheat.ClearBestLap, Ember);
            }

            using (Row("Game keys", Lilac))
            {
                Switch(DeltaTimeCheatPanel.Cheat.ComputerCar, Lilac);
                Do(DeltaTimeCheatPanel.Cheat.AIDifficulty, Lilac);
                Do(DeltaTimeCheatPanel.Cheat.NextCamera, Lilac);
            }
            using (Row("", Lilac))
            {
                Do(DeltaTimeCheatPanel.Cheat.NextSong, Lilac);
                Do(DeltaTimeCheatPanel.Cheat.VolumeDown, Lilac);
                Do(DeltaTimeCheatPanel.Cheat.VolumeUp, Lilac);
            }

            using (Row("Speed", Sky))
            {
                float[] speeds = DeltaTimeCheatPanel.SpeedChoices;
                for (int i = 0; i < speeds.Length; i++)
                {
                    bool on = ready && Mathf.Approximately(DeltaTimeCheatPanel.CurrentSpeed, speeds[i]);
                    if (Tinted(DeltaTimeCheatPanel.SpeedLabel(speeds[i]), on ? On : Sky, true, "Game speed " + DeltaTimeCheatPanel.SpeedLabel(speeds[i]) + "."))
                        DeltaTimeCheatPanel.PickSpeed(speeds[i]);
                }
            }

            using (Row("Screen", Gold))
                Switch(DeltaTimeCheatPanel.Cheat.HideUi, Gold);
        }
    }

    /// <summary>A coloured row: the section name in its colour on the left, the buttons after it.</summary>
    static EditorGUILayout.HorizontalScope Row(string title, Color color)
    {
        var scope = new EditorGUILayout.HorizontalScope();
        Color prev = GUI.contentColor;
        GUI.contentColor = color;
        EditorGUILayout.LabelField(title, GUILayout.Width(TitleWidth));
        GUI.contentColor = prev;
        return scope;
    }

    static GUIStyle s_narrow;

    static bool Tinted(string label, Color color, bool narrow, string tip)
    {
        if (narrow && s_narrow == null)
        {
            // Eight speed buttons on one row: 2 px side padding keeps "x0.25" readable (as in the panel).
            GUIStyle b = GUI.skin.button;
            s_narrow = new GUIStyle(b) { padding = new RectOffset(2, 2, b.padding.top, b.padding.bottom) };
        }
        Color was = GUI.backgroundColor;
        GUI.backgroundColor = color;
        // Equal parts per row whatever the text says.
        bool clicked = GUILayout.Button(new GUIContent(label, tip), narrow ? s_narrow : GUI.skin.button,
            GUILayout.Height(22), GUILayout.MinWidth(0f), GUILayout.MaxWidth(10000f));
        GUI.backgroundColor = was;
        return clicked;
    }

    static void Do(DeltaTimeCheatPanel.Cheat cheat, Color color)
    {
        using (new EditorGUI.DisabledScope(!DeltaTimeCheatPanel.CanDo(cheat)))
        {
            if (Tinted(DeltaTimeCheatPanel.Label(cheat), color, false, CheatTip(cheat)))
                DeltaTimeCheatPanel.Do(cheat);
        }
    }

    /// <summary>OFF = the row colour darkened, ON = bright green. The label is the panel's own (it says the state).</summary>
    static void Switch(DeltaTimeCheatPanel.Cheat cheat, Color color)
    {
        bool on = DeltaTimeCheatPanel.IsOn(cheat);
        using (new EditorGUI.DisabledScope(!DeltaTimeCheatPanel.CanDo(cheat)))
        {
            if (Tinted(DeltaTimeCheatPanel.Label(cheat), on ? On : Color.Lerp(color, Color.black, 0.45f), false, CheatTip(cheat)))
                DeltaTimeCheatPanel.Do(cheat);
        }
    }

    /// <summary>The tooltip of a QA cheats button: what it does, and that it is the panel's own button.</summary>
    static string CheatTip(DeltaTimeCheatPanel.Cheat cheat)
    {
        return DeltaTimeCheatPanel.Explain(cheat) + "\nThe cheat panel's \"" + DeltaTimeCheatPanel.Label(cheat)
            + "\" button: the same code, the same status message (Last:) and the same log. Play only.";
    }
}
