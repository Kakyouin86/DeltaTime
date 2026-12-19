using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Play / Pause / Stop / Restart / Set Volume helpers for one AudioSource. In Stage 01 it is on each of the six
/// "Music - ..." objects; AudioControllerEditor adds Play, Pause, Stop and Restart buttons to its Inspector, so a
/// track can be heard from the editor. No game script calls it (MusicSwitcher plays the music in the race).
/// </summary>
public class AudioController : MonoBehaviour
{
    [Tooltip("The AudioSource the methods and Inspector buttons control. At Start it is replaced by the AudioSource on this object (empty if there is none).")]
    public AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayAudio()
    {
        if (audioSource != null)
            audioSource.Play();
    }

    public void PauseAudio()
    {
        if (audioSource != null)
            audioSource.Pause();
    }

    public void StopAudio()
    {
        if (audioSource != null)
            audioSource.Stop();
    }
    public void RestartAudio()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.Play();
        }
    }
    public void SetVolume(float value)
    {
        if (audioSource != null)
            audioSource.volume = value;
    }
}