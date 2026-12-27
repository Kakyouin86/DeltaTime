using UnityEngine;

/// <summary>
/// (Rev-2026-12-27 #SNOW-PARTS1) The snow covers the whole track with one Particle System of 15,000 flakes,
/// so every flake was moved, checked against the ground and sent to the graphics card on every frame, also the
/// ones behind the camera. This splits it, when the race loads, into square parts with the same flakes per
/// square metre. A part the camera does not see is paused by Unity and costs nothing. The snow looks the same.
///
/// The Particle System in the scene is still the only one to edit: the parts are copies of it.
/// Needs a Circle shape that lies flat and particles in World space.
/// </summary>
[DisallowMultipleComponent]
[DefaultExecutionOrder(-200)]
[RequireComponent(typeof(ParticleSystem))]
public class SnowInParts : MonoBehaviour
{
    [Tooltip("Side of each square part, in metres. Smaller = less snow worked out of the picture, but more parts to draw.")]
    [SerializeField] private float partSize = 200f;

    // Room for the small ups and downs of a part's flakes, so none is missing.
    private const float SpareFlakes = 1.1f;

    private void Awake()
    {
        ParticleSystem whole = GetComponent<ParticleSystem>();
        ParticleSystem.ShapeModule circle = whole.shape;
        float scale = transform.lossyScale.x;
        if (circle.shapeType != ParticleSystemShapeType.Circle || partSize <= 0f || scale <= 0f)
            return; // Not the snow this was made for: leave it as it is.

        float radius = circle.radius;
        float side = partSize / scale; // In the units of the shape, before the object's scale.
        int half = Mathf.CeilToInt(radius / side);
        float share = side * side / (Mathf.PI * radius * radius);

        whole.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // The copies come from a sleeping object, so none starts to snow, or to split itself, before it is ready.
        gameObject.SetActive(false);
        Transform parent = transform.parent;

        for (int x = -half; x < half; x++)
        {
            for (int y = -half; y < half; y++)
            {
                Vector3 centre = new Vector3((x + 0.5f) * side, (y + 0.5f) * side, 0f);
                if (centre.magnitude > radius)
                    continue;
                AddPart(parent, centre, side, share);
            }
        }

        // The parts have taken over: the whole one stays asleep.
    }

    private void AddPart(Transform parent, Vector3 centre, float side, float share)
    {
        GameObject copy = Instantiate(gameObject, transform.position, transform.rotation, parent);
        copy.name = name + " (Part)";
        DestroyImmediate(copy.GetComponent<SnowInParts>()); // A part is not split again.
        ParticleSystem part = copy.GetComponent<ParticleSystem>();

        ParticleSystem.ShapeModule shape = part.shape;
        shape.shapeType = ParticleSystemShapeType.Rectangle;
        shape.position = centre;
        shape.scale = new Vector3(side, side, 1f);

        ParticleSystem.MainModule main = part.main;
        main.maxParticles = Mathf.CeilToInt(main.maxParticles * share * SpareFlakes);
        main.cullingMode = ParticleSystemCullingMode.Pause;

        ParticleSystem.EmissionModule emission = part.emission;
        emission.rateOverTimeMultiplier *= share;

        copy.SetActive(true); // Play On Awake and Prewarm: it is already snowing.
    }
}
