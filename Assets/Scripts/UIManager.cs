using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Holds the race HUD texts and screens (lap, lap time, best lap, position, countdown, GO, pause, results) and pauses /
/// resumes the race with Esc (time scale 0) unless the cheat panel is open or the race is over. The buttons of the
/// pause and results screens call ResumeRace / RestartRace / ExitRace (2026-12-19 #DT-RACEEND1). Other scripts reach it
/// through UIManager.instance. In Stage 01 on "UI".
/// (2026-12-25 #RESUME-CD1) Resume and Esc count down first (Settings > Resume Countdown, 1 second) with the race still stopped.
/// (2026-12-26 #AUTO-PAUSE1) In a browser, on a phone or tablet: a page that was hidden (a call, another app or tab, a locked
/// screen) comes back with the pause open. Settings > Touch Controls > Pause When Hidden.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("UI Text References")]
    [Tooltip("Shows the player car's lap number.")]
    public TMP_Text lapCounterText;
    [Tooltip("Shows the running lap time (00:00.000, minutes:seconds.thousandths).")]
    public TMP_Text currentLapTimeText;
    [Tooltip("Shows the best lap time (00:00.000), kept between sessions, updated at the end of each lap; --:--.--- until the first full lap.")]
    public TMP_Text bestLapTimeText;
    [Tooltip("Shows the race position (position/cars); only written while rivals are on (RaceManager).")]
    public TMP_Text positionText;
    [Tooltip("Shows the start countdown numbers, and the ones after the pause (#RESUME-CD1); hidden when the countdown reaches 0.")]
    public TMP_Text countDownText;
    [Tooltip("Switched on when the countdown reaches 0 (GO); DisableOverTime on it hides it again.")]
    public TMP_Text goText;
    [Tooltip("(#DT-RACEEND1) On the results screen: the total race time and the best lap.")]
    public TMP_Text raceResultText;

    [Header("UI Game Object References")]
    [Tooltip("(#DT-RACEEND1) Shown when the race is over (Race Manager > Total Laps), with Restart and Exit.")]
    public GameObject resultsScreen;
    [Tooltip("Shown while the race is paused (Esc).")]
    public GameObject pauseScreen;
    [Tooltip("Hidden on the results screen (one track only: nothing to unlock).")]
    public GameObject trackUnlockedMessage;
    [Tooltip("(#DT-RACEEND1) Button selected on the results screen, for keyboard / gamepad (Restart); 0.6 s after it opens (#DT-RESULTS1).")]
    public Button resultsFirstButton;
    [Tooltip("(#DT-RACEEND1) Button selected when the pause opens, for keyboard / gamepad (Resume).")]
    public Button pauseFirstButton;

    [Header("Pause Options (#DT-SOUND2, #DT-AI3)")]
    [Tooltip("Pause slider: the music volume (0-1), the same as O / P; remembered between sessions.")]
    public Slider musicSlider;
    [Tooltip("Pause slider: the sound effects volume (engine, tyres, crashes: the mixer's SFX group), 0-1; remembered between sessions.")]
    public Slider sfxSlider;
    [Tooltip("The mixer whose exposed parameter Sfx Parameter is the SFX group's volume (Main Mixer).")]
    public AudioMixer mixer;
    [Tooltip("Name of the exposed mixer parameter for the SFX group's volume, in dB.")]
    public string sfxParameter = "SFX Volume";
    [Tooltip("Pause button text that shows the computer car's difficulty (AI: EASY / NORMAL / HARD); the button changes it.")]
    public TMP_Text aiDifficultyText;
    [Tooltip("(#VIBRATE2) Pause button text: VIBRATION: ON / OFF. The button is hidden while Settings > Vibration is Off.")]
    public TMP_Text vibrationText;
    [Tooltip("(#VSYNC1) Pause button text: VSYNC: ON / OFF. The button is hidden on the web, where the page always follows the screen.")]
    public TMP_Text vSyncText;
    [Tooltip("(#DT-KEYS2) The controls list (the game's keys), shown by the pause's CONTROLS button; BACK or Esc closes it.")]
    public GameObject controlsPanel;
    [Tooltip("(#DT-KEYS2) The pause's CONTROLS button (selected again when the list closes).")]
    public Button controlsButton;
    [Tooltip("(#DT-KEYS2) The list's BACK button (selected when it opens).")]
    public Button controlsBackButton;
    [Tooltip("(#DT-KEYS2) The pause buttons and sliders, hidden while the list is shown.")]
    public GameObject pauseButtons;

    /// <summary>(#DT-SOUND2) Where the player's effects volume is kept between sessions.</summary>
    public const string SfxKey = "DeltaTime.SfxVolume";

    [Header("Pause keys (#DT-PAUSE3)")]
    [Tooltip("(#DT-PAUSE3) Keyboard key that pauses and resumes (Esc also leaves the controls list).")]
    public KeyCode pauseKey = KeyCode.Escape;
    [Tooltip("(#DT-PAUSE5) The gamepad's Menu / Options (Start) button pauses and resumes, on any pad Rewired knows as a gamepad "
        + "(Xbox, PlayStation and others). The Computer car moved from that button to Y / Triangle.")]
    public bool padPause = true;

    [Header("Game Paused?")]
    [Tooltip("Runtime: on while the race is paused with Esc; the time scale is 0 then (read only, set by the game).")]
    public bool isPaused;

    /// <summary>(2026-12-24 #DT-CAMKEY1) The pause or the results are on the screen: the gamepad's A presses their buttons.</summary>
    public static bool MenuUp
    {
        get { return (instance != null && instance.isPaused) || (RaceManager.instance != null && RaceManager.instance.raceFinished); }
    }

    // (2026-12-24 #DT-SAVE1) The volumes are written to disk half a second after the last change (a slider changes them
    // many times a second); a crash or a closed web tab lost them before.
    const float SaveDelay = 0.5f;
    float saveAt = -1f;

    /// <summary>(#DT-SAVE1) A volume changed: PlayerPrefs.Save in half a second (real time).</summary>
    public void SaveSoon() { saveAt = Time.unscaledTime + SaveDelay; }

    void SaveNow()
    {
        if (saveAt < 0f) return;
        saveAt = -1f;
        PlayerPrefs.Save();
    }

    // (2026-12-24 #DT-RESULTS1) A press meant for the race, as the last lap ends, pressed Restart or moved the choice: the
    // keys and the gamepad wait this long on the results screen. The mouse does not.
    const float ResultsKeysWait = 0.6f;

    System.Collections.IEnumerator SelectResultsButton()
    {
        EventSystem es = EventSystem.current;
        Select(null);
        waitLetGo = false;
        if (es != null) es.sendNavigationEvents = false;
        // (2026-12-30 #REVIEW-PHONE1) Fingers wait too: Restart is under the left thumb's stick, and a thumb that came down as
        // the last lap ended pressed it. The mouse still does not wait.
        CanvasGroup fingersWait = null;
        if (resultsScreen != null && DeltaTimeTouchControls.FingersNow)
        {
            fingersWait = resultsScreen.GetComponent<CanvasGroup>();
            if (fingersWait == null) fingersWait = resultsScreen.AddComponent<CanvasGroup>();
            fingersWait.blocksRaycasts = false;
        }
        yield return new WaitForSecondsRealtime(ResultsKeysWait);
        if (fingersWait != null) fingersWait.blocksRaycasts = true;
        letGoFrames = 0;
        waitLetGo = true;   // (#DT-MENUSTICK1) the keys and the gamepad come back once let go
        if (es == null || es.currentSelectedGameObject == null)   // the mouse may be on a button already
            Select(resultsFirstButton);
    }

    // (2026-12-26 #DT-MENUSTICK1) A stick or a key that is held as a menu opens (steering, W) moved the choice off RESUME at once, and
    // A left the game: the menus follow what is only held too. No keys or gamepad for the menu until all is let go. The mouse and the
    // fingers do not wait. The same when the F2 panel closes over a menu.
    const int LetGoFrames = 3;   // the Input System needs a frame to see what is held
    bool waitLetGo;
    int letGoFrames;

    void HoldMenuKeys()
    {
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = false;
        waitLetGo = true;
        letGoFrames = 0;
    }

    void ReleaseMenuKeys()
    {
        if (DeltaTimeCheatPanel.BlocksGameInput && MenuUp && !waitLetGo && EventSystem.current != null && EventSystem.current.sendNavigationEvents)
            HoldMenuKeys();
        if (!waitLetGo || DeltaTimeCheatPanel.BlocksGameInput) return;
        letGoFrames = MenuKeyHeld() ? 0 : letGoFrames + 1;
        if (letGoFrames < LetGoFrames) return;
        waitLetGo = false;
        letGoFrames = 0;
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = true;
    }

    static bool MenuKeyHeld()
    {
        InputSystemUIInputModule ui = EventSystem.current != null ? EventSystem.current.currentInputModule as InputSystemUIInputModule : null;
        if (ui == null) return false;
        return (ui.move != null && ui.move.action.ReadValue<Vector2>().sqrMagnitude > 0.04f)
            || (ui.submit != null && ui.submit.action.IsPressed());
    }

    void OnDestroy()
    {
        // (#DT-PAUSE4) AudioListener.pause outlives the scene and Play mode: never leave it on.
        // (2026-12-26 #DT-FREEZE1) Nor the time at 0: a pause in the very frame of a scene change left the next scene frozen.
        if (isPaused)
        {
            AudioListener.pause = false;
            Time.timeScale = 1f;
        }
        SaveNow();
    }

    private void Awake()
    {
        instance = this;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    // (2026-12-26 #AUTO-PAUSE1) The page says if it was hidden since the last question (Plugins/WebGL/GamePageHidden.jslib). It is
    // asked at the very start of every frame, in every scene: before Unity counts the time (the first frame after a hide is worth
    // up to a third of a second, and the car would drive on that long), and so that a hide in the logo does not pause the race.
    [System.Runtime.InteropServices.DllImport("__Internal")] private static extern int GamePageWasHidden();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void WatchPage()
    {
        PlayerLoopSystem loop = PlayerLoop.GetCurrentPlayerLoop();
        var steps = new System.Collections.Generic.List<PlayerLoopSystem>(loop.subSystemList);
        steps.Insert(0, new PlayerLoopSystem { type = typeof(UIManager), updateDelegate = AskPage });
        loop.subSystemList = steps.ToArray();
        PlayerLoop.SetPlayerLoop(loop);
    }

    private static void AskPage()
    {
        DeltaTimeTouchControls.NoteFingers();
        if (GamePageWasHidden() == 0)
            return;
        DeltaTimeTouchControls.ForgetFingers();
        // In the count after Resume: the menu again, as Esc. With the pause open, on the results or while leaving: nothing. The
        // cheat panel does not stop it: the pause waits behind.
        if (instance == null || instance.leaving || (instance.isPaused && !instance.counting)
            || RaceManager.instance == null || RaceManager.instance.raceFinished
            || !DeltaTimeSettings.PauseWhenHiddenOn || !DeltaTimeTouchControls.OnPhoneOrTablet)
            return;
        GameDiagnostics.Event("Race", "The page was hidden", instance);
        instance.PauseUnpause();
    }
#endif

    void Start()
    {
        // (#DT-SOUND2) The player's last volumes (PlayerPrefs) onto the mixer and the sliders.
        ApplySfx(PlayerPrefs.GetFloat(SfxKey, 1f));
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SfxKey, 1f));
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(MusicSwitcher.VolumeKey, 1f));
        ShowAIDifficulty();
        ShowSwitches();
        DeltaTimeCheatPanel.WaitForLetGo();   // (#CHEAT-HELD1) the button that skipped the logo is not a press here
        // (2026-12-28 #MENU-PRESS1, #MENU-BLINK1) A press is seen before it does its action; Restart and Exit blink while the sound lasts.
        // (#MENU-BLINK2) The switches, which stay where they are, change at once and blink.
        foreach (Button button in transform.root.GetComponentsInChildren<Button>(true))
        {
            string action = button.onClick.GetPersistentEventCount() > 0 ? button.onClick.GetPersistentMethodName(0) : "Toggle";
            Button pressed = button;
            if (!action.StartsWith("Toggle") && action != "NextAIDifficulty")
                GameButtonPress.Hold(button, UISounds.ConfirmSeconds, "RestartRace", "ExitRace");
            else
                button.onClick.AddListener(() => GameButtonPress.Blink(pressed));
        }
    }

    /// <summary>(#DT-SOUND2) Music slider: the music volume, as O / P.</summary>
    public void SetMusicVolume(float value)
    {
        MusicSwitcher music = FindFirstObjectByType<MusicSwitcher>();
        if (music != null) music.SetVolume(value);
        else { PlayerPrefs.SetFloat(MusicSwitcher.VolumeKey, Mathf.Clamp01(value)); SaveSoon(); }
    }

    /// <summary>(#DT-SOUND2) The music volume changed (O / P, the cheat panel): the slider follows.</summary>
    public void ShowMusicVolume(float value)
    {
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(value);
    }

    /// <summary>(#DT-SOUND2) SFX slider: the sound effects volume (the mixer's SFX group).</summary>
    public void SetSfxVolume(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxKey, value);
        SaveSoon();
        ApplySfx(value);
    }

    void ApplySfx(float value)
    {
        if (mixer != null)
            mixer.SetFloat(sfxParameter, value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f);
    }

    /// <summary>(#DT-AI3) Pause button: the next difficulty for the computer car (remembered).</summary>
    public void NextAIDifficulty()
    {
        DeltaTimeSettings.AIDifficulty next = DeltaTimeSettings.NextAIDifficulty(DeltaTimeSettings.AIDifficultyNow);
        DeltaTimeSettings.PickAIDifficulty(next);
        ShowAIDifficulty();
        GameDiagnostics.Event("AI", "Difficulty " + next + " (pause)", this);
    }

    /// <summary>(#VIBRATE2) Pause button: vibration on or off (remembered).</summary>
    public void ToggleVibration()
    {
        GameVibration.On = !GameVibration.On;
        ShowSwitches();
    }

    /// <summary>(#VSYNC1) Pause button: vertical sync on or off (remembered).</summary>
    public void ToggleVSync()
    {
        GameVSync.On = !GameVSync.On;
        ShowSwitches();
    }

    /// <summary>(#VIBRATE2, #VSYNC1) Writes both options on their buttons, and hides the ones this machine cannot use.</summary>
    void ShowSwitches()
    {
        if (vibrationText != null)
        {
            vibrationText.text = "VIBRATION: " + (GameVibration.On ? "ON" : "OFF");
            vibrationText.transform.parent.gameObject.SetActive(GameVibration.CanBeOffered && DeltaTimeTouchControls.VibrationCanBeOffered);   // (#DT-TOUCH1) not on an iPhone played with fingers
        }
        if (vSyncText != null)
        {
            vSyncText.text = "VSYNC: " + (GameVSync.On ? "ON" : "OFF");
            vSyncText.transform.parent.gameObject.SetActive(GameVSync.CanBeOffered);
        }
        ShowSteer();
    }

    // (2026-12-28 #TOUCH-SWAP1) On a phone or a tablet, one more row under AI, a copy of it: it changes the arrows for the stick and says
    // which one is on.
    TMP_Text steerText;

    void ShowSteer()
    {
        if (!DeltaTimeTouchControls.OnPhoneOrTablet || aiDifficultyText == null) return;
        if (steerText == null)
        {
            Transform row = aiDifficultyText.transform.parent, steer = Instantiate(row, row.parent);
            steer.name = "Steer Button";
            steer.SetSiblingIndex(row.GetSiblingIndex() + 1);
            steerText = steer.GetComponentInChildren<TMP_Text>(true);
            Button button = steer.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();   // not the AI's
            button.onClick.AddListener(() => { GameTouchStick.Swap(); ShowSteer(); GameButtonPress.Blink(button); });
        }
        steerText.text = "STEER: " + (GameTouchStick.Chosen ? "STICK" : "D-PAD");
    }

    /// <summary>(#DT-AI3) Writes the difficulty on the pause button.</summary>
    public void ShowAIDifficulty()
    {
        if (aiDifficultyText != null)
            aiDifficultyText.text = "AI: " + DeltaTimeSettings.AIDifficultyNow.ToString().ToUpperInvariant();
    }
    void Update()
    {
        if (saveAt >= 0f && Time.unscaledTime >= saveAt) SaveNow();   // (#DT-SAVE1)
        DeltaTimeCheatPanel.ForgetLetGo();   // (#CHEAT-HELD1)
        ReleaseMenuKeys();   // (#DT-MENUSTICK1)
        // (2026-12-19 #DT-PAUSE1) Esc while the cheat panel is open only closes the panel.
        // (#DT-RACEEND1) And no pause once the race is over (the results screen is up).
        bool over = RaceManager.instance != null && RaceManager.instance.raceFinished;
        bool pausePressed = Input.GetKeyDown(pauseKey) || (padPause && PadPausePressed())   // (#DT-PAUSE5) the pad pauses too
            || DeltaTimeTouchControls.Down("Pause");   // (#DT-TOUCH1) the Pause button of the fingers
        if (leaving) return;   // (#DT-FREEZE1)
        if(pausePressed && !DeltaTimeCheatPanel.BlocksGameInput && !over)
        {
            if (isPaused && controlsPanel != null && controlsPanel.activeSelf) { UISounds.Back(); HideControls(); }   // (#DT-KEYS2) Esc on the list: back to the pause
            else
            {
                if (isPaused && !counting) UISounds.PauseClose(); else UISounds.PauseOpen();   // (2026-12-28 #PAUSE-SOUND1)
                PauseUnpause();
            }
        }
        else CountDown();   // (#RESUME-CD1)
    }
    /// <summary>(2026-12-19 #DT-PAUSE5) Menu / Options (the gamepad template's Start) pressed this frame on any gamepad.</summary>
    static bool PadPausePressed()
    {
        if (!Rewired.ReInput.isReady) return false;
        foreach (Rewired.Joystick j in Rewired.ReInput.controllers.Joysticks)
        {
            Rewired.IGamepadTemplate pad = j.GetTemplate<Rewired.IGamepadTemplate>();
            if (pad != null && pad.start.justPressed) return !DeltaTimeCheatPanel.StillHeld(DeltaTimeCheatPanel.PadStart);   // (#CHEAT-HELD1)
        }
        return false;
    }

    // (2026-12-26 #DT-FREEZE1) Exit or Restart was pressed: Esc, Start or Resume in the moment before leaving do nothing.
    private bool leaving;

    // (2026-12-25 #RESUME-CD1) Resume was pressed: the number is on the screen and the race still stopped (Is Paused stays on).
    bool counting;
    float countLeft;
    const float ResumeCountSize = 112f;   // four digits and the point fit its box (#RESUME-CD3)
    bool startAutoSize;                   // the look of the 3, 2, 1, given back after the count
    float startSize;

    /// <summary>(#RESUME-CD1) The pause menu goes, the number comes. False = no count (0 in Settings, or the start is still counting).</summary>
    public bool IsCounting { get { return counting; } }   // (2026-12-30 #RESUME-TOUCH1)

    bool StartResumeCount()
    {
        countLeft = DeltaTimeSettings.ResumeCountdown;
        if (countLeft <= 0f || countDownText == null || (RaceManager.instance != null && RaceManager.instance.isStarting)) return false;
        counting = true;
        pauseScreen.SetActive(false);
        if (goText != null) goText.gameObject.SetActive(false);   // the GO! of the start, if it was still there
        startAutoSize = countDownText.enableAutoSizing;
        startSize = countDownText.fontSize;
        countDownText.enableAutoSizing = false;   // or its size would change with every digit
        countDownText.fontSize = ResumeCountSize;
        countDownText.gameObject.SetActive(true);
        Select(null);
        ShowCount();
        return true;
    }

    /// <summary>(2026-12-28 #RESUME-CD3) With thousandths, so it is seen to run: one second of a still "1" looked stuck. The start of the
    /// race keeps its 3, 2, 1.</summary>
    void ShowCount()
    {
        int thousandths = Mathf.CeilToInt(countLeft * 1000f);
        countDownText.SetText("<size=40%>RESUMING</size>\n<mspace=0.94em>{0:0}</mspace>.<mspace=0.94em>{1:000}</mspace>", thousandths / 1000, thousandths % 1000);   // a digit of this font is 0.84 wide
    }

    void StopResumeCount()
    {
        if (!counting) return;
        counting = false;
        countDownText.gameObject.SetActive(false);
        countDownText.fontSize = startSize;
        countDownText.enableAutoSizing = startAutoSize;
    }

    /// <summary>(#RESUME-CD1) Real time, never a jump after a long frame. The cheat panel, while open, holds the count.</summary>
    void CountDown()
    {
        if (!counting || DeltaTimeCheatPanel.BlocksGameInput) return;
        countLeft -= Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        if (countLeft > 0f) { ShowCount(); return; }
        StopResumeCount();
        SetPaused(false);
    }

    public void PauseUnpause()
    {
        if (counting) { StopResumeCount(); SetPaused(true); return; }   // Esc during the count: the menu again
        if (isPaused && StartResumeCount()) return;
        SetPaused(!isPaused);
    }

    void SetPaused(bool paused)
    {
        isPaused = paused;

        pauseScreen.SetActive(isPaused);
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (pauseButtons != null) pauseButtons.SetActive(true);
        GameDiagnostics.Event("Race", isPaused ? "Paused" : "Resumed", this);

        // (2026-12-19 #DT-PAUSE4) The pause also pauses the game's sounds (engine, skid, hits): they went on under the
        // pause. Music and menu sounds ignore it (ignoreListenerPause), so they keep playing.
        AudioListener.pause = isPaused;

        if(isPaused)
        {
            Time.timeScale = 0f;
            ShowSwitches();   // (#VIBRATE3) once at the start was too early: the first finger may come later
            StackPauseRows();
            Select(pauseFirstButton);
            HoldMenuKeys();   // (#DT-MENUSTICK1)
        } else
        {
            Time.timeScale = 1f;
            Select(null);
        }
    }

    // (2026-12-28 #DT-PAUSECOLUMN1) The pause is one column: every row as wide as the others, one under the other in the order of the
    // hierarchy, with some air before the options (AI) and before the last row (Exit). A row that is not offered here (no VSync on the web,
    // no Vibration on an iPhone, no Controls on a phone: #PHONE-NOCONTROLS1) leaves no hole, and with fewer rows they are taller.
    const float ColumnTop = 365f, ColumnBottom = -505f, ColumnGap = 24f, TallestStep = 118f, RowAir = 10f;   // 1920 x 1080, from the middle

    void StackPauseRows()
    {
        if (pauseButtons == null) return;
        if (controlsButton != null) controlsButton.gameObject.SetActive(!DeltaTimeTouchControls.OnPhoneOrTablet);
        Transform column = pauseButtons.transform, options = aiDifficultyText != null ? aiDifficultyText.transform.parent : null;
        int rows = 0;
        foreach (Transform row in column)
            if (row.gameObject.activeSelf) rows++;
        if (rows == 0) return;
        float step = Mathf.Min(TallestStep, (ColumnTop - ColumnBottom - 2f * ColumnGap) / rows), y = ColumnTop;
        foreach (RectTransform row in column)
        {
            if (!row.gameObject.activeSelf) continue;
            if (row == options || row.GetSiblingIndex() == column.childCount - 1) y -= ColumnGap;
            row.anchoredPosition = new Vector2(0f, y - step * 0.5f);
            row.sizeDelta = new Vector2(row.sizeDelta.x, step - RowAir);
            y -= step;
        }
    }

    /// <summary>(#DT-KEYS2) CONTROLS button: the list of the game's keys.</summary>
    public void ShowControls()
    {
        if (controlsPanel == null) return;
        if (pauseButtons != null) pauseButtons.SetActive(false);
        controlsPanel.SetActive(true);
        Select(controlsBackButton);
        GameDiagnostics.Event("Race", "Controls shown", this);
    }

    /// <summary>(#DT-KEYS2) BACK button (or Esc) on the list: back to the pause buttons.</summary>
    public void HideControls()
    {
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (pauseButtons != null) pauseButtons.SetActive(true);
        Select(controlsButton != null ? controlsButton : pauseFirstButton);
    }

    /// <summary>(#DT-RACEEND1) Resume button of the pause screen.</summary>
    public void ResumeRace()
    {
        if (isPaused && !leaving) PauseUnpause();
    }

    /// <summary>(#DT-RACEEND1) Restart button (pause and results screens): the stage again from the countdown.</summary>
    public void RestartRace()
    {
        GameDiagnostics.Event("Race", "Restart", this);
        leaving = true;
        Time.timeScale = 1f;
        isPaused = false;
        AudioListener.pause = false;   // (#DT-PAUSE4) it outlives the scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>(#DT-RACEEND1) The results screen: total time and best lap; Restart selected.</summary>
    public void ShowResults(float totalTime, float bestLap)
    {
        if (raceResultText != null)
            raceResultText.text = "TIME  " + FormatTime(totalTime) + "\nBEST LAP  " + FormatTime(bestLap);
        if (trackUnlockedMessage != null) trackUnlockedMessage.SetActive(false);
        if (resultsScreen != null) resultsScreen.SetActive(true);
        StartCoroutine(SelectResultsButton());   // (#DT-RESULTS1)
    }

    /// <summary>The HUD's time format: 00:00.000 (minutes:seconds.thousandths; #DT-TIME1, Leo: the m and s looked ugly).</summary>
    public static string FormatTime(float seconds)
    {
        var ts = System.TimeSpan.FromSeconds(seconds);
        return string.Format("{0:00}:{1:00}.{2:000}", (int)ts.TotalMinutes, ts.Seconds, ts.Milliseconds);
    }

    private static void Select(Button button)
    {
        if (EventSystem.current != null)
            UISounds.SelectQuietly(button != null ? button.gameObject : null);   // (#DT-UISFX1) no Hover sound for the menu's own pick
    }

    /// <summary>Exit button (pause and results screens): see RaceManager.ExitRace. (2026-12-25 #DT-EXITSFX1) The game stays
    /// paused until the Confirm sound ends; RaceManager lets the time and the sound run again just before leaving.</summary>
    public void ExitRace()
    {
        leaving = true;
        RaceManager.instance.ExitRace();
    }

    /// <summary>The same as Exit (no button calls it now). (2026-12-24 #WEB-EXIT1) It closed the game with no web case.</summary>
    public void QuitGame()
    {
        ExitRace();
    }
}