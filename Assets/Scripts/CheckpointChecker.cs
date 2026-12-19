using UnityEngine;

/// <summary>
/// On each car: when its trigger touches a collider tagged "Checkpoint", it tells ITS OWN car which checkpoint was
/// passed. In Stage 01 on the four car objects.
/// (2026-12-19 #DT-CHECKER1) It used to tell the first car found in the scene, so the computer car (key I) driving
/// through a lap gate could count a lap for the player.
/// </summary>
public class CheckpointChecker : MonoBehaviour
{
    [Tooltip("Runtime: the CarController (V1) of the car this is on, told about each checkpoint this trigger touches (read only, set by the game).")]
    public CarController theCarController;
    [Tooltip("Runtime: the CarControllerV2 of the car this is on, told about each checkpoint this trigger touches (read only, set by the game).")]
    public CarControllerV2 theCarControllerV2;

    // (#DT-CHECKER1) Awake, before the cars' Start takes the sphere out of the car (it is the parent link that says
    // which car this is). Only when this object is not inside a car: the first one in the scene, as before.
    void Awake()
    {
        theCarController = GetComponentInParent<CarController>(true);
        theCarControllerV2 = GetComponentInParent<CarControllerV2>(true);
        if (theCarController == null && theCarControllerV2 == null)
        {
            theCarController = FindFirstObjectByType<CarController>();
            theCarControllerV2 = FindFirstObjectByType<CarControllerV2>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Checkpoint" && theCarController != null)
        {
            //Debug.Log("Hit checkpoint " + other.GetComponent<Checkpoint>().checkpointNumber); 

            // (2026-12-19 #DT-AIKEY1) Also the road-point number, which the computer car follows.
            Checkpoint cp = other.GetComponent<Checkpoint>();
            theCarController.CheckpointHit(cp.checkpointNumber, cp.checkpointNumberAI);
        }

        if (other.tag == "Checkpoint" && theCarControllerV2 != null)
        {
            //Debug.Log("Hit checkpoint " + other.GetComponent<Checkpoint>().checkpointNumber);

            theCarControllerV2.CheckpointHit(other.GetComponent<Checkpoint>().checkpointNumber);
        }
    }
}