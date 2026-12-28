using Rewired;
using UnityEngine;

/// <summary>
/// The player car: a Rigidbody pushed by force, with steering modes, side grip, Brake / Handbrake, step-up, ground
/// rays, mesh tilt, wheels, dust, engine / skid sounds, lap timing (best lap shown; the race ends after Race Manager > Total Laps), Reset to the last lap
/// gate and the fall reset. In Stage 01 it is on "Player (Star Sparrow)", the car the player drives ("Player (Car) v2"
/// is a switched-off copy). Key I (Rewired action "Enable AI") switches on The AI, the computer car.
/// </summary>
public class CarControllerV2 : MonoBehaviour
{
    /// <summary>
    /// Determines how the car applies steering input.
    /// </summary>
    public enum SteeringMode
    {
        /// <summary>
        /// Standard: car only turns when accelerating forward.
        /// </summary>
        Simple,

        /// <summary>
        /// Allows turning even when coasting or moving backward.
        /// </summary>
        WithInertia,

        /// <summary>
        /// Turn strength scales proportionally with current speed.
        /// </summary>
        SpeedScaled
    }

    /// <summary>
    /// Determines lateral friction / side-sliding behavior of the car.
    /// </summary>
    public enum LateralFrictionMode
    {
        /// <summary>No extra lateral friction applied (slippery).</summary>
        None,

        /// <summary>Limit lateral sliding to 50% of default (semi-grippy).</summary>
        Clamp50Percent,

        /// <summary>Limit lateral sliding to 25% of default (very grippy).</summary>
        Clamp25Percent
    }

    /// <summary>
    /// Determines which braking method to use.
    /// </summary>
    public enum BrakeMode
    {
        /// <summary>Normal brake using the existing brakeForce.</summary>
        Normal,

        /// <summary>Soft brake: applies a reduced factor (like 0.9) to slow down more gently.</summary>
        Soft
    }

    /// <summary>
    /// Determines which wheels apply force.
    /// </summary>
    public enum DriveType
    {
        /// <summary>Force applied at the center (neutral behavior).</summary>
        Center,

        /// <summary>Front-wheel drive: car pushes from front, rear rotates more smoothly.</summary>
        FrontWheel,

        /// <summary>Rear-wheel drive: car tends to lift front slightly and rear can slide more easily.</summary>
        RearWheel
    }

    /// <summary>
    /// Determines if we want to use Hover Effect or not.
    /// </summary>
    public enum HoverEffectMode
    {
        /// <summary>Hover Off.</summary>
        Off,
        /// <summary>>Hover On.</summary>
        On
    }

    /// <summary>
    /// Debug mode toggle.
    /// </summary>
    public enum DebugMode
    {
        /// <summary>Debugging disabled.</summary>
        Off,

        /// <summary>Debugging enabled.</summary>
        On
    }
    [Header("AI")]
    [Tooltip("The computer car that key I (Enable AI) switches on, to watch it drive the track (on the itch.io page).")]
    public GameObject theAI;

    [Header("Debug Settings")]
    [Tooltip("Off / On. On = draws the drive-force ray and logs drive type, torque, grounded, steering and movement to the Console every frame (a lot of logs).")]
    public DebugMode debugMode = DebugMode.Off;

    [Header("Rewired")]
    [Tooltip("Rewired player whose actions drive this car (0 = the first player).")]
    public int playerId = 0;
    [Tooltip("Runtime: the Rewired player for Player Id, taken in Awake (read only, set by the game).")]
    public Player player;

    [Header("Speed & Torque")]
    [Tooltip("Engine push: stick x this x the physics time step, in newtons (5000 at 50 steps per second = 100 N). Used forward and in reverse.")]
    public float acceleration = 5000f;
    [Tooltip("Top speed in m/s while on the ground (the velocity is cut to it). Also sets the engine pitch, the turn rate in Speed Scaled steering and the top-down camera distance.")]
    public float maxSpeed = 50f;
    [Tooltip("Turn rate in degrees per second at full steering (Simple and With Inertia steering; Speed Scaled uses Max Speed instead).")]
    public float turnSpeed = 100f;
    [Tooltip("Brake (Rewired action \"Brake\"): a push against the movement of this x the physics time step, in newtons. The Handbrake uses 1.2 x this at the Rear Force Point.")]
    public float brakeForce = 3000f;
    [Tooltip("Runtime: speed in m/s (read only, set by the game).")]
    public float currentSpeed;
    [Tooltip("Speed in m/s at which steering reaches full strength in With Inertia and Speed Scaled; slower = weaker turning. Lower = sharper turns at low speed.")]
    public float inertiaFactor = 10f;
    private Vector3 lastPosition;
    private float movedDistance;       // (#DT-DUST2) by physics step, not by frame
    private bool isMoving, slowingDown;
    private float lastDustStepTime;

    [Header("Brake Settings")]
    [Tooltip("Normal = full Brake Force. Soft = Brake Force x Soft Brake Factor.")]
    public BrakeMode brakeMode = BrakeMode.Normal;
    [Tooltip("Soft brake mode only: multiplier on Brake Force (0-1; 0.9 = 90%).")]
    public float softBrakeFactor = 0.9f;

    [Header("Steering / Friction Options")]
    [Tooltip("Simple = turns only above 1 m/s with the throttle held. With Inertia = turns whenever moving, weaker at low speed, reversed when backing up. Speed Scaled = like With Inertia, but the turn rate is Max Speed instead of Turn Speed.")]
    public SteeringMode steeringMode = SteeringMode.WithInertia;
    [Tooltip("Side grip, applied every physics step. None = the car keeps its sideways slide. Clamp 50 Percent = half the sideways speed is removed. Clamp 25 Percent = only a quarter is kept (most grip).")]
    public LateralFrictionMode lateralFrictionMode = LateralFrictionMode.Clamp50Percent;

    [Header("Ground Check")]
    [Tooltip("Runtime: on when either ground ray hits the ground; driving, steering and the speed cap only work then (read only, set by the game).")]
    public bool isGrounded;
    [Tooltip("Layers counted as ground by the ground rays, the step-up ray and the mesh tilt ray.")]
    public LayerMask groundLayer;
    [Tooltip("Start of the first ground ray, cast down from the car.")]
    public Transform groundRayPoint;
    [Tooltip("Length of both ground rays in world units; longer = the car counts as grounded higher above the road.")]
    public float groundCheckDistance = 1.5f;

    [Header("Air Control")]
    [Tooltip("Extra fall acceleration while in the air, in m/s² (force = this x mass).")]
    public float airGravity = 20f; // Extra downward force when airborne
    [Tooltip("Rigidbody linear damping while in the air (on the ground the Rigidbody's own damping is used).")]
    public float airDrag = 0.1f; // Reduce drag in air for smoother falling

    [Header("Mesh / Visual Rotation")]
    [Tooltip("Start of the second ground ray and of the mesh tilt ray.")]
    public Transform angleRayPoint; // Point to cast ray from
    [Tooltip("Child model that tilts to match the ground slope (and bobs with the hover effect). Empty = no tilt.")]
    public Transform meshTransform; // Child mesh to rotate
    [Tooltip("Length of the mesh tilt ray in world units.")]
    public float meshRayLength = 2f; // How far down to check terrain
    [Tooltip("How fast the model tilts to the ground slope (higher = faster; scaled by time).")]
    public float meshRotationSpeed = 5f; // Smooth interpolation

    [Header("Step-Up / Ramp Grace")]
    [Tooltip("Step-up: a ray in front of the car looks down this far (+0.1, world units); when it hits closer than this, the car is raised by the difference each physics step. 0 = off.")]
    public float maxStepHeight = 0.7f; // Max step car can climb
    [Tooltip("Height above the car's pivot where the step-up ray starts (world units).")]
    public float stepOriginHeight = 0.1f; // How much above base to cast ray from
    [Tooltip("How far in front of the car the step-up ray starts (world units).")]
    public float forwardCheckDistance = 0.5f; // Look-ahead distance

    [Header("Wheels")]
    [Tooltip("Front left wheel model, turned with the steering (its rest angle is 180 degrees). Empty = none.")]
    public Transform frontLeftWheel;
    [Tooltip("Front right wheel model, turned with the steering. Empty = none.")]
    public Transform frontRightWheel;
    [Tooltip("How far the front wheels turn at full steering, in degrees (visual only).")]
    public float maxWheelTurn = 25f; // Maximum wheel rotation in degrees

    [Header("Dust Trail")]
    [Tooltip("Dust particle systems whose emission rate the car drives.")]
    public ParticleSystem[] dustTrail;
    [Tooltip("Dust particles per second while on the ground and moving, when steering hard or slowing down.")]
    public float maxEmission = 25f;
    [Tooltip("How fast the dust rate falls back to 0, in particles per second, per second.")]
    public float emissionFadeSpeed = 50f;
    [Tooltip("Runtime: current dust particles per second (read only, set by the game).")]
    public float emissionRate;

    [Header("Drive Type")]
    [Tooltip("Where the engine push is applied. Center = the Rigidbody's center. Front Wheel = at Front Force Point (pulls). Rear Wheel = at Rear Force Point (pushes). A missing point falls back to Center.")]
    public DriveType driveType = DriveType.Center;
    [Tooltip("Where the push is applied in Front Wheel drive (green gizmo).")]
    public Transform frontForcePoint;
    [Tooltip("Where the push is applied in Rear Wheel drive, and where the Handbrake acts (yellow gizmo). Empty = no handbrake.")]
    public Transform rearForcePoint;

    [Header("Hover Effect (Visual Only)")]
    [Tooltip("Off / On. On = the model bobs up and down and wobbles (visual only; needs Mesh Transform).")]
    public HoverEffectMode hoverEffect = HoverEffectMode.Off;
    [Tooltip("Hover: the most the model moves up or down, in world units.")]
    public float hoverAmplitude = 0.25f;
    [Tooltip("Hover: speed of the bobbing (higher = faster).")]
    public float hoverFrequency = 1f;
    [Tooltip("Hover: the most pitch / roll wobble added each frame, in degrees.")]
    public float tiltAmount = 0.35f;

    [Header("Checkpoint & Laps")]
    [Tooltip("Runtime: index in RaceManager.allCheckpoints of the next lap gate to pass (read only, set by the game).")]
    public int nextCheckpoint;
    [Tooltip("(#DT-LAP1) Runtime: on from the start until the car first crosses the finish line (the last lap gate). (#DT-LAP2) The car starts about 37 m behind the line: no clock runs until it crosses it (lap and race time from 0 at the line), so every lap is the same length (read only, set by the game).")]
    public bool beforeFirstLine = true;
    [Tooltip("Runtime: lap number shown on the HUD as lap/total, starting at 1; after the last lap (Race Manager > Total Laps) the race ends (read only, set by the game).")]
    public int currentLap = 1;
    [Tooltip("(2026-12-19 #DT-RACEEND1) Runtime: seconds since the car first crossed the start line (#DT-LAP2), all laps together; the time on the results screen (read only, set by the game).")]
    public float raceTime;
    [Tooltip("Runtime: seconds on the current lap (read only, set by the game).")]
    public float lapTime;
    private float nextLapTimeShown;   // (#HUD-RATE1)
    [Tooltip("Runtime: best lap in seconds, 0 = none yet; it starts with the one kept from other sessions (#DT-BESTLAP1; read only, set by the game).")]
    public float bestLapTime;

    [Header("Reset To Track")]
    [Tooltip("Seconds after a reset (and from the start) before the Rewired action \"Reset\" works again; it only counts down after the countdown.")]
    public float resetCooldown = 2f;
    [Tooltip("Runtime: seconds left before Reset works again (read only, set by the game).")]
    public float resetCounter;
    [Tooltip("(2026-12-19 #DT-FALL1) The car goes back to the last lap gate by itself when it falls this far below the "
        + "lowest checkpoint of the track (off the edge of the map). 0 = never.")]
    public float fallResetDepth = 30f;
    private float fallResetY = float.NegativeInfinity;

    [Header("Audio")]
    [Tooltip("Engine loop; its pitch goes from 1 (stopped) to 2.5 (top speed). Empty = no engine sound.")]
    public AudioSource engineSFX;
    [Tooltip("Skid sound: full volume while on the ground, steering hard and moving; otherwise it fades out. Empty = none.")]
    public AudioSource skidSoundSFX;
    [Tooltip("How fast the skid sound fades out, in volume (0-1) per second. 0 = it never fades.")]
    public float skidSFXFadeSpeed = 2f;

    [Header("Components")]
    [Tooltip("Car model object put back to local position and rotation zero when the car is reset to a gate.")]
    public GameObject theMesh;
    [Tooltip("Runtime: the Rigidbody on this object, taken in Awake (read only, set by the game).")]
    public Rigidbody theRB;
    [Tooltip("Runtime: the Rigidbody's mass at Awake (kept, not used) (read only, set by the game).")]
    public float originalMass;
    [Tooltip("Runtime: the Rigidbody's linear damping at Awake, used while on the ground (read only, set by the game).")]
    public float originalLinearDamping;
    [Tooltip("Runtime: the Rigidbody's angular damping at Awake (kept, not used) (read only, set by the game).")]
    public float originalAngularDamping;
    [Tooltip("Runtime: Mesh Transform's local position at Awake, the center of the hover bob (read only, set by the game).")]
    public Vector3 meshBaseLocalPos;

    [Tooltip("Runtime: throttle from the Rewired axis \"Vertical\", -1 to 1 (read only, set by the game).")]
    public float moveInput; // W/S
    [Tooltip("Runtime: steering from the Rewired axis \"Horizontal\", -1 to 1 (read only, set by the game).")]
    public float turnInputLocal; // A/D
    [Tooltip("Runtime: on while the Rewired action \"Brake\" is held (read only, set by the game).")]
    public bool brakeInput;

    private RigidbodyInterpolation sceneInterpolation;   // (#DT-SMOOTH1)
    private const float LandingAirSeconds = 0.35f;
    private float airTime;   // (#VIBRATE1)

    void Awake()
    {
        player = ReInput.players.GetPlayer(playerId);
        theRB = GetComponent<Rigidbody>();
        sceneInterpolation = theRB.interpolation;
        originalMass = theRB.mass;
        originalLinearDamping = theRB.linearDamping;
        originalAngularDamping = theRB.angularDamping;
        theRB.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
        if (meshTransform != null)
            meshBaseLocalPos = meshTransform.localPosition;

        resetCounter = resetCooldown;
    }

    void Start()
    {
        // (2026-12-19 #DT-AWAKE1) Was in Awake: UIManager.instance could still be empty there (Awake order is not fixed).
        ShowLap();

        // (2026-12-25 #DT-BESTLAP1) The best lap of other sessions (it was forgotten at every restart).
        bestLapTime = PlayerPrefs.GetFloat(BestLapKey, 0f);
        lapWithCheat = DeltaTimeCheatPanel.CurrentSpeed != 1f;   // (2026-12-26 #DT-BESTLAP2)
        if (bestLapTime > 0f) UIManager.instance.bestLapTimeText.text = UIManager.FormatTime(bestLapTime);

        // (#DT-FALL1) The fall line: under the lowest checkpoint of the track.
        if (fallResetDepth > 0f && RaceManager.instance != null)
        {
            float lowest = float.PositiveInfinity;
            foreach (Checkpoint[] list in new[] { RaceManager.instance.allCheckpoints, RaceManager.instance.allCheckpointsAI })
                if (list != null)
                    foreach (Checkpoint c in list)
                        if (c != null) lowest = Mathf.Min(lowest, c.transform.position.y);
            if (!float.IsInfinity(lowest))
                fallResetY = lowest - fallResetDepth;
        }
    }

    void FixedUpdate()
    {
        currentSpeed = theRB.linearVelocity.magnitude;

        GroundCheck();

        // (2026-12-25 #VIBRATE1) Down again after a real jump: a bump does not count, nor the drop at the start.
        if (isGrounded && airTime > LandingAirSeconds && RaceManager.instance != null && !RaceManager.instance.isStarting
            && RaceManager.instance.playerCarV2 == this)
            GameVibration.Play(playerId, 0.4f, 0.12f);
        airTime = isGrounded ? 0f : airTime + Time.fixedDeltaTime;

        if (isGrounded)
        {
            theRB.linearDamping = originalLinearDamping;
        }

        else
        {
            // --- Air control ---
            theRB.linearDamping = airDrag;
            theRB.AddForce(Vector3.down * airGravity * theRB.mass, ForceMode.Force);
        }

        if (!isGrounded || RaceManager.instance.isStarting) return;

        // (#DT-RACEEND1) After the last lap the controls let go: the car rolls to a stop under the results screen.
        bool finished = RaceManager.instance.raceFinished;
        moveInput = finished ? 0f : Mathf.Clamp(player.GetAxis("Vertical") + DeltaTimeTouchControls.Axis("Vertical"), -1f, 1f); // W/S (#DT-TOUCH1: and the finger buttons)
        turnInputLocal = finished ? 0f : Mathf.Clamp(player.GetAxis("Horizontal") + DeltaTimeTouchControls.Axis("Horizontal"), -1f, 1f); // A/D
        brakeInput = player.GetButton("Brake");

        // --- Calculate forward force ---
        Vector3 forwardForce = transform.forward * moveInput * acceleration * Time.fixedDeltaTime;

        // --- Torque Debug ---
        Vector3 forcePoint = theRB.position; // default center
        if (driveType == DriveType.FrontWheel && frontForcePoint != null) forcePoint = frontForcePoint.position;
        if (driveType == DriveType.RearWheel && rearForcePoint != null) forcePoint = rearForcePoint.position;

        Vector3 torque = Vector3.Cross(forcePoint - theRB.worldCenterOfMass, forwardForce);

        if (debugMode == DebugMode.On)
        {
            Debug.DrawRay(forcePoint, transform.forward * 2f, Color.red);
            Debug.Log("DriveType: " + driveType + " | Torque magnitude: " + torque.magnitude);
        }

        // --- Apply force based on DriveType ---
        switch (driveType)
        {
            case DriveType.Center:
                theRB.AddForce(forwardForce);
                break;
            case DriveType.FrontWheel:
                if (frontForcePoint != null)
                    theRB.AddForceAtPosition(forwardForce, frontForcePoint.position);
                else
                    theRB.AddForce(forwardForce); // fallback
                break;
            case DriveType.RearWheel:
                if (rearForcePoint != null)
                    theRB.AddForceAtPosition(forwardForce, rearForcePoint.position);
                else
                    theRB.AddForce(forwardForce); // fallback
                break;
        }

        // --- Regular Brake ---
        if (brakeInput && theRB.linearVelocity.sqrMagnitude > 0.01f) // Solo si estamos moviéndonos
        {
            float factor = brakeMode == BrakeMode.Normal ? 1f : softBrakeFactor;
            Vector3 brake = -theRB.linearVelocity.normalized * brakeForce * factor * Time.fixedDeltaTime;
            theRB.AddForce(brake);
        }

        // --- Handbrake (rear wheels only) ---
        bool handbrakeInput = player.GetButton("Handbrake") || DeltaTimeTouchControls.Held("Handbrake");
        if (handbrakeInput && rearForcePoint != null && theRB.linearVelocity.sqrMagnitude > 0.01f)
        {
            Vector3 rearVel = theRB.GetPointVelocity(rearForcePoint.position);
            if (rearVel.sqrMagnitude > 0.01f)
            {
                Vector3 rearBrakeForce = -rearVel.normalized * brakeForce * 1.2f * Time.fixedDeltaTime;
                theRB.AddForceAtPosition(rearBrakeForce, rearForcePoint.position);
            }
        }

        // --- Step-Up / Ramp Grace ---
        Vector3 stepOrigin = transform.position + Vector3.up * stepOriginHeight;
        RaycastHit stepHit;
        Vector3 forwardOffset = transform.forward * forwardCheckDistance;

        if (Physics.Raycast(stepOrigin + forwardOffset, -transform.up, out stepHit, maxStepHeight + 0.1f, groundLayer))
        {
            float stepOffset = maxStepHeight - stepHit.distance;
            if (stepOffset > 0f)
            {
                theRB.position += Vector3.up * stepOffset;
            }
        }

        // --- Limit speed ---
        if (theRB.linearVelocity.magnitude > maxSpeed)
        {
            theRB.linearVelocity = theRB.linearVelocity.normalized * maxSpeed;
        }

        // --- Steering ---
        float forwardVel = Vector3.Dot(theRB.linearVelocity, transform.forward);
        float directionSign = Mathf.Sign(forwardVel);
        float speedFactor = Mathf.Clamp01(theRB.linearVelocity.magnitude / inertiaFactor);

        switch (steeringMode)
        {
            case SteeringMode.Simple:
                if (theRB.linearVelocity.magnitude > 1f && Mathf.Abs(moveInput) > 0f)
                {
                    float turn = turnInputLocal * turnSpeed * Time.fixedDeltaTime;
                    theRB.MoveRotation(theRB.rotation * Quaternion.Euler(0f, turn, 0f));
                }
                break;

            case SteeringMode.WithInertia:
                if (theRB.linearVelocity.sqrMagnitude > 0.01f)
                {
                    float turn = turnInputLocal * turnSpeed * Time.fixedDeltaTime * speedFactor * directionSign;
                    theRB.MoveRotation(theRB.rotation * Quaternion.Euler(0f, turn, 0f));
                }
                break;

            case SteeringMode.SpeedScaled:
                if (theRB.linearVelocity.sqrMagnitude > 0.01f)
                {
                    float turn = turnInputLocal * maxSpeed * Time.fixedDeltaTime * speedFactor * directionSign;
                    theRB.MoveRotation(theRB.rotation * Quaternion.Euler(0f, turn, 0f));
                }
                break;
        }

        // --- Lateral friction ---
        Vector3 localVel = transform.InverseTransformDirection(theRB.linearVelocity);
        switch (lateralFrictionMode)
        {
            case LateralFrictionMode.Clamp50Percent:
                localVel.x *= 0.5f;
                break;
            case LateralFrictionMode.Clamp25Percent:
                localVel.x *= 0.25f;
                break;
            case LateralFrictionMode.None:
                break;
        }
        theRB.linearVelocity = transform.TransformDirection(localVel);
    }

    void LateUpdate()
    {
        if (meshTransform == null || angleRayPoint == null) return;

        RaycastHit hit;
        if (Physics.Raycast(angleRayPoint.position, -transform.up, out hit, meshRayLength, groundLayer))
        {
            // Get the terrain normal
            Vector3 normal = hit.normal;

            // Compute target rotation: align mesh 'up' with normal, keep forward
            Quaternion targetRot = Quaternion.FromToRotation(meshTransform.up, normal) * meshTransform.rotation;

            // Smoothly interpolate to target rotation
            meshTransform.rotation = Quaternion.Slerp(meshTransform.rotation, targetRot, meshRotationSpeed * Time.deltaTime);
        }

        if (hoverEffect == HoverEffectMode.On && meshTransform != null)
        {
            float time = Time.time * hoverFrequency;
            float yOffset = (Mathf.PerlinNoise(time, 0f) - 0.5f) * 2f * hoverAmplitude;
            float pitch = (Mathf.PerlinNoise(0f, time) - 0.5f) * 2f * tiltAmount;
            float roll = (Mathf.PerlinNoise(time, time) - 0.5f) * 2f * tiltAmount;
            meshTransform.localPosition = meshBaseLocalPos + Vector3.up * yOffset;
            Quaternion tiltRot = Quaternion.Euler(pitch, 0f, roll);
            meshTransform.localRotation = meshTransform.localRotation * tiltRot;
        }
    }

    /// <summary>(2026-12-25 #DT-SMOOTH1) With Settings > Smooth Motion the car is drawn in between the physics steps.
    /// Off = the Rigidbody's Interpolate of the scene.</summary>
    void ApplySmoothMotion()
    {
        RigidbodyInterpolation wanted = DeltaTimeSettings.SmoothMotionOn ? RigidbodyInterpolation.Interpolate : sceneInterpolation;
        if (theRB.interpolation != wanted) theRB.interpolation = wanted;
    }

    void Update()
    {
        ApplySmoothMotion();

        // (#DT-PAUSE1) While the race is paused (Esc) nothing here runs: R moved the car under the pause screen.
        if (UIManager.instance != null && UIManager.instance.isPaused)
            return;
        // (#DT-RACEEND1) Race over: no keys, no clock (the results screen shows the time).
        if (RaceManager.instance != null && RaceManager.instance.raceFinished)
            return;

        // Key I (Enable AI): switches on the computer car (the itch.io page: "una IA que maneja sola para ver la pista").
        if (((player.GetButton("Enable AI") && !DeltaTimeCheatPanel.StillHeld("Enable AI")) || DeltaTimeTouchControls.Down("Enable AI")) && theAI != null && !theAI.activeSelf)
            SetComputerCar(true, "key I");

        // (#DT-FALL1) Off the edge of the map: back to the last gate (it fell for good before).
        if (transform.position.y < fallResetY)
        {
            GameDiagnostics.Event("Car", "Fell off the track at " + transform.position.ToString("F0") + ": back to gate " + (LastGate + 1), this);
            ResetToTrack();
        }

        if (!RaceManager.instance.isStarting)
        {
            if (resetCounter > 0)
            {
                resetCounter -= Time.deltaTime;
            }

            if (((player.GetButton("Reset") && !DeltaTimeCheatPanel.StillHeld("Reset")) || DeltaTimeTouchControls.Down("Reset")) && resetCounter <= 0)
            {
                ResetToTrack();   // (#DT-RESET1) also puts the mesh straight
            }

            // (#DT-LAP2) No clock until the car first crosses the start line: the run-up from the start position is not timed.
            if (!beforeFirstLine)
            {
                lapTime += Time.deltaTime;
                raceTime += Time.deltaTime;   // (#DT-RACEEND1)
            }

            // (2026-12-28 #HUD-RATE1) With fingers (a phone) ten times a second, not on every frame: each change draws the HUD again.
            if (!DeltaTimeTouchControls.InUse || Time.unscaledTime >= nextLapTimeShown)
            {
                nextLapTimeShown = Time.unscaledTime + 0.1f;
                var ts = System.TimeSpan.FromSeconds(lapTime);
                UIManager.instance.currentLapTimeText.text = string.Format("{0:00}:{1:00}.{2:000}", ts.Minutes, ts.Seconds, ts.Milliseconds);
            }

            // --- Calculate movement from position ---
            // (#DT-SMOOTH1) By the physics position, not the drawn one: the dust is the same with Smooth Motion on or off.
            // (#DT-DUST2) Only on frames with a new physics step, and per step: on a fast screen the body stands still between steps, so
            // "slowing down" was never true from about 100 fps and the braking dust did not show.
            int steps = Mathf.RoundToInt((Time.fixedTime - lastDustStepTime) / Time.fixedDeltaTime);
            if (steps > 0)
            {
                float moved = (theRB.position - lastPosition).magnitude / steps;
                isMoving = moved > 0.01f;
                slowingDown = isMoving && moved < movedDistance;
                movedDistance = moved;
                lastPosition = theRB.position;
                lastDustStepTime = Time.fixedTime;
            }

            float turnInput = Mathf.Clamp(player.GetAxis("Horizontal") + DeltaTimeTouchControls.Axis("Horizontal"), -1f, 1f);

            if (debugMode == DebugMode.On)
            {
                Debug.Log($"Grounded: {isGrounded} | TurnInput: {turnInput:F2} | Moved: {movedDistance:F3} | SlowingDown: {slowingDown}");
            }

            // --- DustTrail logic ---
            if (isGrounded && (Mathf.Abs(turnInput) > 0.5f || slowingDown) && isMoving)
                emissionRate = maxEmission;
            else
                emissionRate = Mathf.MoveTowards(emissionRate, 0f, emissionFadeSpeed * Time.deltaTime);

            for (int i = 0; i < dustTrail.Length; i++)
            {
                var emissionModule = dustTrail[i].emission;
                emissionModule.rateOverTime = emissionRate;
            }

            // --- Wheels rotation ---
            if (frontLeftWheel != null)
                frontLeftWheel.localRotation = Quaternion.Euler(
                    frontLeftWheel.localRotation.eulerAngles.x,
                    (turnInput * maxWheelTurn) - 180,
                    frontLeftWheel.localRotation.eulerAngles.z
                );
            if (frontRightWheel != null)
                frontRightWheel.localRotation = Quaternion.Euler(
                    frontRightWheel.localRotation.eulerAngles.x,
                    turnInput * maxWheelTurn,
                    frontRightWheel.localRotation.eulerAngles.z
                );

            // --- SFX Sound ---
            if (engineSFX != null)
            {
                engineSFX.pitch = 1f + ((theRB.linearVelocity.magnitude / maxSpeed) * 1.5f);
            }

            if (skidSoundSFX != null)
            {
                if (isGrounded && Mathf.Abs(turnInput) > 0.5f && theRB.linearVelocity.magnitude >= .5f)
                {
                    if (!skidSoundSFX.isPlaying)
                    {
                        skidSoundSFX.Play();
                    }
                    skidSoundSFX.volume = 1f;
                }

                else
                {
                    skidSoundSFX.volume = Mathf.MoveTowards(
                        skidSoundSFX.volume,
                        0f,
                        skidSFXFadeSpeed * Time.deltaTime
                    );

                    /*if (skidSoundSFX.volume <= 0.01f)
                    {
                        skidSoundSFX.Stop();
                    }*/
                }
            }
        }
    }

    void GroundCheck()
    {
        isGrounded = false;
        RaycastHit hit;

        if (groundRayPoint != null && Physics.Raycast(groundRayPoint.position, -transform.up, out hit, groundCheckDistance, groundLayer))
            isGrounded = true;

        if (angleRayPoint != null && Physics.Raycast(angleRayPoint.position, -transform.up, out hit, groundCheckDistance, groundLayer))
            isGrounded = true;
    }

    void OnDrawGizmos()
    {
        // --- Ground check rays ---
        if (groundRayPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(groundRayPoint.position, groundRayPoint.position - transform.up * groundCheckDistance);
        }
        if (angleRayPoint != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(angleRayPoint.position, angleRayPoint.position - transform.up * groundCheckDistance);
        }

        // --- Force points ---
        if (frontForcePoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(frontForcePoint.position, 0.1f);
        }
        if (rearForcePoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(rearForcePoint.position, 0.1f);
        }

        // --- Center force ---
        if (theRB != null && driveType == DriveType.Center)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(theRB.position, theRB.position + transform.forward * 2f);
        }

        // --- Step-Up Gizmo ---
        Gizmos.color = Color.magenta;
        Vector3 stepOrigin = transform.position + Vector3.up * stepOriginHeight;
        Vector3 forwardOffset = transform.forward * forwardCheckDistance;
        Gizmos.DrawLine(stepOrigin + forwardOffset, stepOrigin + forwardOffset - transform.up * maxStepHeight);
    }

    public void CheckpointHit(int cpNumber)
    {
        // (2026-12-19 #DT-LAP1) The first time over the finish line the lap clock starts again from 0 (the run-up from the
        // start position is not part of lap 1). Only while no lap gate has been passed yet.
        int finishLine = RaceManager.instance.allCheckpoints.Length - 1;
        if (beforeFirstLine && nextCheckpoint == 0 && currentLap == 1 && cpNumber == finishLine && finishLine > 0)
        {
            beforeFirstLine = false;
            GameDiagnostics.Event("Race", "Crossed the start line: the clocks start (#DT-LAP2)", this);
        }

        if (cpNumber == nextCheckpoint)
        {
            beforeFirstLine = false;
            nextCheckpoint++;

            if (nextCheckpoint == RaceManager.instance.allCheckpoints.Length)
            {
                nextCheckpoint = 0;
                LapCompleted();
            }
        }
    }

    /// <summary>(2026-12-25 #DT-BESTLAP1) Where the best lap is kept between sessions, in seconds.</summary>
    public const string BestLapKey = "DeltaTime.BestLap";
    private bool lapWithCheat;   // Next gate or another game speed was used in this lap: its time is not a real one, it is not kept

    /// <summary>(#DT-BESTLAP1) The F2 panel's Next gate, and its Speed (#DT-BESTLAP2): this lap does not count as a record.</summary>
    public void MarkLapAsCheated() { lapWithCheat = true; }

    /// <summary>(#DT-BESTLAP1) A real lap faster than the kept one replaces it, on disk at once.</summary>
    void KeepBestLap(float seconds)
    {
        float kept = PlayerPrefs.GetFloat(BestLapKey, 0f);
        if (seconds <= 0f || (kept > 0f && seconds >= kept)) return;
        PlayerPrefs.SetFloat(BestLapKey, seconds);
        PlayerPrefs.Save();
        GameDiagnostics.Event("Race", "New best lap kept: " + seconds.ToString("F3") + " s", this);
    }

    public void LapCompleted()
    {
        if (!lapWithCheat) KeepBestLap(lapTime);
        lapWithCheat = DeltaTimeCheatPanel.CurrentSpeed != 1f;   // (#DT-BESTLAP2) another speed goes on into this lap
        GameDiagnostics.Event("Race", "Lap " + currentLap + " in " + lapTime.ToString("F3") + " s", this);
        currentLap++;

        if (lapTime < bestLapTime || bestLapTime == 0)
        {
            bestLapTime = lapTime;
        }

        lapTime = 0f;

        var ts = System.TimeSpan.FromSeconds(bestLapTime);
        UIManager.instance.bestLapTimeText.text = string.Format("{0:00}:{1:00}.{2:000}", ts.Minutes, ts.Seconds, ts.Milliseconds);

        // (2026-12-19 #DT-RACEEND1) After the last lap the race ends: the results screen with the time, Restart, Exit.
        // It went on for ever before (the results screen was never shown). Total Laps 0 = no end (time trial).
        int total = RaceManager.instance.totalLaps;
        if (total > 0 && currentLap > total)
        {
            currentLap = total;
            ShowLap();
            RaceManager.instance.FinishRace();
            return;
        }
        ShowLap();
    }

    /// <summary>Switches the computer car (The AI) on or off: key I (on only) and the F2 panel's Computer car switch (#DT-KEYS1).</summary>
    public void SetComputerCar(bool on, string how)
    {
        if (theAI == null || theAI.activeSelf == on)
            return;
        theAI.SetActive(on);
        GameDiagnostics.Event("Race", "Computer car switched " + (on ? "on" : "off") + " (" + how + ")", this);
    }

    /// <summary>(#DT-RACEEND1) The HUD lap counter: "lap/total" (just the lap when Total Laps is 0).</summary>
    void ShowLap()
    {
        int total = RaceManager.instance != null ? RaceManager.instance.totalLaps : 0;
        UIManager.instance.lapCounterText.text = total > 0 ? currentLap + "/" + total : currentLap.ToString();
    }

    /// <summary>The last lap gate the car passed (the one before Next Checkpoint).</summary>
    public int LastGate
    {
        get
        {
            int gate = nextCheckpoint - 1;
            return gate < 0 ? RaceManager.instance.allCheckpoints.Length - 1 : gate;
        }
    }

    public void ResetToTrack()
    {
        PlaceAtGate(LastGate);
        resetCounter = resetCooldown;
    }

    /// <summary>(2026-12-19 #DT-RESET1) Puts the car on a lap gate, stopped and facing the road. The reset kept the
    /// heading the car had (after a spin it faced a wall or the wrong way) and its spin.</summary>
    public void PlaceAtGate(int gate)
    {
        Checkpoint[] gates = RaceManager.instance.allCheckpoints;
        gate = Mathf.Clamp(gate, 0, gates.Length - 1);
        Vector3 pos = gates[gate].transform.position;

        // Facing the road: towards the computer cars' next checkpoint after this gate (they follow the road; the
        // lap gates are in their list), or towards the next lap gate.
        Vector3 ahead = Vector3.zero;
        Checkpoint[] path = RaceManager.instance.allCheckpointsAI;
        int onPath = path != null ? System.Array.IndexOf(path, gates[gate]) : -1;
        if (onPath >= 0 && path.Length > 1)
            ahead = path[(onPath + 1) % path.Length].transform.position - pos;
        if (new Vector3(ahead.x, 0f, ahead.z).sqrMagnitude < 0.01f)
            ahead = gates[(gate + 1) % gates.Length].transform.position - pos;
        ahead.y = 0f;
        Quaternion rot = ahead.sqrMagnitude > 0.01f ? Quaternion.LookRotation(ahead.normalized, Vector3.up) : transform.rotation;

        if (theMesh != null)
        {
            theMesh.transform.localPosition = Vector3.zero;
            theMesh.transform.localRotation = Quaternion.identity;
        }
        transform.SetPositionAndRotation(pos, rot);
        theRB.position = pos;
        theRB.rotation = rot;
        theRB.linearVelocity = Vector3.zero;
        theRB.angularVelocity = Vector3.zero;
        lastPosition = pos;

        moveInput = 0f;
        turnInputLocal = 0f;
    }

    /// <summary>(#DT-CHEATS1) Best lap back to empty.</summary>
    public void ClearBestLap()
    {
        bestLapTime = 0f;
        PlayerPrefs.DeleteKey(BestLapKey);   // (#DT-BESTLAP1)
        PlayerPrefs.Save();
        UIManager.instance.bestLapTimeText.text = "--:--.---";   // (#DT-TIME1) as at the start: no best lap yet
    }
}