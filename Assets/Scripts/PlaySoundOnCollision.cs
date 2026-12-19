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
        }
    }
}