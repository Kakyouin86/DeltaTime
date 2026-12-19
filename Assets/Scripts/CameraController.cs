using UnityEngine;

/// <summary>
/// Top-down chase camera: stays along a fixed direction from the car (measured at Start from Start Target Offset)
/// and moves further away the faster the car goes (Min Distance at rest, Max Distance at the car's Max Speed). It
/// follows the first active CarController and / or CarControllerV2 found at Start. In Stage 01 it is on
/// "Main Camera Top Down" (switched off in the scene); CameraSwitcherV2.topDownCam points at it.
/// </summary>
public class CameraController : MonoBehaviour
{
    [Tooltip("Runtime: the first active CarController (old V1 car) in the scene, found at Start; the camera follows it (read only, set by the game).")]
    public CarController theCarController;
    [Tooltip("Runtime: the first active CarControllerV2 in the scene, found at Start; the camera follows it (it wins if a V1 car was found too) (read only, set by the game).")]
    public CarControllerV2 theCarControllerV2;
    [Tooltip("Runtime: direction from Start Target Offset to the camera at Start, normalized; used with the V1 car (read only, set by the game).")]
    public Vector3 offsetDirectionCont1;
    [Tooltip("Runtime: direction from Start Target Offset to the camera at Start, normalized; used with the V2 car (read only, set by the game).")]
    public Vector3 offsetDirectionCont2;
    [Tooltip("Distance from the car in world units when the car is stopped.")]
    public float minDistance = 20f;
    [Tooltip("Distance from the car in world units at the car's Max Speed; in between it grows with the speed.")]
    public float maxDistance = 50f;
    [Tooltip("Runtime: current distance from the car in world units (read only, set by the game).")]
    public float activeDistance = 10f;
    [Tooltip("Point the camera direction is measured from at Start (camera position minus this point). Must be set when a car is found.")]
    public Transform startTargetOffset;

    void Start()
    {
        theCarController = FindFirstObjectByType<CarController>();

        if (theCarController == null)
        {
            //Debug.LogError("No CarController found in the scene.");
        }

        if (theCarController != null)
        {
            offsetDirectionCont1 = transform.position - startTargetOffset.transform.position;
        }

        theCarControllerV2 = FindFirstObjectByType<CarControllerV2>();

        if (theCarControllerV2 == null)
        {
            //Debug.LogError("No CarControllerV2 found in the scene.");
        }

        if (theCarControllerV2 != null)
        {
            offsetDirectionCont2 = transform.position - startTargetOffset.transform.position;
        }

        activeDistance = minDistance;

        offsetDirectionCont1.Normalize();
        offsetDirectionCont2.Normalize();
    }

    void Update()
    {
        if (theCarController != null)
        {
            activeDistance = minDistance + (maxDistance - minDistance) * (theCarController.theRB.linearVelocity.magnitude / theCarController.maxSpeed);
            transform.position = theCarController.transform.position + (offsetDirectionCont1 * activeDistance);
        }

        if (theCarControllerV2 != null)
        {
            activeDistance = minDistance + (maxDistance - minDistance) * (theCarControllerV2.theRB.linearVelocity.magnitude / theCarControllerV2.maxSpeed);
            transform.position = theCarControllerV2.transform.position + (offsetDirectionCont2 * activeDistance);
        }
    }
}