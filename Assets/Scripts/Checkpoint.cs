using UnityEngine;

/// <summary>
/// A lap gate or road point: a trigger tagged "Checkpoint" that the cars drive through. RaceManager numbers it at
/// Start, and CheckpointChecker on each car reads the numbers. In Stage 01 on the "... Checkpoint - NN" objects.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [Tooltip("Runtime: its place among the lap gates (RaceManager.allCheckpoints, from 0), or -1 for a road point that is not a lap gate; RaceManager writes it at Start (read only, set by the game).")]
    public int checkpointNumber;
    [Tooltip("Runtime: its place on the computer car's road (RaceManager.allCheckpointsAI, from 0); RaceManager writes it at Start (read only, set by the game).")]
    public int checkpointNumberAI;
}