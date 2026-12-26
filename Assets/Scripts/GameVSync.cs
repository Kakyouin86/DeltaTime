using UnityEngine;

/// <summary>
/// (2026-12-25 #VSYNC1) Vertical sync chosen by the player in the options, kept between sessions. On = no cuts in the picture, the
/// frames follow the screen. Off = as many frames as the computer can, with cuts. Until the player chooses, on.
/// A web page always follows the screen, so there the option is not offered.
/// </summary>
public static class GameVSync
{
    const string PrefKey = "game.vsync";

    /// <summary>The options show the row.</summary>
    public static bool CanBeOffered => Application.platform != RuntimePlatform.WebGLPlayer && !Application.isMobilePlatform;

    public static bool On
    {
        get => QualitySettings.vSyncCount > 0;
        set
        {
            QualitySettings.vSyncCount = value ? 1 : 0;
            PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    /// <summary>The player's choice, or this value if there is none yet.</summary>
    public static void Apply(int ofTheGame)
    {
        QualitySettings.vSyncCount = PlayerPrefs.HasKey(PrefKey) ? (PlayerPrefs.GetInt(PrefKey) != 0 ? 1 : 0) : ofTheGame;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AtStart()
    {
#if UNITY_EDITOR
        // In the Editor the change would stay in Project Settings > Quality after Play.
        int ofTheProject = QualitySettings.vSyncCount;
        void PutBack(UnityEditor.PlayModeStateChange change)
        {
            if (change != UnityEditor.PlayModeStateChange.EnteredEditMode)
                return;
            QualitySettings.vSyncCount = ofTheProject;
            UnityEditor.EditorApplication.playModeStateChanged -= PutBack;
        }
        UnityEditor.EditorApplication.playModeStateChanged += PutBack;
#endif
        // The PC builds start with it on; the Editor plays with another quality level, which may have it off.
        Apply(CanBeOffered ? 1 : QualitySettings.vSyncCount);
    }
}
