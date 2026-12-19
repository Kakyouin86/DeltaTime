using UnityEngine;
using UnityEditor;

/// <summary>
/// Custom Inspector for AudioController (editor only): draws its normal fields plus Play, Pause, Stop and Restart
/// buttons that call the component's methods, to listen to a music track from the Inspector.
/// </summary>
[CustomEditor(typeof(AudioController))]
public class AudioControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        AudioController controller = (AudioController)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Play"))
        {
            controller.PlayAudio();
        }

        if (GUILayout.Button("Pause"))
        {
            controller.PauseAudio();
        }

        if (GUILayout.Button("Stop"))
        {
            controller.StopAudio();
        }

        if (GUILayout.Button("Restart"))
        {
            controller.RestartAudio();
        }
    }
}