using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// (2026-12-26 #DT-TOUCH1) The race with fingers, for a phone or tablet that plays the web build from itch.io.
/// Left thumb: a stick, or the two arrows if the player chose them in the pause (steer; the thumb slides from one to the
/// other without lifting). Right thumb: Accelerate
/// (big), Brake / Reverse (the S key: brakes, and goes backwards once stopped) and the Handbrake. Top right, one press
/// each: Pause, Camera, Reset Car, Next Song and Computer Car (the I key; it hides once the computer car is on).
/// <para>Every button does what its key does: the car, the camera, the music and the pause ask here as well as Rewired
/// (<see cref="Axis"/>, <see cref="Held"/>, <see cref="Down"/>), so nothing else needs code of its own.</para>
/// <para>With a mouse, keys or a gamepad nothing here does anything: a finger has to touch the screen first (or the game
/// runs on a phone), and a key or the gamepad hides the buttons until the next finger. DeltaTime Settings ▸ Touch
/// Controls turns it all off.</para>
/// <para>The browser also reports a finger as the left mouse button, which is the Brake here (the right one the Handbrake):
/// while fingers play, the mouse maps of the input are off, so a thumb on Accelerate does not brake too.</para>
/// <para>While the buttons show: the LAP counter moves under BEST LAP and the song name above the right thumb (Make Room),
/// and the pause's controls list shows the finger list (a phone or tablet has no Controls button since #PHONE-NOCONTROLS1, so
/// only a computer with a touch screen sees it). Everything goes back when they hide.</para>
/// <para>(2026-12-26 #AUTO-PAUSE1) A finger that was down when the page was hidden counts again only when it touches again.</para>
/// The buttons are in Stage 01, "Touch Controls" (made once by Editor/DeltaTimeTouchControlsBuilder): places, sizes and
/// colours are changed there. Pictures: Assets/Touch Controls.
/// </summary>
[AddComponentMenu("DeltaTime/Touch Controls")]
public class DeltaTimeTouchControls : MonoBehaviour
{
    public enum Job { SteerLeft, SteerRight, Accelerate, BrakeAndReverse, Handbrake, Pause, Camera, ResetCar, NextSong, ComputerCar }

    [Serializable]
    public class TouchButton
    {
        [Tooltip("What the button does.")]
        public Job job;
        [Tooltip("Its place on the screen: what a finger has to touch (Finger Reach adds a margin).")]
        public RectTransform area;
        [Tooltip("Its picture: it takes the colours below.")]
        public Graphic picture;
    }

    [Serializable]
    public class MakeRoom
    {
        [Tooltip("A piece of the HUD that sits where a thumb goes.")]
        public RectTransform target;
        [Tooltip("Its anchor (min and max) while the buttons show.")]
        public Vector2 touchAnchor;
        [Tooltip("Its position from that anchor while the buttons show.")]
        public Vector2 touchPosition;
        [NonSerialized] public Vector2 anchorMin, anchorMax, position;
        [NonSerialized] public bool saved;
    }

    [Tooltip("The object with all the buttons. On only while the race is driven with fingers.")]
    public GameObject buttonsRoot;
    [Tooltip("The buttons.")]
    public TouchButton[] buttons = new TouchButton[0];
    [Tooltip("How far from a button (units of this canvas, 1080 = the height of the screen) a finger still counts as on it.")]
    [Min(0f)] public float fingerReach = 40f;
    [Tooltip("Colour of a button at rest.")]
    public Color restColor = new Color(1f, 1f, 1f, 0.55f);
    [Tooltip("Colour of a button with a finger on it.")]
    public Color pressedColor = Color.white;

    [Header("Make Room")]
    [Tooltip("HUD pieces moved out of the thumbs' way while the buttons show (the LAP counter, the song name); back when they hide.")]
    public MakeRoom[] makeRoom = new MakeRoom[0];

    [Header("Controls list")]
    [Tooltip("The text of the pause's controls list (CONTROLS button). While fingers play it shows Finger List instead.")]
    public TMPro.TMP_Text controlsListText;
    [Tooltip("The controls list for fingers.")]
    [TextArea(4, 20)] public string fingerList = "";

    const int Jobs = 10;
    const float MouseEchoSeconds = 0.3f;   // the browser also reports the first finger as the left mouse button

    enum Side { None, Steer, Pedals }

    static DeltaTimeTouchControls s_active;
    static bool s_fingerSeen;
    static float s_lastFinger = float.NegativeInfinity;
    static double s_lastFingerRewired = double.NegativeInfinity;
    static bool s_mouseMapsOff;
    static bool s_touched;   // a finger touched the screen, with Touch Controls on or off
    static readonly HashSet<int> s_forgotten = new HashSet<int>();

    readonly Dictionary<int, Side> _owners = new Dictionary<int, Side>();
    readonly bool[] _held = new bool[Jobs];
    readonly bool[] _down = new bool[Jobs];
    readonly bool[] _was = new bool[Jobs];
    readonly Vector3[] _corners = new Vector3[4];
    int _readFrame = -1;
    bool _shown;
    string _keysList;
    CarControllerV2 _car;
    float _nextFind;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        s_active = null;
        s_fingerSeen = false;
        s_lastFinger = float.NegativeInfinity;
        s_lastFingerRewired = double.NegativeInfinity;
        s_mouseMapsOff = false;
        s_touched = false;
        s_forgotten.Clear();
    }

    static bool Allowed => DeltaTimeSettings.TouchControlsOn;

    /// <summary>The game is played with fingers: it runs on a phone or tablet, or a finger has touched the screen.</summary>
    public static bool InUse
    {
        get
        {
            if (!Allowed)
                return false;
            SeeFingers();
            return s_fingerSeen || Application.isMobilePlatform;
        }
    }

    /// <summary>Fingers are what is being played with now: no key or gamepad was used after the last finger.</summary>
    public static bool FingersNow
    {
        get
        {
            if (!InUse)
                return false;
            if (!ReInput.isReady)
                return true;
            Controller c = ReInput.controllers.GetLastActiveController();
            if (c == null)
                return true;
            // (2026-12-30 #REVIEW-PHONE1) The browser reports a finger as the mouse, so the mouse is a finger: always on a phone or
            // tablet, and elsewhere (a computer with a touch screen) only as the echo of a finger. A real mouse used after a finger
            // is a mouse again: it kept the buttons on the screen and its own Brake off until a key was pressed.
            if (c.type == ControllerType.Mouse)
                return OnPhoneOrTablet || double.IsNegativeInfinity(s_lastFingerRewired)
                    || c.GetLastTimeActive() <= s_lastFingerRewired + MouseEchoSeconds;
            // A phone before its first finger (the start countdown): the keyboard counts only if a key was really pressed.
            if (double.IsNegativeInfinity(s_lastFingerRewired))
                return c.GetLastTimeActive() <= 0.0;
            return c.GetLastTimeActive() < s_lastFingerRewired;
        }
    }

    /// <summary>A finger is on the screen, or left it a moment ago: a "mouse button" now is that finger.</summary>
    public static bool MouseIsAFinger
    {
        get
        {
            if (!Allowed)
                return false;
            SeeFingers();
            return Time.unscaledTime - s_lastFinger < MouseEchoSeconds;
        }
    }

    /// <summary>(#AUTO-PAUSE1) A phone or a tablet. An iPad says it is a Mac: a Mac with fingers on its screen is one. A Windows
    /// computer with a touch screen is not.</summary>
    public static bool OnPhoneOrTablet => Application.isMobilePlatform || (s_touched && SystemInfo.operatingSystem.Contains("Mac"));

    /// <summary>(#AUTO-PAUSE1) Every frame, in every scene: was there ever a finger?</summary>
    public static void NoteFingers()
    {
        if (!s_touched && Input.touchCount > 0)
            s_touched = true;
    }

    /// <summary>(#AUTO-PAUSE1) The page was hidden: the browser may never tell that these fingers left.</summary>
    public static void ForgetFingers()
    {
        for (int i = 0; i < Input.touchCount; i++)
            s_forgotten.Add(Input.GetTouch(i).fingerId);
    }

    /// <summary>The fingers on the screen, without the forgotten ones. A forgotten one counts again when it touches again.</summary>
    static int FingerCount()
    {
        int count = Input.touchCount;
        if (s_forgotten.Count == 0)
            return count;
        if (count == 0)
        {
            s_forgotten.Clear();
            return 0;
        }
        int counted = 0;
        for (int i = 0; i < count; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began)
                s_forgotten.Remove(touch.fingerId);
            if (!s_forgotten.Contains(touch.fingerId))
                counted++;
        }
        return counted;
    }

    static void SeeFingers()
    {
        if (FingerCount() == 0)
            return;
        s_fingerSeen = true;
        s_lastFinger = Time.unscaledTime;
        if (ReInput.isReady)
            s_lastFingerRewired = ReInput.time.unscaledTime;
    }

    /// <summary>What the fingers add to a Rewired axis: "Vertical" (Accelerate +1, Brake / Reverse -1) or "Horizontal" (the arrows).</summary>
    public static float Axis(string action)
    {
        if (s_active == null)
            return 0f;
        s_active.Read();
        bool[] h = s_active._held;
        switch (action)
        {
            case "Vertical": return (h[(int)Job.Accelerate] ? 1f : 0f) - (h[(int)Job.BrakeAndReverse] ? 1f : 0f);
            case "Horizontal": return s_active._stick.Held ? s_active._stick.Across : (h[(int)Job.SteerRight] ? 1f : 0f) - (h[(int)Job.SteerLeft] ? 1f : 0f);
            default: return 0f;
        }
    }

    /// <summary>The button of this Rewired action is held by a finger.</summary>
    public static bool Held(string action) => Ask(action, false);

    /// <summary>A finger pressed the button of this Rewired action this frame ("Pause" = the Esc key).</summary>
    public static bool Down(string action) => Ask(action, true);

    static bool Ask(string action, bool down)
    {
        if (s_active == null)
            return false;
        s_active.Read();
        bool[] state = down ? s_active._down : s_active._held;
        switch (action)
        {
            case "Handbrake": return state[(int)Job.Handbrake];
            case "Pause": return state[(int)Job.Pause];
            case "Camera Switcher": return state[(int)Job.Camera];
            case "Reset": return state[(int)Job.ResetCar];
            case "Switch Track": return state[(int)Job.NextSong];
            case "Enable AI": return state[(int)Job.ComputerCar];
            default: return false;
        }
    }

    /// <summary>The pause can offer VIBRATION here: not on a phone played with fingers whose browser cannot vibrate (an iPhone).</summary>
    public static bool VibrationCanBeOffered => OnPhoneOrTablet ? PhoneCan()   // (2026-12-28 #VIBRATE3) whatever was used last
        : !FingersNow || SharedToolsProjectRuntime.Vibration == GameVibration.Mode.GamepadOnly || PhoneCan();

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern int GameVibrationPhoneCan();
    static bool PhoneCan() => GameVibrationPhoneCan() != 0;
#else
    static bool PhoneCan() => Application.isMobilePlatform;
#endif

    // (2026-12-28 #TOUCH-UPRIGHT1) A phone held upright: the buttons grow to a thumb's size, on the black under the picture. Lying
    // down they stay as drawn.
    readonly GameTouchFit _fit = new GameTouchFit { MostUpright = 1.45f };

    // (2026-12-28 #TOUCH-STICK1) A stick instead of the two arrows, if the player chose it in the pause.
    readonly GameTouchStick _stick = new GameTouchStick();
    TouchButton _leftArrow, _rightArrow;

    void FindArrows()
    {
        foreach (TouchButton button in buttons)
        {
            if (button == null)
                continue;
            if (button.job == Job.SteerLeft)
                _leftArrow = button;
            else if (button.job == Job.SteerRight)
                _rightArrow = button;
        }
        if (buttonsRoot != null)
            _stick.Build(buttonsRoot.transform);
    }

    static Sprite PictureOf(TouchButton button)
    {
        var image = button != null ? button.picture as Image : null;
        return image != null ? image.sprite : null;
    }

    bool StickOn => GameTouchStick.Chosen && _leftArrow != null && _rightArrow != null;

    void KeepStick()
    {
        bool on = StickOn;
        _stick.Show(on);
        if (on)
            _stick.RestOver(_leftArrow.area, _rightArrow.area);
        if (_leftArrow != null && _leftArrow.picture != null)
            _leftArrow.picture.enabled = !on;
        if (_rightArrow != null && _rightArrow.picture != null)
            _rightArrow.picture.enabled = !on;
    }

    /// <summary>With the stick a thumb need not find it: anywhere on the left, under the HUD.</summary>
    static bool InStickZone(Vector2 point) => point.x < Screen.width * 0.4f && point.y < Screen.height * 0.6f;

    void Awake()
    {
        FindArrows();
        foreach (TouchButton button in buttons)
            if (button != null)
                _fit.Add(button.area);
    }

    void OnEnable()
    {
        s_active = this;
        Show(false);
    }

    void OnDisable()
    {
        if (s_active == this)
            s_active = null;
        Show(false);
    }

    void Update()
    {
        Read();
        if (_shown)
        {
            Paint();
            _stick.Paint(restColor, pressedColor);
        }
        ShowControlsList();
    }

    bool Wanted()
    {
        if (!FingersNow || DeltaTimeCheatPanel.BlocksGameInput)
            return false;
        bool paused = UIManager.instance != null && UIManager.instance.isPaused && !UIManager.instance.IsCounting;   // (2026-12-30 #RESUME-TOUCH1) the buttons are back as the count after the pause starts: the thumbs are in place when it ends
        bool over = RaceManager.instance != null && RaceManager.instance.raceFinished;
        return !paused && !over;
    }

    void Show(bool on)
    {
        _shown = on;
        if (buttonsRoot != null && buttonsRoot.activeSelf != on)
            buttonsRoot.SetActive(on);
        MoveHud(on);
        if (on)
            return;
        Array.Clear(_held, 0, Jobs);
        Array.Clear(_down, 0, Jobs);
        _owners.Clear();
        _stick.Release();
    }

    void MoveHud(bool touch)
    {
        foreach (MakeRoom m in makeRoom)
        {
            if (m == null || m.target == null)
                continue;
            if (!m.saved)
            {
                m.anchorMin = m.target.anchorMin;
                m.anchorMax = m.target.anchorMax;
                m.position = m.target.anchoredPosition;
                m.saved = true;
            }
            m.target.anchorMin = touch ? m.touchAnchor : m.anchorMin;
            m.target.anchorMax = touch ? m.touchAnchor : m.anchorMax;
            m.target.anchoredPosition = touch ? m.touchPosition : m.position;
        }
    }

    void ShowControlsList()
    {
        if (controlsListText == null || string.IsNullOrEmpty(fingerList) || !controlsListText.gameObject.activeInHierarchy)
            return;
        if (_keysList == null)
            _keysList = controlsListText.text;
        string wanted = FingersNow ? fingerList : _keysList;
        if (controlsListText.text != wanted)
            controlsListText.text = wanted;
    }

    /// <summary>Once a frame: which buttons have a finger on them.</summary>
    void Read()
    {
        if (_readFrame == Time.frameCount)
            return;
        _readFrame = Time.frameCount;
        MouseMapsFollowFingers();
        bool on = Wanted();
        if (on != _shown)
            Show(on);
        if (!on)
            return;
        _fit.Keep(0f);
        KeepStick();
        RefreshComputerCarButton();

        Array.Copy(_held, _was, Jobs);
        Array.Clear(_held, 0, Jobs);
        Array.Clear(_down, 0, Jobs);
        if (FingerCount() == 0)
            _owners.Clear();
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (s_forgotten.Contains(touch.fingerId))
                continue;
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                _owners.Remove(touch.fingerId);
                continue;
            }
            if (touch.phase == TouchPhase.Began || !_owners.TryGetValue(touch.fingerId, out Side side))
            {
                TouchButton first = Nearest(touch.position, Side.None, fingerReach);
                side = first != null ? SideOf(first.job) : StickOn && InStickZone(touch.position) ? Side.Steer : Side.None;
                _owners[touch.fingerId] = side;
                if (first != null && side == Side.None && touch.phase == TouchPhase.Began)
                    _down[(int)first.job] = true;   // the top row: one press each, never held
            }
            if (side == Side.None)
                continue;
            if (side == Side.Steer && StickOn)
            {
                _stick.Follow(touch.fingerId, touch.position);
                continue;
            }
            // A thumb drifts without looking: it keeps the nearest button of its own side.
            TouchButton now = Nearest(touch.position, side, side == Side.Steer ? float.MaxValue : fingerReach * 4f);
            if (now != null)
                _held[(int)now.job] = true;
        }
        _stick.EndOfFingers();
        for (int i = 0; i < Jobs; i++)
            _down[i] |= _held[i] && !_was[i];
    }

    /// <summary>The mouse buttons (Brake, Handbrake) are off while fingers play: the browser reports every finger as a click.</summary>
    static void MouseMapsFollowFingers()
    {
        if (!ReInput.isReady)
            return;
        bool off = FingersNow;
        if (off == s_mouseMapsOff)
            return;
        s_mouseMapsOff = off;
        foreach (Player p in ReInput.players.Players)
            foreach (ControllerMap map in p.controllers.maps.GetAllMaps(ControllerType.Mouse))
                map.enabled = !off;
        GameDiagnostics.Event("Touch", off ? "Fingers: buttons on, mouse buttons off" : "Keys or gamepad: buttons off, mouse buttons on");
    }

    void RefreshComputerCarButton()
    {
        if (_car == null && Time.unscaledTime >= _nextFind)
        {
            _nextFind = Time.unscaledTime + 0.5f;
            _car = FindFirstObjectByType<CarControllerV2>();
        }
        bool offer = _car != null && _car.theAI != null && !_car.theAI.activeSelf;
        foreach (TouchButton b in buttons)
            if (b != null && b.job == Job.ComputerCar && b.area != null && b.area.gameObject.activeSelf != offer)
                b.area.gameObject.SetActive(offer);
    }

    static Side SideOf(Job job)
    {
        switch (job)
        {
            case Job.SteerLeft:
            case Job.SteerRight: return Side.Steer;
            case Job.Accelerate:
            case Job.BrakeAndReverse:
            case Job.Handbrake: return Side.Pedals;
            default: return Side.None;
        }
    }

    /// <summary>The nearest button to the point within the reach (canvas units). Side.None = of any side.</summary>
    TouchButton Nearest(Vector2 point, Side side, float reach)
    {
        TouchButton best = null;
        float bestDistance = reach;
        for (int i = 0; i < buttons.Length; i++)
        {
            TouchButton button = buttons[i];
            if (button == null || button.area == null || !button.area.gameObject.activeInHierarchy || (side != Side.None && SideOf(button.job) != side))
                continue;
            button.area.GetWorldCorners(_corners);   // an overlay canvas: pixels of the screen
            float unit = Mathf.Max(0.001f, button.area.lossyScale.y);
            var gap = new Vector2(Mathf.Max(_corners[0].x - point.x, point.x - _corners[2].x, 0f),
                Mathf.Max(_corners[0].y - point.y, point.y - _corners[2].y, 0f));
            float distance = gap.magnitude / unit;
            if (distance > bestDistance || (best != null && distance >= bestDistance))
                continue;
            best = button;
            bestDistance = distance;
        }
        return best;
    }

    void Paint()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            TouchButton button = buttons[i];
            if (button != null && button.picture != null)
                button.picture.color = _held[(int)button.job] || _down[(int)button.job] ? pressedColor : restColor;
        }
    }
}
