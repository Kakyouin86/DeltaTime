using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// (Rev-2026-12-27 #SNOW-PARTS1) The snow covers the whole track with one Particle System of 15,000 flakes,
/// so every flake was moved, checked against the ground and sent to the graphics card on every frame, also the
/// ones behind the camera. This splits it, when the race loads, into square parts with the same flakes per
/// square metre. A part the camera does not see is paused by Unity and costs nothing. The snow looks the same.
///
/// (Rev-2026-12-28 #SNOW-NEAR1) On a phone the parts are smaller, and the ones far from the camera rest too: a flake there is
/// two or three points on a small screen, and working them all out was a third of every frame. A computer draws them all.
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

    [Header("On a phone (#SNOW-NEAR1)")]
    [Tooltip("Side of each part on a phone, in metres.")]
    [SerializeField] private float phonePartSize = 100f;
    [Tooltip("On a phone, only the parts nearer to the camera than this snow, in metres. 0 = all of them, as on a computer.")]
    [SerializeField] private float phoneDistance = 220f;
    [Tooltip("The mist of the snow. On a phone its big soft clouds do not look for the ground: nobody sees where they touch it.")]
    [SerializeField] private ParticleSystem mist;
    [Tooltip("On a phone, the height the mist comes out at, in metres: just over the ground.")]
    [SerializeField] private float phoneMistHeight = 0f;

    // Room for the small ups and downs of a part's flakes, so none is missing.
    private const float SpareFlakes = 1.1f;

    private void Awake()
    {
        if (Application.isMobilePlatform && mist != null)
        {
            ParticleSystem.CollisionModule ground = mist.collision;
            ground.enabled = false;
            // Nothing stops it now, so it does not fall either: it comes out where it used to come to rest.
            ParticleSystem.MainModule main = mist.main;
            main.gravityModifierMultiplier = 0f;
            Vector3 place = mist.transform.position;
            mist.transform.position = new Vector3(place.x, phoneMistHeight, place.z);
        }

        ParticleSystem whole = GetComponent<ParticleSystem>();
        ParticleSystem.ShapeModule circle = whole.shape;
        float scale = transform.lossyScale.x;
        if (circle.shapeType != ParticleSystemShapeType.Circle || partSize <= 0f || scale <= 0f)
            return; // Not the snow this was made for: leave it as it is.

        float radius = circle.radius;
        bool phone = Application.isMobilePlatform && phoneDistance > 0f && phonePartSize > 0f;
        if (phone)
            partSize = phonePartSize;
        float side = partSize / scale; // In the units of the shape, before the object's scale.
        int half = Mathf.CeilToInt(radius / side);
        float share = side * side / (Mathf.PI * radius * radius);

        whole.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // The copies come from a sleeping object, so none starts to snow, or to split itself, before it is ready.
        gameObject.SetActive(false);
        Transform parent = transform.parent;
        SnowNearCamera near = phone ? new GameObject(name + " (Near Camera)").AddComponent<SnowNearCamera>() : null;
        if (near != null)
            near.Set(phoneDistance, partSize);

        for (int x = -half; x < half; x++)
        {
            for (int y = -half; y < half; y++)
            {
                Vector3 centre = new Vector3((x + 0.5f) * side, (y + 0.5f) * side, 0f);
                if (centre.magnitude > radius)
                    continue;
                ParticleSystem part = AddPart(parent, centre, side, share);
                if (near != null)
                    near.Add(part, transform.TransformPoint(centre));
            }
        }

        // The parts have taken over: the whole one stays asleep.
    }

    private ParticleSystem AddPart(Transform parent, Vector3 centre, float side, float share)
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
        return part;
    }
}

/// <summary>(#SNOW-NEAR1) Lets the parts of the snow far from the camera rest. A part that rests keeps its flakes where they are.</summary>
public class SnowNearCamera : MonoBehaviour
{
    private struct Part
    {
        public ParticleSystem snow;
        public Renderer picture;
        public Vector3 centre;
        public bool on;
    }

    private const float SecondsBetweenLooks = 0.1f;

    private readonly List<Part> parts = new List<Part>();
    private float distance, half, nextLook;

    public void Set(float metres, float side)
    {
        distance = metres;
        half = side * 0.5f;
    }

    public void Add(ParticleSystem snow, Vector3 centre)
    {
        parts.Add(new Part { snow = snow, picture = snow.GetComponent<Renderer>(), centre = centre, on = true });
    }

    private void LateUpdate()
    {
        if (Time.unscaledTime < nextLook)
            return;
        nextLook = Time.unscaledTime + SecondsBetweenLooks;
        Camera eye = Camera.main;
        if (eye == null)
            return;
        Vector3 from = eye.transform.position;
        for (int i = 0; i < parts.Count; i++)
        {
            Part part = parts[i];
            if (part.snow == null)
                continue;
            // To the nearest side of its square, seen from above.
            float x = Mathf.Max(0f, Mathf.Abs(part.centre.x - from.x) - half);
            float z = Mathf.Max(0f, Mathf.Abs(part.centre.z - from.z) - half);
            bool on = x * x + z * z < distance * distance;
            if (on == part.on)
                continue;
            part.on = on;
            part.picture.enabled = on;
            if (on)
                part.snow.Play(false);
            else
                part.snow.Pause(false);
            parts[i] = part;
        }
    }
}
