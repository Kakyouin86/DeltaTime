using UnityEngine;

/// <summary>
/// Plays a sound at a random pitch each time this object's collider hits something that is not on the "Ground"
/// layer (walls, props, other cars). In Stage 01 on the player cars and the V1 cars' sphere colliders.
/// </summary>
public class PlaySoundOnCollision : MonoBehaviour
{
    [Tooltip("AudioSource restarted on every hit with something not on the \"Ground\" layer.")]
    public AudioSource soundToPlay;
    [Tooltip("Lowest random pitch for a hit (1 = normal pitch).")]
    public float minPitch = 0.8f;
    [Tooltip("Highest random pitch for a hit (1 = normal pitch).")]
    public float maxPitch = 1.2f;

    const float HardHitSpeed = 25f;   // metres per second for the strongest vibration

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Ground"))
        {
            soundToPlay.Stop();
            soundToPlay.pitch = Random.Range(minPitch, maxPitch);
            soundToPlay.Play();
            // (2026-12-25 #VIBRATE1) The player's own car only: the harder the hit, the stronger.
            CarControllerV2 car = GetComponentInParent<CarControllerV2>();
            if (car != null && RaceManager.instance != null && car == RaceManager.instance.playerCarV2)
                GameVibration.Play(car.playerId, Mathf.Lerp(0.2f, 1f, other.relativeVelocity.magnitude / HardHitSpeed), 0.2f);
        }
    }
}