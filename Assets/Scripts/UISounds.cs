using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// (2026-12-19 #DT-UISFX1) Menu sounds: Hover when a button or slider gets selected (mouse over it, keyboard or gamepad
/// moving to it), Confirm when a button is pressed, Back on BACK buttons. One "UI Sounds" object in the level holds
/// the clips; SelectOnHover on every menu control asks it to play. Each sound plays on its own short-lived object kept
/// across scene loads, so Restart's Confirm is not cut by the reload, and it ignores the pause (AudioListener.pause).
/// </summary>
public class UISounds : MonoBehaviour
{
    static UISounds instance;
    static bool quiet;

    [Tooltip("Played when a button or slider gets selected (mouse over it, or keyboard / gamepad moving to it). The Hover Sound picked in the settings wins over it.")]
    public AudioClip hover;
    [Tooltip("Played when a button is pressed (click, Enter or the gamepad's A / Cross). The Confirm Sound picked in the settings wins over it.")]
    public AudioClip confirm;
    [Tooltip("Played by BACK buttons (SelectOnHover with Back Sound on) and by Esc leaving a sub-list. Empty = Confirm.")]
    public AudioClip back;
    [Tooltip("Played when the pause opens. The one picked in the settings wins over it.")]
    public AudioClip pauseOpen;
    [Tooltip("Played when the pause closes with its key. The one picked in the settings wins over it.")]
    public AudioClip pauseClose;
    [Tooltip("Volume of every menu sound (0-1).")]
    [Range(0f, 1f)] public float volume = 1f;
    [Tooltip("Mixer group the menu sounds go through (empty = straight to the listener).")]
    public AudioMixerGroup output;

    void Awake() { instance = this; }
    void OnDestroy() { if (instance == this) instance = null; }

    // (#DT-UISFX2) The Hover clip picked in Settings > Menu sounds wins over the one on this object.
    public static void Hover()
    {
        if (quiet || instance == null || GameFingerHover.Quiet) return;   // (2026-12-28 #FINGER-HOVER1) a finger does not hover
        AudioClip pick = DeltaTimeSettings.HoverSoundClip;
        instance.Play(pick != null ? pick : instance.hover);
    }
    public static void Confirm()   // (#DT-UISFX3) the Confirm picked in Settings wins too
    {
        if (instance == null) return;
        AudioClip pick = DeltaTimeSettings.ConfirmSoundClip;
        AudioClip clip = pick != null ? pick : instance.confirm;
        instance.Play(clip);
        instance.Play(clip);   // (2026-12-28 #MENU-LOUD1) twice at once: one alone was lost under the music
    }
    /// <summary>(2026-12-25 #DT-EXITSFX1) How long the Confirm sound lasts, at most 1.5 s (0 without one): Exit waits for it.</summary>
    public static float ConfirmSeconds
    {
        get
        {
            if (instance == null) return 0f;
            AudioClip clip = DeltaTimeSettings.ConfirmSoundClip;
            if (clip == null) clip = instance.confirm;
            return clip != null ? Mathf.Min(clip.length, 1.5f) : 0f;
        }
    }
    public static void Back() { if (instance != null) instance.Play(instance.back != null ? instance.back : instance.confirm); }
    // (2026-12-28 #PAUSE-SOUND1) The pause opened and closed in silence.
    public static void PauseOpen()
    {
        if (instance == null) return;
        AudioClip pick = DeltaTimeSettings.Current.pauseOpenSound;
        instance.Play(pick != null ? pick : instance.pauseOpen);
    }
    public static void PauseClose()
    {
        if (instance == null) return;
        AudioClip pick = DeltaTimeSettings.Current.pauseCloseSound;
        instance.Play(pick != null ? pick : instance.pauseClose);
    }

    /// <summary>Selects a control without the Hover sound (a menu opening and picking its first button).</summary>
    public static void SelectQuietly(GameObject go)
    {
        if (UnityEngine.EventSystems.EventSystem.current == null) return;
        quiet = true;
        try { UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(go); }
        finally { quiet = false; }
    }

    void Play(AudioClip clip)
    {
        if (clip == null) return;
        GameObject go = new GameObject("UI Sound (" + clip.name + ")");
        DontDestroyOnLoad(go);
        AudioSource src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.volume = volume;
        src.spatialBlend = 0f;
        src.ignoreListenerPause = true;
        src.outputAudioMixerGroup = output;
        src.Play();
        go.AddComponent<UISoundEnd>().Begin(clip.length + 0.1f);
    }
}
