/*
 *  DeltaTimeCheatPanel.cs  (runtime, 2026-12-19 #DT-CHEATS1)
 *
 *  Top-left, solid dark background, bold centered yellow titles, buttons share the row, ON switches green with white
 *  bold text, the hovered button's explanation by the mouse, the scene list in its own box to the right. What this game
 *  can use: reset car, next gate, clear best lap, the game's own keys (computer car and its difficulty, camera, music),
 *  game speed, hide UI, go to scene.
 *
 *  The Cheat Panel Key (DeltaTimeSettings, F2 by default) opens / closes it in every build, release too.
 *  DeltaTimeSettings > Cheat Panel = Off turns it off for a build without cheats. Nothing to place in a scene: it spawns
 *  itself once (DontDestroyOnLoad) after the first scene loads. Esc or a click outside the panel also closes it. While it
 *  is open the game gets no mouse, keys or gamepad: the menus read an input that does nothing and Rewired's controllers
 *  are off (2026-12-24 #CHEAT-CLICK1 #CHEAT-INPUT1). They come back when the press that closed the panel is let go
 *  (#CHEAT-CLOSE2); a one-press button still held then (camera, song, reset, Start...) counts again once it is let go
 *  (#CHEAT-HELD1). The game keeps running. Esc closes the panel only: it does not also pause the race.
 *
 *  Every button except Go to scene is also in Tools ▸ DeltaTime Settings ("QA cheats (Play only)"): both call the
 *  shared Do / PickSpeed below. Every cheat is logged as [Cheats] and as a [Diag] EVENT [Cheats] line.
 */

using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class DeltaTimeCheatPanel : MonoBehaviour
{
    private const float VirtualHeight = 720f;     // laid out for 720p, scaled to the screen
    private const float WindowWidth = 380f;
    private const float ButtonHeight = 30f;
    private const int HiddenDisplay = 7;          // overlay canvases moved here draw nowhere
    private const float UiScanInterval = 0.5f;

    private static DeltaTimeCheatPanel instance;
    private static bool open;
    private static float speed = 1f;
    private static readonly float[] Speeds = { 0.25f, 0.5f, 1f, 2f, 3f, 4f, 5f, 6f };   // one row, as in the other panels
    private static bool hideUi;

    // What the panel switched off, so closing it puts back only that: menus read through a module of the old input
    // (the logo's scene), menus of the Input System (the stage), and Rewired's controllers (#CHEAT-INPUT1).
    private static readonly List<BaseInputModule> mutedModules = new List<BaseInputModule>();
    private static readonly List<InputActionAsset> mutedActions = new List<InputActionAsset>();
    private static readonly List<Rewired.Controller> offControllers = new List<Rewired.Controller>();
    // (2026-12-24 #CHEAT-CLOSE2) The click or key that closes the panel is not for the game either: nothing comes back
    // until it is let go.
    private static bool returning;
    private static int closedFrame = -10;
    // (2026-12-26 #CHEAT-HELD1) Rewired takes a button that is still held as pressed now when its controllers come back: C, T, R, I
    // or the gamepad's Start held while the panel closed changed the camera, the song... or opened the pause.
    public const string PadStart = "Pad Start";
    private static readonly string[] OnePress = { "Camera Switcher", "Switch Track", "Raise Volume", "Lower Volume", "Enable AI", "Reset", PadStart };
    private static readonly HashSet<string> stillHeld = new HashSet<string>();
    private static float heldSince;
    // What Hide UI switched off: overlay canvases moved to a display nothing draws, camera canvases disabled.
    private static readonly Dictionary<Canvas, int> movedCanvases = new Dictionary<Canvas, int>();
    private static readonly List<Canvas> disabledCanvases = new List<Canvas>();

    private Rect window = new Rect(16f, 16f, WindowWidth, 10f);
    private bool showScenes, toggleScenes;
    // Not serialized: after a recompile in Play the copies came back without their textures (blank panel).
    [System.NonSerialized] private GUIStyle windowStyle, headerStyle, buttonStyle;
    [System.NonSerialized] private bool firstHeader;
    [System.NonSerialized] private Texture2D windowBackground;
    private string status = "";
    private string[] sceneNames;
    private float nextUiScan;

    /// <summary>The panel is open: the game ignores the presses made on it (the logo's skip).</summary>
    public static bool IsOpen { get { return open; } }

    /// <summary>The panel is open, or the press that closed it is still down: the game reads no clicks, keys or gamepad.
    /// Everything that reads Unity's Input by itself asks this.</summary>
    public static bool BlocksGameInput { get { return open || returning || Time.frameCount - closedFrame <= 1; } }

    /// <summary>The key that opens / closes the panel (DeltaTimeSettings > Cheat Panel Key, F2 by default).</summary>
    public static KeyCode CheatKey { get { return DeltaTimeSettings.CheatPanelKey; } }

    /// <summary>The key's name for the panel's texts ("F2").</summary>
    public static string CheatKeyName { get { return CheatKey.ToString(); } }

    /// <summary>The cheat key went down this frame: never a game press (the logo's skip).</summary>
    public static bool CheatKeyDownThisFrame { get { return Input.GetKeyDown(CheatKey); } }

    /// <summary>Cheat Panel is On in DeltaTimeSettings.</summary>
    public static bool Allowed { get { return DeltaTimeSettings.CheatPanelOn; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
        open = false;
        speed = 1f;
        hideUi = false;
        returning = false;
        closedFrame = -10;
        stillHeld.Clear();
        mutedModules.Clear();
        mutedActions.Clear();
        offControllers.Clear();
        movedCanvases.Clear();
        disabledCanvases.Clear();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        if (instance != null || !Allowed)
            return;
        GameObject go = new GameObject("DeltaTime Cheat Panel");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<DeltaTimeCheatPanel>();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SetOpen(false);
            ReturnGameInput(true);
            SetHideUi(false);
            if (speed != 1f) SetSpeed(1f);
            instance = null;
        }
        if (windowBackground != null)
            Destroy(windowBackground);
        if (_hintBackground != null)
            Destroy(_hintBackground);
        for (int i = 0; i < _onTextures.Count; i++)
            if (_onTextures[i] != null)
                Destroy(_onTextures[i]);
    }

    private void Update()
    {
        if (!Allowed)
        {
            // Cheat Panel turned Off during Play: everything back to normal.
            if (open) SetOpen(false);
            ReturnGameInput(false);
            if (speed != 1f) SetSpeed(1f);
            if (hideUi) SetHideUi(false);
            return;
        }

        KeepSpeed();

        if (Input.GetKeyDown(CheatKey))
            SetOpen(!open);

        if (open || returning)
            StopGameInput();      // a scene change brings a new EventSystem, a pad can be plugged in
        ReturnGameInput(false);

        if (hideUi && Time.unscaledTime >= nextUiScan)
        {
            nextUiScan = Time.unscaledTime + UiScanInterval;
            HideCanvases();       // a scene change brings new canvases
        }
    }

    private void LateUpdate()
    {
        GameOpenPanel.Keep(ref _drawer, this, open, _draw ?? (_draw = DrawPanel));
        // The panel needs the pointer.
        if (open)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private void SetOpen(bool value)
    {
        bool wasOpen = open;
        open = value;
        if (value)
        {
            returning = false;
            status = "";
            StopGameInput();
            Log("Panel open (" + CheatKeyName + ").");
        }
        else if (wasOpen)
        {
            returning = true;   // ReturnGameInput ends it
            closedFrame = Time.frameCount;
            Log("Panel closed (game input back).");
        }
    }

    /// <summary>(2026-12-24 #CHEAT-CLOSE2) The game listens again once the click or key that closed the panel is up.
    /// <paramref name="now"/> = without waiting (the panel is going away).</summary>
    private static void ReturnGameInput(bool now)
    {
        if (!returning)
            return;
        if (!now && (Time.frameCount - closedFrame <= 1
            || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2)
            || Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2)
            || Input.GetKey(KeyCode.Escape) || Input.GetKey(CheatKey)))
            return;
        returning = false;
        RestoreInputModules();
        for (int i = 0; i < offControllers.Count; i++)
            if (offControllers[i] != null)
                offControllers[i].enabled = true;
        offControllers.Clear();
        WaitForLetGo();
    }

    /// <summary>(#CHEAT-HELD1) What is held now is not a press until it is let go: the panel closed, or the stage begins with the
    /// button that skipped the logo still down.</summary>
    public static void WaitForLetGo()
    {
        heldSince = Time.unscaledTime;
        stillHeld.UnionWith(OnePress);
    }

    /// <summary>(#CHEAT-HELD1) This one-press action has been held since then: not a press.</summary>
    public static bool StillHeld(string action) { return stillHeld.Contains(action); }

    /// <summary>(#CHEAT-HELD1) Every frame of the stage (UIManager): the buttons that are up count again. Rewired needs a moment to
    /// see what is held.</summary>
    public static void ForgetLetGo()
    {
        if (stillHeld.Count > 0 && Time.unscaledTime - heldSince > 0.1f && Rewired.ReInput.isReady)
            stillHeld.RemoveWhere(LetGo);
    }

    private static bool LetGo(string action)
    {
        if (action != PadStart)
            return !Rewired.ReInput.players.GetPlayer(0).GetButton(action);
        foreach (Rewired.Joystick j in Rewired.ReInput.controllers.Joysticks)
        {
            Rewired.IGamepadTemplate pad = j.GetTemplate<Rewired.IGamepadTemplate>();
            if (pad != null && pad.start.value) return false;
        }
        return true;
    }

    /// <summary>(2026-12-24 #CHEAT-INPUT1) No mouse, keys or gamepad for the game: the menus, and Rewired (car, camera,
    /// music). What reads Unity's Input by itself (pause key, the logo's skip) asks BlocksGameInput.</summary>
    private static void StopGameInput()
    {
        MuteInputModules();
        if (!Rewired.ReInput.isReady)
            return;
        foreach (Rewired.Controller c in Rewired.ReInput.controllers.Controllers)
        {
            if (c == null || !c.enabled)
                continue;
            c.enabled = false;
            if (!offControllers.Contains(c))
                offControllers.Add(c);
        }
    }

    // (2026-12-24 #CHEAT-CLICK1) Switching the module off was not enough: the EventSystem keeps its current module and goes
    // on using it. It now reads from a mouse and keys that do nothing.
    private sealed class NoInput : BaseInput
    {
        public override bool mousePresent { get { return false; } }
        public override bool GetMouseButtonDown(int button) { return false; }
        public override bool GetMouseButtonUp(int button) { return false; }
        public override bool GetMouseButton(int button) { return false; }
        public override Vector2 mouseScrollDelta { get { return Vector2.zero; } }
        public override int touchCount { get { return 0; } }
        public override float GetAxisRaw(string axisName) { return 0f; }
        public override bool GetButtonDown(string buttonName) { return false; }
    }

    private static void MuteInputModules()
    {
        EventSystem es = EventSystem.current;
        if (es == null)
            return;
        BaseInputModule module = es.GetComponent<BaseInputModule>();
        InputSystemUIInputModule ui = module as InputSystemUIInputModule;
        if (ui != null)
        {
            // The Input System's module does not look at inputOverride: its actions stop.
            InputActionAsset actions = ui.actionsAsset;
            if (actions != null && actions.enabled)
            {
                actions.Disable();
                if (!mutedActions.Contains(actions))
                    mutedActions.Add(actions);
            }
            return;
        }
        if (module == null || module.inputOverride is NoInput)
            return;
        NoInput none = es.GetComponent<NoInput>();
        module.inputOverride = none != null ? none : es.gameObject.AddComponent<NoInput>();
        if (!mutedModules.Contains(module))
            mutedModules.Add(module);
    }

    private static void RestoreInputModules()
    {
        for (int i = 0; i < mutedModules.Count; i++)
            if (mutedModules[i] != null)
                mutedModules[i].inputOverride = null;
        mutedModules.Clear();
        for (int i = 0; i < mutedActions.Count; i++)
            if (mutedActions[i] != null)
                mutedActions[i].Enable();
        mutedActions.Clear();
    }

    // ── GUI ─────────────────────────────────────────────────────────────────────────────

    private GUIStyle WindowStyle()
    {
        if (windowStyle != null)
            return windowStyle;
        windowBackground = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
        windowBackground.SetPixel(0, 0, new Color(0.08f, 0.08f, 0.1f, 1f));
        windowBackground.Apply();
        windowStyle = new GUIStyle(GUI.skin.window);
        windowStyle.normal.background = windowBackground;
        windowStyle.onNormal.background = windowBackground;
        // The skin's high-DPI copies win over .background; without this the see-through texture still drew.
#if UNITY_EDITOR
        // scaledBackgrounds exists only in the Editor (the high-DPI copies of the Editor skin), not in a player build.
        windowStyle.normal.scaledBackgrounds = new Texture2D[0];
        windowStyle.onNormal.scaledBackgrounds = new Texture2D[0];
#endif
        windowStyle.border = new RectOffset(0, 0, 0, 0);
        windowStyle.normal.textColor = Color.white;
        windowStyle.onNormal.textColor = Color.white;
        return windowStyle;
    }

    // The boxes drawn in the last Repaint (the panel, the scene list), in the panel area's coordinates: a mouse press
    // outside all of them, or Esc, closes the panel.
    readonly List<Rect> _panelRects = new List<Rect>();

    string CloseRequest()
    {
        Event e = Event.current;
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
        {
            e.Use();
            return "Esc";
        }
        if (e.type == EventType.MouseDown && _panelRects.Count > 0)
        {
            Vector2 mouse = e.mousePosition - window.position;   // the boxes were measured inside the panel's area
            for (int i = 0; i < _panelRects.Count; i++)
                if (_panelRects[i].Contains(mouse))
                    return null;
            e.Use();
            return "a click outside the panel";
        }
        return null;
    }

    void CloseFromOutside(string how)
    {
        SetOpen(false);
        Debug.Log("[Cheats] Panel closed with " + how + ".");
    }

    // (2026-12-28 #GUI-OPEN1) Drawn by a component that is on only while the panel is open: closed, it costs nothing.
    private GameOpenPanel _drawer;
    private System.Action _draw;   // kept: made again on every frame, it was garbage

    private void DrawPanel()
    {
        if (!open)
            return;

        float scale = Mathf.Max(0.5f, Screen.height / VirtualHeight);   // always the same size on screen
        Matrix4x4 prev = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        GUI.depth = -1002;   // on top of any other OnGUI
        Color prevColor = GUI.color, prevContent = GUI.contentColor, prevBackground = GUI.backgroundColor;
        GUI.color = Color.white;
        GUI.contentColor = Color.white;
        GUI.backgroundColor = Color.white;
        if (Event.current.type == EventType.Repaint)
        {
            _panelRects.Clear(); // DrawPanelBox fills it again
            _hint = null;        // the button under the mouse writes it again
        }

        // The scene list opens and closes between frames, never inside one window's events.
        if (toggleScenes && Event.current.type == EventType.Layout)
        {
            toggleScenes = false;
            showScenes = !showScenes;
        }

        GUILayout.BeginArea(new Rect(window.x, window.y, WindowWidth * 2f + 8f, VirtualHeight - window.y));
        GUILayout.BeginHorizontal();
        DrawPanelBox(string.Format("Cheats  ({0} / Esc / click outside)", CheatKeyName), DrawWindow);
        if (showScenes)
        {
            GUILayout.Space(8f);
            DrawPanelBox("Go to scene", DrawScenesWindow);
        }
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        // After the boxes: their buttons take their own clicks first. (2026-12-26 #CHEAT-CLOSE3) And after the area: inside it Unity
        // hides the clicks that fall beyond its edge, so on the right part of the screen a click did not close the panel.
        string closeBy = CloseRequest();
        DrawHintBox(scale); // the hovered button's explanation, by the mouse
        GUI.matrix = prev;
        GUI.color = prevColor;
        GUI.contentColor = prevContent;
        GUI.backgroundColor = prevBackground;
        if (closeBy != null)
            CloseFromOutside(closeBy);
    }

    // One panel box: the window look (dark background, no frame) with its title on top.
    [System.NonSerialized] GUIStyle _boxStyle;
    [System.NonSerialized] GUIStyle _titleStyle;

    private void DrawPanelBox(string title, System.Action body)
    {
        if (_boxStyle == null)
        {
            GUIStyle w = WindowStyle();
            _boxStyle = new GUIStyle(w) { padding = new RectOffset(w.padding.left, w.padding.right, 6, w.padding.bottom) };
            _boxStyle.normal.textColor = Color.white;
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                font = w.font,
                fontSize = w.fontSize,
                fontStyle = w.fontStyle,
            };
            _titleStyle.normal.textColor = Color.white;
        }
        // As tall as its content: the spare height of the panel area goes to a FlexibleSpace under the box.
        GUILayout.BeginVertical(GUILayout.Width(BoxWidth(title)));
        bool scroll = BeginBoxScroll(title); // a bar only when the box is taller than the screen
        GUILayout.BeginVertical(_boxStyle, GUILayout.Width(WindowWidth));
        GUILayout.Label(title, _titleStyle);
        firstHeader = true;   // no extra space between the title and the first section
        body();
        GUILayout.EndVertical();
        EndBoxScroll(title, scroll);
        if (Event.current.type == EventType.Repaint)
            _panelRects.Add(GUILayoutUtility.GetLastRect()); // the box, for "click outside"
        GUILayout.FlexibleSpace();
        GUILayout.EndVertical();
    }

    // A box that is taller than the screen (a small Game view) gets a vertical scroll bar; a box that fits has none.
    const float ScrollBarRoom = 18f;
    readonly Dictionary<string, float> _boxHeights = new Dictionary<string, float>();
    readonly Dictionary<string, bool> _boxScrolls = new Dictionary<string, bool>();
    readonly Dictionary<string, Vector2> _boxScrollPositions = new Dictionary<string, Vector2>();

    /// <summary>The height there is for a box, from its top to the bottom of the screen.</summary>
    float BoxRoomHeight()
    {
        float scale = Mathf.Max(0.5f, Screen.height / VirtualHeight);
        return Mathf.Max(80f, Mathf.Min(Screen.height / scale, VirtualHeight) - window.y - 4f);
    }

    /// <summary>The box's width: wider by the bar when its last measured height does not fit. Decided on the Layout
    /// pass, so every event of one frame sees the same layout.</summary>
    float BoxWidth(string key)
    {
        if (Event.current.type == EventType.Layout)
        {
            float measured;
            _boxHeights.TryGetValue(key, out measured);
            _boxScrolls[key] = measured > BoxRoomHeight() + 0.5f;
        }
        bool scroll;
        _boxScrolls.TryGetValue(key, out scroll);
        return scroll ? WindowWidth + ScrollBarRoom : WindowWidth;
    }

    bool BeginBoxScroll(string key)
    {
        bool scroll;
        _boxScrolls.TryGetValue(key, out scroll);
        if (!scroll)
            return false;
        Vector2 position;
        _boxScrollPositions.TryGetValue(key, out position);
        _boxScrollPositions[key] = GUILayout.BeginScrollView(position, false, false, GUIStyle.none, GUI.skin.verticalScrollbar,
            GUIStyle.none, GUILayout.Width(WindowWidth + ScrollBarRoom), GUILayout.Height(BoxRoomHeight()));
        return true;
    }

    void EndBoxScroll(string key, bool scroll)
    {
        if (Event.current.type == EventType.Repaint)
            _boxHeights[key] = GUILayoutUtility.GetLastRect().height;
        if (scroll)
            GUILayout.EndScrollView();
    }

    private void DrawWindow()
    {
        float inner = WindowWidth - WindowStyle().padding.horizontal - 8f;
        GUILayout.BeginVertical(GUILayout.Width(inner));

        // Every button below calls the shared Do / PickSpeed (end of this file), the same calls as the "QA cheats" rows
        // of Tools ▸ DeltaTime Settings. Labels come from Label().
        Header("Car");
        GUILayout.BeginHorizontal();
        Plain(Cheat.ResetCar);
        Plain(Cheat.NextGate);
        GUILayout.EndHorizontal();
        Plain(Cheat.ClearBestLap);

        // #DT-KEYS1: the game's own keys, as buttons (Leo: "las teclas del juego en f2").
        Header("Game keys");
        GUILayout.BeginHorizontal();
        Toggle(Cheat.ComputerCar);
        Plain(Cheat.AIDifficulty);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        Plain(Cheat.NextCamera);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        Plain(Cheat.NextSong);
        Plain(Cheat.VolumeDown);
        Plain(Cheat.VolumeUp);
        GUILayout.EndHorizontal();

        Header("Speed");
        GUILayout.BeginHorizontal();
        _narrowButtons = true;   // eight buttons: 2 px side padding keeps "x0.25" on one line
        Color prevBg = GUI.backgroundColor;
        _rowTip = SpeedTip;
        for (int i = 0; i < Speeds.Length; i++)
        {
            float s = Speeds[i];
            GUI.backgroundColor = Mathf.Approximately(speed, s) ? Selected : prevBg;   // as in the other games
            if (Button(SpeedLabel(s), Mathf.Approximately(speed, s)))
                PickSpeed(s);
        }
        GUI.backgroundColor = prevBg;
        _narrowButtons = false;
        _rowTip = null;
        GUILayout.EndHorizontal();

        Header("Screen");
        Color prevUiBg = GUI.backgroundColor;
        bool uiHidden = IsOn(Cheat.HideUi);
        GUI.backgroundColor = uiHidden ? Selected : prevUiBg;   // as in the other games
        _nextTip = Explain(Cheat.HideUi);
        if (Button(Label(Cheat.HideUi), uiHidden))
            Do(Cheat.HideUi);
        GUI.backgroundColor = prevUiBg;

        Header("Go to scene");
        _nextTip = ListTip;
        if (Button(showScenes ? "Hide the list" : "Show the list  (opens on the right)"))
            toggleScenes = true;

        // Zero height while there is no message (same control count either way).
        bool noStatus = string.IsNullOrEmpty(status);
        GUILayout.Space(noStatus ? 0f : 4f);
        if (noStatus)
            GUILayout.Label(GUIContent.none, EmptyStatusStyle(), GUILayout.Height(0f));
        else
            // Wrapped and as wide as the panel: a long message must not widen the panel after a click.
            GUILayout.Label(status, StatusStyle(), GUILayout.Width(inner));

        GUILayout.EndVertical();
    }

    /// <summary>A button that does one thing.</summary>
    void Plain(Cheat cheat)
    {
        _nextTip = Explain(cheat);
        GUI.enabled = CanDo(cheat);
        if (Button(Label(cheat)))
            Do(cheat);
        GUI.enabled = true;
    }

    /// <summary>A switch: green while it is ON.</summary>
    void Toggle(Cheat cheat)
    {
        _nextTip = Explain(cheat);
        GUI.enabled = CanDo(cheat);
        if (Button(Label(cheat), IsOn(cheat)))
            Do(cheat);
        GUI.enabled = true;
    }

    // ── shared with Tools ▸ DeltaTime Settings ────────────────────────────────────────────────────────────────
    // The settings Inspector (DeltaTimeSettingsEditor) draws every button of this panel except Go to scene, as its
    // "QA cheats (Play only)" rows. Both call these, so a cheat does, says and logs exactly the same from either place.

    public enum Cheat
    {
        ResetCar, NextGate, ClearBestLap,                      // Car
        ComputerCar, NextCamera, NextSong, VolumeDown, VolumeUp, // Game keys (#DT-KEYS1)
        AIDifficulty, // (#DT-AI3)
        HideUi,                                                // Screen
    }

    /// <summary>The panel exists (Play) and Cheat Panel is On in the settings: the cheats can run.</summary>
    public static bool Ready { get { return instance != null && Allowed; } }

    /// <summary>The last cheat message (the panel's status line).</summary>
    public static string LastStatus { get { return instance != null ? instance.status : ""; } }

    public static float CurrentSpeed { get { return speed; } }

    public static float[] SpeedChoices { get { return (float[])Speeds.Clone(); } }

    /// <summary>"x0.25", "x1": the label of a Speed button.</summary>
    public static string SpeedLabel(float value)
    {
        return "x" + value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    /// <summary>The button text, as the panel shows it now (a switch says its state).</summary>
    public static string Label(Cheat cheat)
    {
        switch (cheat)
        {
            case Cheat.ResetCar: return "Reset car (R)";
            case Cheat.ComputerCar: return IsOn(cheat) ? "Computer car (I): On" : "Computer car (I): Off";
            case Cheat.NextCamera:   // (#DT-KEYS1) the camera in use, by name (Leo: "ponele nombre a la camara que tengo usada")
                CameraSwitcherV2 cs = CameraSwitcherV2.instance != null ? CameraSwitcherV2.instance : FindFirstObjectByType<CameraSwitcherV2>();
                return cs != null ? "Camera (C): " + cs.CurrentName : "Camera (C)";
            case Cheat.AIDifficulty: return "AI: " + DeltaTimeSettings.AIDifficultyNow.ToString();
            case Cheat.NextSong: return "Next song (T)";
            case Cheat.VolumeDown: return "Volume - (O)";
            case Cheat.VolumeUp: return "Volume + (P)";
            case Cheat.NextGate: return "Next gate >";
            case Cheat.ClearBestLap: return "Clear best lap";
            case Cheat.HideUi: return IsOn(cheat) ? "UI: hidden" : "UI: shown";
            default: return cheat.ToString();
        }
    }

    /// <summary>A switch is ON (green).</summary>
    public static bool IsOn(Cheat cheat)
    {
        if (instance == null)
            return false;
        switch (cheat)
        {
            case Cheat.HideUi: return hideUi;
            case Cheat.ComputerCar:
                CarControllerV2 c = FindFirstObjectByType<CarControllerV2>();
                return c != null && c.theAI != null && c.theAI.activeSelf;
            default: return false;
        }
    }

    /// <summary>The cheat can do something now; its button is grey while it cannot (2026-12-26 #DT-CHEATS3): in the logo's scene
    /// there is no car, no camera and no race music.</summary>
    public static bool CanDo(Cheat cheat)
    {
        if (!Ready)
            return false;
        RaceManager race = RaceManager.instance;
        switch (cheat)
        {
            case Cheat.HideUi:
            case Cheat.AIDifficulty: return true;
            case Cheat.ResetCar:
            case Cheat.NextGate: return race != null && !race.isStarting && !race.raceFinished;
            default: return race != null;
        }
    }

    public static void Do(Cheat cheat)
    {
        DeltaTimeCheatPanel p = instance;
        if (p == null || !CanDo(cheat))
            return;
        CarControllerV2 car = FindFirstObjectByType<CarControllerV2>();
        bool noRace = car == null || RaceManager.instance == null || RaceManager.instance.allCheckpoints == null
            || RaceManager.instance.allCheckpoints.Length == 0;
        // (2026-12-24 #DT-CHEATS2) After the last lap, or before GO, a gate gave a lap of 00:00.000 as the best one.
        if (!noRace && (cheat == Cheat.ResetCar || cheat == Cheat.NextGate))
        {
            if (RaceManager.instance.raceFinished) { p.Say("The race is over: Restart first."); return; }
            if (RaceManager.instance.isStarting) { p.Say("Wait for GO."); return; }
        }
        switch (cheat)
        {
            case Cheat.ResetCar:
                if (noRace) { p.Say("No race in this scene."); break; }
                car.ResetToTrack();
                p.Say("Car back on gate {0} of {1} (the last one passed), facing the road.",
                    car.LastGate + 1, RaceManager.instance.allCheckpoints.Length);
                break;
            case Cheat.NextGate:
                if (noRace) { p.Say("No race in this scene."); break; }
                int gate = car.nextCheckpoint;
                car.MarkLapAsCheated();   // (2026-12-25 #DT-BESTLAP1) this lap is not kept as the best one
                car.PlaceAtGate(gate);
                p.Say(gate == 0 ? "Car on the finish line: the lap ends (its time is not a real one: Clear best lap)."
                                : "Car on gate {0} of {1}: it counts as passed.", gate + 1, RaceManager.instance.allCheckpoints.Length);
                break;
            case Cheat.ClearBestLap:
                if (noRace) { p.Say("No race in this scene."); break; }
                car.ClearBestLap();
                p.Say("Best lap cleared: the next full lap sets it again.");
                break;
            case Cheat.ComputerCar:
                if (car == null || car.theAI == null) { p.Say("No computer car in this scene."); break; }
                car.SetComputerCar(!car.theAI.activeSelf, "F2 panel");
                p.Say(car.theAI.activeSelf ? "Computer car on: it drives the track by itself (as key I)." : "Computer car off.");
                break;
            case Cheat.NextCamera:
                CameraSwitcherV2 cams = CameraSwitcherV2.instance != null ? CameraSwitcherV2.instance : FindFirstObjectByType<CameraSwitcherV2>();
                if (cams == null || cams.cameras == null || cams.cameras.Length == 0) { p.Say("No camera switcher in this scene."); break; }
                cams.NextCamera();
                p.Say("Camera {0}: {1} of {2} (as key C).", cams.CurrentName, cams.currentCam + 1, cams.cameras.Length);
                break;
            case Cheat.AIDifficulty:
                DeltaTimeSettings.AIDifficulty next = DeltaTimeSettings.NextAIDifficulty(DeltaTimeSettings.AIDifficultyNow);
                DeltaTimeSettings.PickAIDifficulty(next);
                if (UIManager.instance != null) UIManager.instance.ShowAIDifficulty();
                GameDiagnostics.Event("AI", "Difficulty " + next + " (F2 panel)", p);
                p.Say("Computer car difficulty: {0} (also in the pause; remembered on this computer).", next);
                break;
            case Cheat.NextSong:
            case Cheat.VolumeDown:
            case Cheat.VolumeUp:
                MusicSwitcher music = FindFirstObjectByType<MusicSwitcher>();
                if (music == null) { p.Say("No music in this scene."); break; }
                if (cheat == Cheat.NextSong) { music.SwitchTrack(); p.Say("Next song (as key T)."); }
                else
                {
                    music.AdjustVolume(cheat == Cheat.VolumeUp ? music.volumeStep : -music.volumeStep);
                    p.Say("Music volume {0} (as key {1}).", music.MusicVolume.ToString("0.##", CultureInfo.InvariantCulture), cheat == Cheat.VolumeUp ? "P" : "O");
                }
                break;
            case Cheat.HideUi:
                p.SetHideUi(!hideUi);
                p.Say(hideUi ? "UI hidden. Close the panel with {0} for a clean shot." : "UI back.", CheatKeyName);
                break;
        }
    }

    /// <summary>Speed row: game speed (Time.timeScale).</summary>
    public static void PickSpeed(float value)
    {
        DeltaTimeCheatPanel p = instance;
        if (p == null || !Ready)
            return;
        CarControllerV2 car = FindFirstObjectByType<CarControllerV2>();
        if (car != null && value != speed) car.MarkLapAsCheated();   // (2026-12-26 #DT-BESTLAP2) a lap in slow motion was kept as the best one
        SetSpeed(value);
        p.Say("Game speed {0}.", SpeedLabel(value));
    }

    private void DrawScenesWindow()
    {
        float inner = WindowWidth - WindowStyle().padding.horizontal - 8f;
        GUILayout.BeginVertical(GUILayout.Width(inner));
        string[] names = SceneNames();
        _rowTip = SceneTip;
        for (int i = 0; i < names.Length; i += 2)
        {
            GUILayout.BeginHorizontal();
            for (int j = i; j < i + 2 && j < names.Length; j++)
            {
                if (Button(names[j]))
                    GoToScene(j, names[j]);
            }
            GUILayout.EndHorizontal();
        }
        _rowTip = null;
        GUILayout.EndVertical();
    }

    // ── What a button does, in a small box next to the mouse ─────────────────────────────────────────────────────
    // Every button notes its explanation while the mouse is over it. After the panel's boxes, OnGUI draws it in a box by the
    // mouse (Repaint only), outside the layout: the panel keeps its size. (2026-12-26 #CHEAT-HINT1) Not GUI.tooltip: in a build
    // Unity keeps the last one, and the hint went on beside the mouse with no button under it.
    [System.NonSerialized] string _hint;      // the explanation of the button under the mouse
    [System.NonSerialized] string _nextTip;   // the next Button's explanation (that Button takes it)
    [System.NonSerialized] string _rowTip;    // every Button of a row (speeds, the scene list) until cleared
    [System.NonSerialized] GUIStyle _hintStyle;
    [System.NonSerialized] Texture2D _hintBackground;

    string TakeTip()
    {
        string t = _nextTip ?? _rowTip ?? "";
        _nextTip = null;
        return t;
    }

    /// <summary>(#CHEAT-HINT1) Right after a button is drawn: its explanation, if the mouse is over it.</summary>
    void NoteHint(string tip)
    {
        if (Event.current.type == EventType.Repaint && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
            _hint = tip;
    }

    void DrawHintBox(float scale)
    {
        if (Event.current.type != EventType.Repaint)
            return;
        string tip = _hint;
        if (string.IsNullOrEmpty(tip))
            return;
        if (_hintStyle == null)
        {
            _hintBackground = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            _hintBackground.SetPixel(0, 0, new Color(0.17f, 0.18f, 0.23f, 0.97f));
            _hintBackground.Apply();
            _hintStyle = new GUIStyle(GUI.skin.label)
            {
                wordWrap = true,
                fontSize = 12,
                alignment = TextAnchor.UpperLeft,
                padding = new RectOffset(8, 8, 6, 6),
                margin = new RectOffset(0, 0, 0, 0),
            };
            _hintStyle.normal.background = _hintBackground;
            _hintStyle.normal.textColor = new Color(1f, 0.93f, 0.62f); // soft yellow, like the section headers
        }
        const float width = 260f;
        float height = _hintStyle.CalcHeight(new GUIContent(tip), width);
        float screenW = Screen.width / scale, screenH = Screen.height / scale;
        Vector2 mouse = Event.current.mousePosition;
        float x = Mathf.Clamp(mouse.x + 16f, 4f, Mathf.Max(4f, screenW - width - 4f));
        float y = mouse.y + 20f;
        if (y + height > screenH - 4f)
            y = Mathf.Max(4f, mouse.y - height - 8f);
        GUI.Label(new Rect(x, y, width, height), tip, _hintStyle);
    }

    private const string SpeedTip = "Game speed: x1 = normal, lower = slow motion, higher = fast forward. A lap driven at another speed is not kept as the best lap.";
    private const string ListTip = "Opens or closes the list of scenes on the right; a click on a scene loads it.";
    private const string SceneTip = "Loads this scene now.";

    /// <summary>What a cheat does, in one or two short lines (the panel's hover box and the Settings tooltips).</summary>
    public static string Explain(Cheat cheat)
    {
        switch (cheat)
        {
            case Cheat.ResetCar: return "Puts the car back on the last lap gate it passed, stopped and facing the road (as R does, without its 2 s wait). From go to the finish.";
            case Cheat.NextGate: return "Moves the car onto the next lap gate, facing the road: it counts as passed. On the finish line the lap ends (its time is not a real one, and it is not kept as the best lap). From go to the finish.";
            case Cheat.ClearBestLap: return "Clears the best lap time, the one kept between sessions too.";
            case Cheat.HideUi: return "Hides the HUD (lap, times, track name) for clean shots. Click again to show it.";
            case Cheat.ComputerCar: return "Switches the computer car on (it drives the track by itself, as key I) or off (key I cannot switch it off).";
            case Cheat.NextCamera: return "Changes to the next camera view, as key C. The button shows the view in use.";
            case Cheat.AIDifficulty: return "How the computer car drives: Easy (slower, careful in corners) > Normal > Hard (faster, braver). Same as the pause's AI button; remembered on this computer.";
            case Cheat.NextSong: return "Fades to the next music track, as key T.";
            case Cheat.VolumeDown: return "Music volume down one step, as key O; remembered on this computer.";
            case Cheat.VolumeUp: return "Music volume up one step, as key P; remembered on this computer.";
        }
        return "";
    }

    [System.NonSerialized] GUIStyle _statusStyle;

    GUIStyle StatusStyle()
    {
        if (_statusStyle == null)
            _statusStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
        return _statusStyle;
    }

    // The blank status line has the status label's side margins: GUILayout lines a column up on the smallest side
    // margin among its rows, so a margin-less blank row made every button grow after the first click.
    [System.NonSerialized] GUIStyle _emptyStatusStyle;

    GUIStyle EmptyStatusStyle()
    {
        if (_emptyStatusStyle == null)
        {
            RectOffset m = StatusStyle().margin;
            _emptyStatusStyle = new GUIStyle(GUIStyle.none) { margin = new RectOffset(m.left, m.right, 0, 0) };
        }
        return _emptyStatusStyle;
    }

    // A switch that is ON is the same button, recoloured bright green, with white bold text (same in every game).
    [System.NonSerialized] GUIStyle _onStyle;
    [System.NonSerialized] readonly List<Texture2D> _onTextures = new List<Texture2D>();
    static readonly Color OnGreen = new Color(0.22f, 0.72f, 0.32f, 1f);
    // The tint of the chosen speed and of "UI: HIDDEN": the same teal as the other games' panels.
    static readonly Color Selected = new Color(0.3f, 0.75f, 0.8f);

    // Every button has min 0 and the same max, so GUILayout splits a row into equal parts whatever the text says.
    private const float EqualSplit = 10000f;

    private bool Button(string label, bool on)
    {
        if (!on)
            return Button(label);
        if (_onStyle == null)
        {
            // The skin's own button picture recoloured green (a tint cannot brighten the dark grey skin button).
            GUIStyle skin = GUI.skin.button;
            _onStyle = new GUIStyle(skin)
            {
                fontSize = 12,
                clipping = TextClipping.Clip,
                fontStyle = FontStyle.Bold,
            };
            FitButton(_onStyle);
            SetGreen(_onStyle.normal, skin.normal);
            SetGreen(_onStyle.hover, skin.hover);
            SetGreen(_onStyle.active, skin.active);
            SetGreen(_onStyle.focused, skin.normal);
        }
        Color was = GUI.backgroundColor;
        GUI.backgroundColor = Color.white;   // a tint would darken the green
        string tip = TakeTip();
        bool clicked = GUILayout.Button(label, Narrowed(_onStyle), GUILayout.MinWidth(0f), GUILayout.MaxWidth(EqualSplit));
        NoteHint(tip);
        GUI.backgroundColor = was;
        return clicked;
    }

    void SetGreen(GUIStyleState to, GUIStyleState from)
    {
        to.background = Green(from.background);
#if UNITY_EDITOR // Editor-only property, see the window style
        Texture2D[] scaled = from.scaledBackgrounds;
        var greens = new Texture2D[scaled != null ? scaled.Length : 0];
        for (int i = 0; i < greens.Length; i++)
            greens[i] = Green(scaled[i]);
        to.scaledBackgrounds = greens;
#endif
        to.textColor = Color.white;
    }

    /// <summary>A green copy of a skin texture: same alpha (shape), brightness mapped onto OnGreen.</summary>
    Texture2D Green(Texture2D src)
    {
        if (src == null)
            return null;
        RenderTexture rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32);
        RenderTexture prev = RenderTexture.active;
        Graphics.Blit(src, rt);
        RenderTexture.active = rt;
        var tex = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = src.filterMode,
            wrapMode = TextureWrapMode.Clamp,
        };
        tex.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        Color[] px = tex.GetPixels();
        float max = 0.0001f;
        for (int i = 0; i < px.Length; i++)
            if (px[i].a > 0.5f && px[i].grayscale > max)
                max = px[i].grayscale;
        for (int i = 0; i < px.Length; i++)
        {
            float k = Mathf.Clamp01(px[i].grayscale / max);   // keeps the bevel: lighter edge, darker body
            px[i] = new Color(OnGreen.r * (0.55f + 0.45f * k), OnGreen.g * (0.55f + 0.45f * k),
                OnGreen.b * (0.55f + 0.45f * k), px[i].a);
        }
        tex.SetPixels(px);
        tex.Apply();
        _onTextures.Add(tex);
        return tex;
    }

    // The speed row has eight buttons: they use 2 px side padding so "x0.25" stays on one line.
    [System.NonSerialized] bool _narrowButtons;
    [System.NonSerialized] readonly Dictionary<GUIStyle, GUIStyle> _narrowStyles = new Dictionary<GUIStyle, GUIStyle>();
    GUIStyle Narrowed(GUIStyle s)
    {
        if (!_narrowButtons) return s;
        GUIStyle n;
        if (!_narrowStyles.TryGetValue(s, out n))
        {
            n = new GUIStyle(s) { padding = new RectOffset(2, 2, s.padding.top, s.padding.bottom) };
            _narrowStyles[s] = n;
        }
        return n;
    }

    private bool Button(string label)
    {
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 12, clipping = TextClipping.Clip };
            FitButton(buttonStyle);
        }
        // Min 0 / max EqualSplit: the buttons of a row get equal parts; a long label wraps onto a second line.
        string tip = TakeTip();
        bool clicked = GUILayout.Button(label, Narrowed(buttonStyle), GUILayout.MinWidth(0f), GUILayout.MaxWidth(EqualSplit));
        NoteHint(tip);
        return clicked;
    }

    // A label that does not fit goes on two lines instead of being cut; a one-line button is ButtonHeight tall.
    private void FitButton(GUIStyle s)
    {
        s.wordWrap = true;
        s.fixedHeight = 0f;
        s.stretchHeight = true;
        RectOffset p = s.padding;
        float text = s.CalcHeight(new GUIContent("Ag"), 1000f) - p.vertical;
        int pad = Mathf.Max(2, Mathf.RoundToInt((ButtonHeight - text) * 0.5f));
        s.padding = new RectOffset(p.left, p.right, pad, pad);
    }

    private void Header(string label)
    {
        if (headerStyle == null)
        {
            headerStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 17 };
            headerStyle.normal.textColor = new Color(1f, 0.82f, 0.3f);
        }
        if (!firstHeader) GUILayout.Space(8);
        firstHeader = false;
        GUILayout.Label(label, headerStyle);
    }

    /// <summary>The status line, also written to the log.</summary>
    private void Say(string template, params object[] args)
    {
        status = args.Length > 0 ? string.Format(template, args) : template;
        Log(status);
    }

    private static void Log(string message)
    {
        Debug.Log("[Cheats] " + message);
        GameDiagnostics.Event("Cheats", message);
    }

    // ── Speed ───────────────────────────────────────────────────────────────────────────

    private static void SetSpeed(float value)
    {
        speed = value;
        if (!RacePaused)   // paused (Esc): the speed waits for the race to go on
            Time.timeScale = value;
    }

    /// <summary>The race is paused (Esc, UIManager): time stays stopped.</summary>
    private static bool RacePaused { get { return UIManager.instance != null && UIManager.instance.isPaused; } }

    /// <summary>Something set time back to exactly 1 (a scene change, the end of a camera shake): put the picked speed back.</summary>
    private static void KeepSpeed()
    {
        if (speed != 1f && Time.timeScale == 1f && !RacePaused)
            SetSpeed(speed);
    }

    // ── Hide UI ─────────────────────────────────────────────────────────────────────────

    private void SetHideUi(bool value)
    {
        hideUi = value;
        if (value)
        {
            nextUiScan = 0f;
            HideCanvases();
        }
        else
            RestoreCanvases();
    }

    /// <summary>Every root screen-space canvas: overlay ones moved to a display nothing draws, camera ones switched
    /// off; RestoreCanvases puts back exactly that. </summary>
    private static void HideCanvases()
    {
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas c = canvases[i];
            if (c == null || !c.isRootCanvas)
                continue;
            if (c.renderMode == RenderMode.ScreenSpaceCamera)
            {
                if (c.enabled && !disabledCanvases.Contains(c))
                {
                    c.enabled = false;
                    disabledCanvases.Add(c);
                }
                continue;
            }
            if (c.renderMode != RenderMode.ScreenSpaceOverlay)
                continue;
            if (c.targetDisplay != HiddenDisplay && !movedCanvases.ContainsKey(c))
            {
                movedCanvases[c] = c.targetDisplay;
                c.targetDisplay = HiddenDisplay;
            }
        }
    }

    private static void RestoreCanvases()
    {
        foreach (KeyValuePair<Canvas, int> kv in movedCanvases)
            if (kv.Key != null && kv.Key.targetDisplay == HiddenDisplay)
                kv.Key.targetDisplay = kv.Value;
        movedCanvases.Clear();
        for (int i = 0; i < disabledCanvases.Count; i++)
            if (disabledCanvases[i] != null)
                disabledCanvases[i].enabled = true;
        disabledCanvases.Clear();
    }

    // ── Scenes ──────────────────────────────────────────────────────────────────────────

    private string[] SceneNames()
    {
        if (sceneNames != null)
            return sceneNames;
        int count = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        sceneNames = new string[count];
        for (int i = 0; i < count; i++)
            sceneNames[i] = System.IO.Path.GetFileNameWithoutExtension(
                UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i));
        return sceneNames;
    }

    /// <summary>Loads the scene and closes the panel, so it can be played at once.</summary>
    private void GoToScene(int buildIndex, string sceneName)
    {
        if (UIManager.instance != null) UIManager.instance.isPaused = false;   // the pause stays with the old scene
        AudioListener.pause = false;   // (2026-12-24 #DT-CHEATS2) from the pause, the next scene had no engine or hits
        Time.timeScale = speed;
        UnityEngine.SceneManagement.SceneManager.LoadScene(buildIndex);
        Say("Loading {0}.", sceneName);
        SetOpen(false);
    }
}
