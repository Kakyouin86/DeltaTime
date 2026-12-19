using UnityEngine;

/// <summary>
/// (2026-12-19 #DT-SETTINGS1) The game's own settings, edited in the Inspector: Assets/Resources/DeltaTime Settings.asset
/// (Tools > DeltaTime Settings selects it, and makes it if it is missing). Every option is an enum. While the asset
/// does not exist, the defaults below are used. Read live: a change made in the Inspector during Play shows at once.
/// The Inspector (DeltaTimeSettingsEditor) also has the cheat panel's buttons as "QA cheats (Play only)", and
/// "Restore Defaults" on top puts back the values written here.
/// </summary>
public class DeltaTimeSettings : ScriptableObject
{
    public const string ResourcesName = "DeltaTime Settings";

    /// <summary>(#DT-AI3) How well the computer car drives.</summary>
    public enum AIDifficulty
    {
        Easy = 0,
        Normal = 1,
        Hard = 2,
    }

    /// <summary>An option that is on or off.</summary>
    public enum OnOff
    {
        Off = 0,
        On = 1,
    }

    [Header("Cheat panel (every build, release too)")]
    [Tooltip("The Cheat Panel Key (F2 by default) opens the cheat panel in EVERY build, release too: reset car, next gate, "
        + "clear best lap, game speed, hide UI, go to scene. Off = no cheat panel "
        + "(nothing opens, every cheat back to normal). The Cheat Panel Key again, Esc or a click outside the panel closes it.")]
    public OnOff cheatPanel = OnOff.On;

    [Tooltip("The key that opens and closes the cheat panel (default F2: F1 opens the browser's help in the web build). Any key; "
        + "pick one the game does not use (W, A, S, D, the arrows, Space, N, C, R, T, O, P and Esc are the game's). While the panel is open, Esc or a click "
        + "outside it also closes it. This key never skips the Osaka Studios logo. Live in Play.")]
    public KeyCode cheatPanelKey = KeyCode.F2;

    [Header("Screen")]
    [Tooltip("(#SCREEN-SHAPE1) How the picture fits a screen that is not 16:9 (a 16:10 laptop, 4:3, 21:9). "
        + "Exact 16x9 (default) = always the 16:9 picture, black bars above and below on a narrower screen and at the sides "
        + "on a wider one: the HUD stays where it was made. Keep 16x9 Picture = bars only on a narrower "
        + "screen; a wider one shows a little more at the sides. Fill Screen = no bars, as v2.0: a narrower screen loses "
        + "a little of the sides. Live in Play.")]
    public GameScreenShape.Mode screenShape = GameScreenShape.Mode.Exact16x9;

    [Header("Computer car")]
    [Tooltip("(#DT-AI3) How the computer car (key I) drives. Easy = slower, careful in corners. Normal (default). Hard = faster, "
        + "braver in corners. The player can change it in the pause (AI: ...) and in the cheat panel; their pick is remembered "
        + "on that computer and wins over this one (the cheat panel's Forget AI pick, or deleting the PlayerPrefs, brings this back). Live in Play.")]
    public AIDifficulty aiDifficulty = AIDifficulty.Normal;

    /// <summary>(#DT-WIN2) The race-win sounds to pick from (the clips are in Win Sound Clips, same order).</summary>
    public enum WinSound
    {
        RetroChip = 0,
        NeonFanfare = 1,
        SynthwaveArp = 2,
        HyperDrive = 3,
        CrystalFinish = 4,
    }

    [Header("Race end")]
    [Tooltip("(#DT-WIN2) The sound when the race is won. Hyper Drive (default, Leo's pick) = a riser into one big hit. The others "
        + "are kept to compare (their files are Not Used): Retro Chip = the first one; Neon Fanfare = synth chord stabs rising to a held "
        + "chord; Synthwave Arp = fast arpeggio into a wide pad; Crystal Finish = bell arpeggio over a soft pad. The Preview button "
        + "under the list plays it here. Live in Play.")]
    public WinSound winSound = WinSound.HyperDrive;
    [Tooltip("(#DT-WIN2) One clip per Win Sound, in its order (Assets/Racer Assets/Audio/SFX/Win). Filled by the game; change only to swap a sound.")]
    public AudioClip[] winSoundClips = new AudioClip[0];

    /// <summary>(#DT-UISFX2) The menu Hover sounds to pick from (the clips are in Hover Sound Clips, same order).</summary>
    public enum HoverSound
    {
        Chirp = 0,
        SoftTick = 1,
        GlassPing = 2,
        ArcadePulse = 3,
        AirSwish = 4,
    }

    /// <summary>(2026-12-19 #DT-UISFX3) The menu Confirm sounds to pick from (the clips are in Confirm Sound Clips, same order):
    /// the first Confirm sound, then the five Hover sounds.</summary>
    public enum ConfirmSound
    {
        Original = 0,
        Chirp = 1,
        SoftTick = 2,
        GlassPing = 3,
        ArcadePulse = 4,
        AirSwish = 5,
    }

    [Header("Menu sounds")]
    [Tooltip("(#DT-UISFX2) The sound when a menu button or slider gets selected (mouse over it, keyboard or gamepad moving to it). "
        + "Chirp (the first one) = a short falling blip. Soft Tick (default) = a tiny clean tick. Glass Ping = a short glassy ping. "
        + "Arcade Pulse = a two-step blip. Air Swish = an airy upward swish with a soft click. The Preview button under the list "
        + "plays it here. Live in Play.")]
    public HoverSound hoverSound = HoverSound.SoftTick;
    [Tooltip("(#DT-UISFX2) One clip per Hover Sound, in its order (Assets/Racer Assets/Audio/UI). Filled by the game; change only to swap a sound.")]
    public AudioClip[] hoverSoundClips = new AudioClip[0];
    [Tooltip("(#DT-UISFX3) The sound when a menu button is pressed. Arcade Pulse (default) = a two-step blip. Original = the first "
        + "Confirm sound. Chirp, Soft Tick, Glass Ping and Air Swish = the Hover choices. Back keeps its own sound. The Preview "
        + "button under the list plays it here. Live in Play.")]
    public ConfirmSound confirmSound = ConfirmSound.ArcadePulse;
    [Tooltip("(#DT-UISFX3) One clip per Confirm Sound, in its order (Assets/Racer Assets/Audio/UI). Filled by the game; change only to swap a sound.")]
    public AudioClip[] confirmSoundClips = new AudioClip[0];

    [Header("Osaka Studios logo")]
    [Tooltip("How the Osaka Studios logo can be skipped. Key Button Or Click (default, as before) = any key, joystick button "
        + "or mouse click. Key Or Button Only = clicks do not skip (in the web build the first click only gives the game "
        + "the focus). No Skip = it always plays to the end. The Cheat Panel Key and clicks on the cheat panel never skip "
        + "it. Live in Play.")]
    public OsakaStudios.SkipMode osakaStudiosSkip = OsakaStudios.SkipMode.KeyButtonOrClick;

    /// <summary>The cheat panel is allowed (no asset: on).</summary>
    public static bool CheatPanelOn { get { return Current.cheatPanel == OnOff.On; } }

    /// <summary>The key that opens / closes the cheat panel (no asset: F2).</summary>
    public static KeyCode CheatPanelKey { get { return Current.cheatPanelKey; } }

    /// <summary>(#SCREEN-SHAPE1) How the picture fits a screen that is not 16:9 (GameScreenShape reads it).</summary>
    public static GameScreenShape.Mode ScreenShape { get { return Current.screenShape; } }

    const string AIPickKey = "DeltaTime.AIDifficulty";

    /// <summary>(#DT-AI3) The difficulty in use: the player's pick (pause / cheat panel), else AI Difficulty above.</summary>
    public static AIDifficulty AIDifficultyNow
    {
        get { return PlayerPrefs.HasKey(AIPickKey) ? (AIDifficulty)Mathf.Clamp(PlayerPrefs.GetInt(AIPickKey), 0, 2) : Current.aiDifficulty; }
    }

    /// <summary>(#DT-AI3) The player picks a difficulty (remembered on this computer).</summary>
    public static void PickAIDifficulty(AIDifficulty value)
    {
        PlayerPrefs.SetInt(AIPickKey, (int)value);
        PlayerPrefs.Save();
    }

    /// <summary>(#DT-AI3) Forgets the player's pick: AI Difficulty in the settings is used again.</summary>
    public static void ForgetAIPick()
    {
        PlayerPrefs.DeleteKey(AIPickKey);
        PlayerPrefs.Save();
    }

    /// <summary>(#DT-AI3) The next difficulty, Easy > Normal > Hard > Easy.</summary>
    public static AIDifficulty NextAIDifficulty(AIDifficulty value)
    {
        return (AIDifficulty)(((int)value + 1) % 3);
    }

    /// <summary>How the Osaka Studios logo can be skipped (no asset: key, button or click, as in v2.0).</summary>
    public static OsakaStudios.SkipMode OsakaStudiosSkip { get { return Current.osakaStudiosSkip; } }

    /// <summary>(#DT-UISFX2) The clip of the Hover Sound picked (null if it is missing).</summary>
    public static AudioClip HoverSoundClip
    {
        get
        {
            DeltaTimeSettings s = Current;
            int i = (int)s.hoverSound;
            return s.hoverSoundClips != null && i >= 0 && i < s.hoverSoundClips.Length ? s.hoverSoundClips[i] : null;
        }
    }

    /// <summary>(#DT-UISFX3) The clip of the Confirm Sound picked (null if it is missing).</summary>
    public static AudioClip ConfirmSoundClip
    {
        get
        {
            DeltaTimeSettings s = Current;
            int i = (int)s.confirmSound;
            return s.confirmSoundClips != null && i >= 0 && i < s.confirmSoundClips.Length ? s.confirmSoundClips[i] : null;
        }
    }

    /// <summary>(#DT-WIN2) The clip of the Win Sound picked (null if it is missing).</summary>
    public static AudioClip WinSoundClip
    {
        get
        {
            DeltaTimeSettings s = Current;
            int i = (int)s.winSound;
            return s.winSoundClips != null && i >= 0 && i < s.winSoundClips.Length ? s.winSoundClips[i] : null;
        }
    }

    private static DeltaTimeSettings loaded;
    private static DeltaTimeSettings defaults;
    private static bool triedLoad;

    /// <summary>The asset in Resources, or a default instance (the values above) when there is none.</summary>
    public static DeltaTimeSettings Current
    {
        get
        {
            if (!triedLoad || (loaded == null && Application.isEditor))
            {
                loaded = Resources.Load<DeltaTimeSettings>(ResourcesName);
                triedLoad = true;
            }
            if (loaded != null) return loaded;
            if (defaults == null)
            {
                defaults = CreateInstance<DeltaTimeSettings>();
                defaults.hideFlags = HideFlags.HideAndDontSave;
            }
            return defaults;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        triedLoad = false;
        loaded = null;
    }
}
