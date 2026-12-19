using UnityEngine;

/// <summary>
/// Simple chase camera without Cinemachine: moves smoothly to a point behind the target (Offset turns with the
/// target) and turns to face it, staying level. In Stage 01 on "Main Camera Follow No Cinemachine (Leo)" (switched off).
/// </summary>
public class SmoothCameraFollow : MonoBehaviour
{
    [Header("Target to follow (car)")]
    [Tooltip("The car the camera follows. Empty = the camera does not move.")]
    public Transform target;

    [Header("Offset from the target")]
    [Tooltip("Camera position relative to the target in world units, turning with the target (0, 5, -10 = 5 up and 10 behind).")]
    public Vector3 offset = new Vector3(0, 5, -10);

    [Header("Smoothness factor (0 = no follow, 1 = instant follow)")]
    [Tooltip("Share of the way to the wanted position and rotation covered each frame (frame-rate dependent). 0 = never moves, 1 = snaps.")]
    [Range(0f, 1f)] public float smoothSpeed = 0.125f;

    [Header("Look at the target?")]
    [Tooltip("On = turns to face the target, staying level (no pitch or roll). Off = keeps its heading and only levels itself.")]
    public bool lookAtTarget = true;

    void LateUpdate()
    {
        if (!target) return;

        // Desired camera position
        Vector3 desiredPosition = target.position + target.rotation * offset;

        // Smooth movement
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // Camera orientation
        if (lookAtTarget)
        {
            // Look at the target but keep camera upright (no rolling with car)
            Vector3 lookDirection = target.position - transform.position;
            lookDirection.y = 0; // Ignore vertical rotation from the car
            if (lookDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothSpeed);
            }
        }
        else
        {
            // If not looking at target, just keep world upright
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0), smoothSpeed);
        }
    }
}
