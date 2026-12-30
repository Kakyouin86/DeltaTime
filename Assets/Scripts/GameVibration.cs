using Rewired;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

/// <summary>
/// (2026-12-25 #VIBRATE1) The gamepad and the phone vibrate. Only what is being played with: the player's gamepad if it was used
/// last, the phone if a finger is on the screen or fingers are what the player plays with; with the keyboard nothing.
/// <para>Rewired vibrates the gamepads in a Windows, Mac or Linux build, where the gamepad allows it. It cannot in a browser, so
/// there the page does it (Plugins/WebGL/GameVibration.jslib): Chrome and Edge. An iPhone does not let a web page vibrate it.</para>
/// <para>Shared file: the same, byte for byte, in every game that has it. What belongs to one game lives in
/// <c>SharedToolsProjectRuntime.cs</c> (the settings) and in the scripts that call <see cref="Play"/>.</para>
/// </summary>
public static class GameVibration
{
    /// <summary>What may vibrate.</summary>
    public enum Mode
    {
        [Tooltip("Nothing vibrates.")]
        Off = 0,
        [Tooltip("The gamepad only.")]
        GamepadOnly = 1,
        [Tooltip("The phone only.")]
        PhoneOnly = 2,
        [Tooltip("Default. The gamepad or the phone, whichever is being played with.")]
        GamepadAndPhone = 3,
    }

    // (2026-12-25 #VIBRATE2) The player's own switch, in the options of the game.
    const string PrefKey = "game.vibration";
    static bool? s_on;

    /// <summary>The options offer it: Settings > Vibration is not Off.</summary>
    public static bool CanBeOffered => SharedToolsProjectRuntime.Vibration != Mode.Off && SharedToolsProjectRuntime.VibrationStrength > 0f;

    /// <summary>The player's choice, kept between sessions (On until they change it). Turning it on gives a short buzz.</summary>
    public static bool On
    {
        get
        {
            if (!s_on.HasValue)
                s_on = PlayerPrefs.GetInt(PrefKey, 1) == 1;
            return s_on.Value;
        }
        set
        {
            s_on = value;
            PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
            PlayerPrefs.Save();
            if (value)
                Play(0, 0.5f, 0.15f);
        }
    }

    const int MaxPlayers = 4;
    static readonly float[] s_until = new float[MaxPlayers];
    static readonly float[] s_strength = new float[MaxPlayers];
    static bool s_fingers;   // a finger was on the screen at some vibration: this is played with fingers

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        s_on = null;
        s_fingers = false;
        System.Array.Clear(s_until, 0, MaxPlayers);
        System.Array.Clear(s_strength, 0, MaxPlayers);
    }

    /// <summary>Strength 0-1, in real seconds, for one Rewired player (0 = the first). A weaker one never cuts a stronger one.</summary>
    public static void Play(int player, float strength, float seconds)
    {
        strength = Mathf.Clamp01(strength * SharedToolsProjectRuntime.VibrationStrength);
        if (!On || strength <= 0f || seconds <= 0f || player < 0 || player >= MaxPlayers || !ReInput.isReady)
            return;
        float now = Time.realtimeSinceStartup;
        if (now < s_until[player] && s_strength[player] > strength)
            return;
        Mode mode = SharedToolsProjectRuntime.Vibration;
        // (2026-12-30 #REVIEW-PHONE1) Before, a finger on the screen sent everything to the phone, and no finger on it sent
        // everything to the gamepad: a second player's gamepad never vibrated while the first one touched the screen, and a
        // player with fingers felt nothing in the moment both thumbs were up (dying, most of all). Now: the player's own
        // gamepad if it is what they used last; if not, the phone while a finger is down, or when fingers are what they play with.
        Controller last = LastUsed(player);
        Joystick pad = last as Joystick;
        bool fingerDown = Input.touchCount > 0;
        if (fingerDown)
            s_fingers = true;
        bool phone = pad == null && (fingerDown || ((s_fingers || Input.touchSupported) && last != null && last.type != ControllerType.Keyboard));
        bool started;
        if (phone)
            started = (mode & Mode.PhoneOnly) != 0 && ShakePhone(strength, seconds);
        else
            started = (mode & Mode.GamepadOnly) != 0 && ShakePad(pad, strength, seconds);
        if (!started)
            return;
        s_until[player] = now + seconds;
        s_strength[player] = strength;
    }

    /// <summary>What this player used last: a gamepad, the keyboard, the mouse (a finger is one for the browser) or the game's own
    /// finger buttons. Null before anything was used.</summary>
    static Controller LastUsed(int player)
    {
        Player p = ReInput.players.GetPlayer(player);
        return p != null ? p.controllers.GetLastActiveController() : null;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern void GameVibrationPhone(int milliseconds);
    [DllImport("__Internal")] static extern void GameVibrationPad(int pad, float strong, float weak, int milliseconds);

    static bool ShakePad(Joystick pad, float strength, float seconds)
    {
        if (pad == null)
            return false;
        int place = -1;   // -1 = the gamepad used last; with two, this player's place in the page's list
        if (ReInput.controllers.joystickCount > 1 && pad.systemId.HasValue)
        {
            place = 0;
            foreach (Joystick other in ReInput.controllers.Joysticks)
                if (other.systemId.HasValue && other.systemId.Value < pad.systemId.Value)
                    place++;
        }
        GameVibrationPad(place, strength, strength * 0.6f, Mathf.RoundToInt(seconds * 1000f));
        return true;
    }

    static bool ShakePhone(float strength, float seconds)
    {
        GameVibrationPhone(Mathf.Clamp(Mathf.RoundToInt(seconds * 1000f * strength), 12, 500));   // a phone has no strength: a weaker one is shorter
        return true;
    }
#else
    static bool ShakePad(Joystick pad, float strength, float seconds)
    {
        if (pad == null || !pad.supportsVibration)
            return false;
        // Motor 0 is the heavy one, motor 1 the light one.
        for (int i = 0; i < pad.vibrationMotorCount; i++)
            pad.SetVibration(i, i == 0 ? strength : strength * 0.6f, seconds);
        return true;
    }

    static bool ShakePhone(float strength, float seconds) { return false; }
#endif
}
