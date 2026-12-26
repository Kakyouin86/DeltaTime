using UnityEngine;
using Rewired;
using System.Collections.Generic;
using TMPro;
using System.Collections;

/// <summary>
/// Race music: plays one of Tracks (a random first one by default), crossfades to the next on the Rewired action
/// "Switch Track" or when the song ends (Settings > When A Song Ends, #DT-SONGS1), changes the music volume with
/// "Raise Volume" / "Lower Volume", and fades the song name in and out on screen. In Stage 01 on "Camera Switcher & Sound Control".
/// </summary>
public class MusicSwitcher : MonoBehaviour
{
    [Header("Rewired")]
    [Tooltip("Rewired player whose \"Switch Track\", \"Raise Volume\" and \"Lower Volume\" actions control the music (0 = the first player).")]
    public int playerId = 0;
    private Player player;

    [Header("Music")]
    [Tooltip("Music AudioSources, played one at a time in list order (after the last comes the first).")]
    public List<AudioSource> tracks = new List<AudioSource>();
    [Tooltip("Index in Tracks of the song playing; with Random Start on, the first one is random and never the song that was playing before a restart (#DT-MUSIC2). Changes during the game.")]
    public int currentTrackIndex = 0;
    [Tooltip("On = the first song is picked at random. Off = it starts at Current Track Index.")]
    public bool randomStart = true;

    [Header("Crossfade Settings")]
    [Tooltip("Seconds of the crossfade between two songs (real time, so it also runs in the pause). 0 = straight cut.")]
    [Range(0f, 5f)] public float crossfadeDuration = 0.5f;

    [Header("Volume")]
    [Tooltip("How much each Raise / Lower Volume press changes the music volume (0-1; 0.05 = 5%).")]
    [Range(0f, 1f)] public float volumeStep = 0.05f;

    [Header("UI")]
    [Tooltip("Text that shows the song name (the AudioClip's name) when a song starts. Empty = no name shown.")]
    public TextMeshProUGUI trackNameText;
    [Tooltip("Seconds the song name stays fully shown (real time: it also runs in the pause).")]
    public float displayTime = 3f;
    [Tooltip("How fast the song name fades in and out, in alpha per second (4 = a quarter of a second).")]
    public float fadeSpeed = 4f;

    private Coroutine fadeCoroutine;

    // (2026-12-19 #DT-MUSICVOL1) The volume set with O / P. Every track change (T, or the end of a song) put the music
    // back to full volume; now the new track plays at this volume.
    private float musicVolume = 1f;
    /// <summary>The music volume now, 0-1 (the F2 panel's Volume buttons say it, #DT-KEYS1).</summary>
    public float MusicVolume { get { return musicVolume; } }

    /// <summary>(#DT-SOUND2) Where the player's music volume is kept between sessions.</summary>
    public const string VolumeKey = "DeltaTime.MusicVolume";

    /// <summary>(#DT-MUSIC2) The last song played in this session (kept across scene loads), so a restart picks another.</summary>
    static int lastPlayedTrack = -1;

    private void Start()
    {
        player = ReInput.players.GetPlayer(playerId);
        musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, musicVolume));   // (#DT-SOUND2) the last volume set

        foreach (var t in tracks)
        {
            if (t != null)
            {
                t.Stop();
                t.ignoreListenerPause = true;   // (#DT-PAUSE4) the music goes on in the pause (game sounds stop)
            }
        }

        if (tracks.Count > 0)
        {
            if (randomStart)
            {
                currentTrackIndex = Random.Range(0, tracks.Count);
                // (2026-12-19 #DT-MUSIC2) Restart (or Go to scene) always brings another song: never the one that was playing.
                if (tracks.Count > 1 && currentTrackIndex == lastPlayedTrack)
                    currentTrackIndex = (currentTrackIndex + Random.Range(1, tracks.Count)) % tracks.Count;
            }

            PlayCurrentTrack();
        }
    }

    private void Update()
    {
        if (tracks.Count == 0) return;

        if ((player.GetButtonDown("Switch Track") && !DeltaTimeCheatPanel.StillHeld("Switch Track")) || DeltaTimeTouchControls.Down("Switch Track"))   // (#DT-TOUCH1) the Next Song button
            SwitchTrack();

        if (player.GetButtonDown("Raise Volume") && !DeltaTimeCheatPanel.StillHeld("Raise Volume"))
            AdjustVolume(volumeStep);

        if (player.GetButtonDown("Lower Volume") && !DeltaTimeCheatPanel.StillHeld("Lower Volume"))
            AdjustVolume(-volumeStep);

        AudioSource current = tracks[currentTrackIndex];
        if (current == null) return;
        // (2026-12-25 #DT-SONGS1) Every song looped until T. Now the next one comes in as this one ends, with the same crossfade.
        // Loop goes by the setting, not by the AudioSource: Repeat = as before.
        bool repeat = DeltaTimeSettings.RepeatSongs || tracks.Count < 2;
        if (current.loop != repeat) current.loop = repeat;
        bool ending = !repeat && current.isPlaying && current.clip != null && current.time >= current.clip.length - crossfadeDuration;
        if (ending || (!current.isPlaying && current.time == 0f))
        {
            SwitchTrack();
        }
    }

    public void SwitchTrack()
    {
        if (tracks.Count == 0 || tracks[currentTrackIndex] == null)
            return;

        StartCoroutine(CrossfadeTracks());
    }

    private IEnumerator CrossfadeTracks()
    {
        AudioSource current = tracks[currentTrackIndex];
        currentTrackIndex = (currentTrackIndex + 1) % tracks.Count;
        lastPlayedTrack = currentTrackIndex;   // (#DT-MUSIC2)
        AudioSource next = tracks[currentTrackIndex];
        if (next == null) yield break;

        next.volume = 0f;
        next.Play();

        float time = 0f;
        float from = current != null ? current.volume : 0f;
        while (time < crossfadeDuration)
        {
            float t = time / crossfadeDuration;
            if (current != null)
                current.volume = Mathf.Lerp(from, 0f, t);
            next.volume = Mathf.Lerp(0f, musicVolume, t);
            time += Time.unscaledDeltaTime;   // (#DT-MUSICVOL1) game time stops in the pause: the fade got stuck
            yield return null;
        }

        if (current != null)
        {
            current.Stop();
            current.volume = musicVolume;
        }

        next.volume = musicVolume;
        ShowTrackName(next.clip != null ? next.clip.name : $"Track {currentTrackIndex + 1}");
    }

    public void PlayCurrentTrack()
    {
        if (tracks.Count == 0 || tracks[currentTrackIndex] == null)
            return;

        AudioSource current = tracks[currentTrackIndex];
        current.volume = musicVolume;
        current.Play();
        lastPlayedTrack = currentTrackIndex;   // (#DT-MUSIC2)

        if (trackNameText != null)
        {
            string trackName = current.clip != null ? current.clip.name : $"Track {currentTrackIndex + 1}";
            ShowTrackName(trackName);
        }
    }

    public void AdjustVolume(float delta)
    {
        SetVolume(musicVolume + delta);
    }

    /// <summary>(#DT-SOUND2) Sets the music volume (0-1): O / P, the pause's Music slider and the cheat panel. Kept between sessions;
    /// the slider follows O / P.</summary>
    public void SetVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, musicVolume);
        if (UIManager.instance != null) UIManager.instance.SaveSoon();   // (2026-12-24 #DT-SAVE1)
        else PlayerPrefs.Save();
        if (tracks.Count > 0 && tracks[currentTrackIndex] != null)
            tracks[currentTrackIndex].volume = musicVolume;
        if (UIManager.instance != null)
            UIManager.instance.ShowMusicVolume(musicVolume);
    }

    public void ShowTrackName(string name)
    {
        if (trackNameText == null) return;
        GameDiagnostics.Event("Music", "Song: " + name, this);   // (#DT-TOUCH1) seen in the log when Next Song is tested

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeTrackName(name));
    }

    private IEnumerator FadeTrackName(string name)
    {
        trackNameText.text = name;
        Color color = trackNameText.color;
        color.a = 0f;
        trackNameText.color = color;

        // Fade in
        while (trackNameText.color.a < 1f)
        {
            color.a += Time.unscaledDeltaTime * fadeSpeed;   // (#DT-MUSIC3) real time: it also shows in the pause
            trackNameText.color = color;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(displayTime);   // (#DT-MUSIC3)

        // Fade out
        while (trackNameText.color.a > 0f)
        {
            color.a -= Time.unscaledDeltaTime * fadeSpeed;   // (#DT-MUSIC3)
            trackNameText.color = color;
            yield return null;
        }
    }
}