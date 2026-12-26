using UnityEngine;
using Rewired;

/// <summary>
/// Old (V1) car controller: a Rigidbody in a child (the sphere) pushed by force, two ground rays, wheels, dust,
/// engine / skid sounds, lap timing, Reset to the last lap gate, and an AI mode (Is AI) that drives along
/// RaceManager.allCheckpointsAI. In Stage 01 it is only on two switched-off objects: "Player (Car) v1" (the old
/// player car) and "Firetruck (AI)", which key I (Rewired action "Enable AI") switches on to drive the road by
/// itself. The car the player drives uses CarControllerV2.
/// </summary>
public class CarController : MonoBehaviour
{
    [Header("AI")]
    [Tooltip("Object switched on while the Rewired action \"Enable AI\" (key I) is held. Empty = nothing.")]
    public GameObject theAI;
    [Tooltip("On = the car drives itself along RaceManager.allCheckpointsAI (the road points). Off = the player drives it; a player car turns this on by itself after the last lap (Total Laps).")]
    public bool isAI = false;
    [Tooltip("Index in RaceManager.allCheckpointsAI of the road point the AI drives to; the value here is the first one. Changes during the race.")]
    public int currentTarget;
    [Tooltip("Runtime: world point the AI steers to (the road point plus a random offset) (read only, set by the game).")]
    public Vector3 targetPoint;
    [Tooltip("AI only: how much the AI throttle (0-1) moves toward its goal each frame (per frame, not per second). 1 = changes at once.")]
    public float aiAccelerateSpeed = 1f;
    [Tooltip("AI only: throttle (0-1) the AI eases to while its target is more than AI Max Turn degrees off its nose (0.8 = 80%).")]
    public float aiTurnSpeed = .8f;
    [Tooltip("AI only: when the car is closer than this to its target point (world units, height ignored), it heads to the next road point.")]
    public float aiReachPointRange = 5f;
    [Tooltip("AI only: each target point is moved at random by up to this much on X and Z (world units), so the AI does not drive the exact same line.")]
    public float aiPointVariance = 3f;
    [Tooltip("AI only: angle to the target, in degrees, that gives full steering; a wider angle also makes the AI slow to AI Turn Speed.")]
    public float aiMaxTurn = 30f;
    [Tooltip("Runtime: the AI throttle, 0-1 (read only, set by the game).")]
    public float aiSpeedInput;

    [Header("AI Corners And Recovery (#DT-AI2)")]
    [Tooltip("AI only: a road point where the road turns more than this (degrees, between the way in and the way out) counts as a sharp corner, and the AI slows down before it.")]
    public float aiCornerAngle = 60f;
    [Tooltip("AI only: how far before a sharp corner it starts slowing down (world units).")]
    public float aiCornerBrakeDistance = 35f;
    [Tooltip("AI only: the speed (share of Max Speed) it slows to before the sharpest corners (150 degrees or more); a softer sharp corner allows more. Above it, it lets off the throttle.")]
    [Range(0.2f, 1f)] public float aiCornerSpeed = 0.45f;
    [Tooltip("AI only: when the next road point is this close and behind it (more than 100 degrees off its nose), it gives that point up and heads for the next one, so it never circles a point it cannot reach (world units).")]
    public float aiGiveUpPointRange = 14f;
    [Tooltip("AI only: seconds almost still (under 2 m/s) after which it is put back on the road (stuck on a wall or a rock). 0 = never.")]
    public float aiStuckSeconds = 3f;
    [Tooltip("AI only: how far below the lowest road point counts as fallen off the map; it is put back on the road. 0 = never.")]
    public float aiFallResetDepth = 30f;
    private float aiStuckTimer;
    private float aiFallResetY = float.NegativeInfinity;

    [Header("AI Walls (#DT-AI3)")]
    [Tooltip("AI only: it looks ahead with three rays (straight, and this many degrees to each side) for walls and cars, and steers away from what they hit.")]
    public float aiWhiskerAngle = 30f;
    [Tooltip("AI only: length of the straight ray at a stop (world units); it grows with speed (Ai Whisker Per Speed per m/s).")]
    public float aiWhiskerLength = 6f;
    [Tooltip("AI only: extra ray length per m/s of speed, so it sees a wall sooner when it is fast.")]
    public float aiWhiskerPerSpeed = 0.7f;
    [Tooltip("AI only: how hard it steers away from a wall the side rays hit (0-1 of full steering when the wall is right there).")]
    [Range(0f, 1f)] public float aiWhiskerSteer = 0.9f;
    [Tooltip("Runtime: the difficulty the computer car drives with now (DeltaTimeSettings > AI Difficulty, or the one picked in the pause / F2) (read only, set by the game).")]
    public DeltaTimeSettings.AIDifficulty aiDifficultyNow;
    [Tooltip("Runtime: AI speed multiplier, random 0.8-1.1 picked at Start (1 after a player car turns into AI) (read only, set by the game).")]
    public float aiSpeedMod;
    [Tooltip("AI only: drive strength; on the ground the push is AI throttle x this x AI Speed Mod x 1000 newtons.")]
    public float forwardAccel = 8f;
    [Tooltip("Not used by the code (the AI never reverses).")]
    public float reverseAccel = 4f;

    [Header("Speed & Torque")]
    [Tooltip("Top speed in m/s (the velocity is cut to it). Also scales steering, engine pitch, dust and the top-down camera distance. With rivals on, the RaceManager rubber band changes it during the race.")]
    public float maxSpeed = 30f;
    [Tooltip("Runtime: drive input x acceleration; on the ground the push is this x 1000 newtons (read only, set by the game).")]
    public float speedInput;
    [Tooltip("Player only: forward push; full stick forward on the ground = this x 1000 newtons.")]
    public float forwardAcceleration = 8f;
    [Tooltip("Player only: reverse push; full stick back on the ground = this x 1000 newtons.")]
    public float reverseAcceleration = 4f;
    [Tooltip("Runtime: steering, -1 (left) to 1 (right) (read only, set by the game).")]
    public float turnInput;
    [Tooltip("Turn rate in degrees per second at full steering and top speed; it scales with speed / Max Speed and only works on the ground while driving.")]
    public float turnStrength = 180f;

    [Header("Ground Check")]
    [Tooltip("Runtime: on when either ground ray hits the ground (read only, set by the game).")]
    public bool grounded;
    [Tooltip("Layers the two ground rays hit.")]
    public LayerMask groundLayer;
    [Tooltip("Start of the first ground ray, cast down from the car; the car leans to the ground under both rays.")]
    public Transform groundRayPoint;
    [Tooltip("Start of the second ground ray; its ground normal is averaged with the first one's to tilt the car.")]
    public Transform angleRayPoint;
    [Tooltip("Length of both ground rays in world units; longer = the car counts as grounded higher above the road.")]
    public float groundRayLength = 0.75f;

    [Header("Air Control")]
    [Tooltip("Rigidbody linear damping while on the ground (the Inspector value is used; 0 = no damping).")]
    public float dragOnGround;
    [Tooltip("Rigidbody linear damping while in the air.")]
    public float lowValueDrag = 0.1f;
    [Tooltip("Extra pull down while in the air: this x 100 newtons.")]
    public float gravityMod = 10f;

    [Header("Wheels")]
    [Tooltip("Front left wheel model, turned with the steering (its rest angle is 180 degrees).")]
    public Transform frontLeftWheel;
    [Tooltip("Front right wheel model, turned with the steering.")]
    public Transform frontRightWheel;
    [Tooltip("How far the front wheels turn at full steering, in degrees (visual only).")]
    public float maxWheelTurn = 25f;

    [Header("Dust Trail")]
    [Tooltip("Dust particle systems whose emission rate the car drives (the first one must be set: its rate is read at Start).")]
    public ParticleSystem[] dustTrail;
    [Tooltip("Dust particles per second while on the ground and steering hard or moving under half of Max Speed.")]
    public float maxEmission = 25f;
    [Tooltip("How fast the dust rate falls back to 0, in particles per second, per second.")]
    public float emissionFadeSpeed = 50f;
    [Tooltip("Runtime: current dust particles per second (read only, set by the game).")]
    public float emissionRate;

    [Header("Checkpoint & Laps")]
    [Tooltip("Runtime: index in RaceManager.allCheckpoints of the next lap gate to pass (read only, set by the game).")]
    public int nextCheckpoint;
    [Tooltip("Runtime: lap number, starting at 1 (read only, set by the game).")]
    public int currentLap = 1;
    [Tooltip("Runtime: seconds on the current lap (read only, set by the game).")]
    public float lapTime;
    [Tooltip("Runtime: best lap in seconds, 0 = none yet (read only, set by the game).")]
    public float bestLapTime;

    [Header("Reset To Track")]
    [Tooltip("Seconds after the start or a reset before the Rewired action \"Reset\" works again.")]
    public float resetCooldown = 2f;
    [Tooltip("Runtime: seconds left before Reset works again (read only, set by the game).")]
    public float resetCounter;

    [Header("Audio")]
    [Tooltip("Engine loop; its pitch goes from 1 (stopped) to 2.5 (top speed). Empty = no engine sound.")]
    public AudioSource engineSFX;
    [Tooltip("Skid sound: full volume while on the ground, steering hard and moving; otherwise it fades out. Empty = none.")]
    public AudioSource skidSoundSFX;
    [Tooltip("How fast the skid sound fades out, in volume (0-1) per second. 0 = it never fades.")]
    public float skidSFXFadeSpeed;

    [Header("Components")]
    [Tooltip("Runtime: the Rigidbody found in the children at Start (the sphere the car rides on); the car follows its position (read only, set by the game).")]
    public Rigidbody theRB;
    [Tooltip("Runtime: Rewired player 0, whose actions drive this car (read only, set by the game).")]
    public Player player;

    void Start()
    {
        theRB = GetComponentInChildren<Rigidbody>();

        // (2026-12-19 #DT-V1RB1) Was "== null", so the sphere never left the car and the ground drag was never read.
        if (theRB != null)
        {
            theRB.transform.parent = null;
            dragOnGround = theRB.linearDamping;
        }

        player = ReInput.players.GetPlayer(0);

        emissionRate = dustTrail[0].emission.rateOverTime.constant;

        if (isAI)
        {
            targetPoint = RaceManager.instance.allCheckpointsAI[currentTarget].transform.position;
            RandomiseAITarget();

            aiSpeedMod = Random.Range(.8f, 1.1f);
        }

        // (#DT-AI2) Fallen-off height: as the player's car (#DT-FALL1), from the lowest road point.
        if (aiFallResetDepth > 0f && RaceManager.instance != null && RaceManager.instance.allCheckpointsAI != null)
        {
            float lowest = float.PositiveInfinity;
            foreach (Checkpoint c in RaceManager.instance.allCheckpointsAI)
                if (c != null) lowest = Mathf.Min(lowest, c.transform.position.y);
            if (!float.IsInfinity(lowest)) aiFallResetY = lowest - aiFallResetDepth;
        }

        // (2026-12-19 #DT-AILAP1) Only the player's car writes the lap counter: the computer car (key I) set it back to 1.
        if (!isAI)
        {
            //UIManager.instance.lapCounterText.text = currentLap + "/" + RaceManager.instance.totalLaps;
            UIManager.instance.lapCounterText.text = currentLap.ToString();
        }

        resetCounter = resetCooldown;
    }

    // (2026-12-26 #DT-AIOFF1) The sphere that drives the car is on its own in the scene (Start): switched off with the F2 panel, the
    // computer car left it on the road, not seen, and the player's car could crash into it. It goes off and on with the car.
    void OnEnable() { SwitchSphere(true); }
    void OnDisable() { SwitchSphere(false); }

    void SwitchSphere(bool on)
    {
        if (theRB != null && !theRB.transform.IsChildOf(transform)) theRB.gameObject.SetActive(on);
    }

    void Update()
    {
        if (player.GetButton("Enable AI") && theAI != null)
        {
            theAI.SetActive(true);
        }

        if (!RaceManager.instance.isStarting)
        {
            lapTime += Time.deltaTime;

            if (!isAI)
            {
                var ts = System.TimeSpan.FromSeconds(lapTime);
                UIManager.instance.currentLapTimeText.text = string.Format("{0:00}:{1:00}.{2:000}", ts.Minutes, ts.Seconds, ts.Milliseconds);
                speedInput = 0;

                if (player.GetAxis("Vertical") > 0)
                {
                    speedInput = player.GetAxis("Vertical") * forwardAcceleration;
                }

                else if (player.GetAxis("Vertical") < 0)
                {
                    speedInput = player.GetAxis("Vertical") * reverseAcceleration;
                }

                /*else
                { 
                    theRB.transform.localPosition = Vector3.zero;
                    theRB.linearVelocity = Vector3.zero;
                }*/

                turnInput = player.GetAxis("Horizontal");

                /*if (player.GetAxis("Vertical") != 0)
                {
                    transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + new Vector3(0f, turnInput * turnStrength * Time.deltaTime * Mathf.Sign(speedInput) * (theRB.linearVelocity.magnitude / maxSpeed), 0f));
                }*/

                if (resetCounter > 0)
                {
                    resetCounter -= Time.deltaTime;
                }

                if (player.GetButton("Reset") && resetCounter <= 0)
                {
                    ResetToTrack();
                }
            }

            else
            {
                targetPoint.y = transform.position.y;

                if (Vector3.Distance(transform.position, targetPoint) < aiReachPointRange)
                {
                    SetNextAITarget();
                }

                Vector3 targetDir = targetPoint - transform.position;
                float angle = Vector3.Angle(targetDir, transform.forward);

                Vector3 localPos = transform.InverseTransformPoint(targetPoint);

                if (localPos.x < 0f)
                {
                    angle = -angle;
                }

                turnInput = Mathf.Clamp(angle / aiMaxTurn, -1f, 1f);

                // (#DT-AI2) The point is close and behind: give it up (it circled points inside its turning circle).
                float flatDist = new Vector2(targetDir.x, targetDir.z).magnitude;
                if (flatDist < aiGiveUpPointRange && Mathf.Abs(angle) > 100f)
                {
                    GameDiagnostics.Event("AI", "Gave up road point " + (currentTarget + 1) + " (close behind it)", this);
                    SetNextAITarget();
                }

                float throttle = Mathf.Abs(angle) < aiMaxTurn ? 1f : aiTurnSpeed;
                throttle = Mathf.Min(throttle, CornerThrottle(flatDist));
                throttle = Mathf.Min(throttle, AvoidWalls());   // #DT-AI3: steers away from walls, slows before one straight ahead
                aiSpeedInput = Mathf.MoveTowards(aiSpeedInput, throttle, aiAccelerateSpeed);

                AIRecovery();

                speedInput = aiSpeedInput * forwardAccel * aiSpeedMod * DifficultySpeed;
            }

            frontLeftWheel.localRotation = Quaternion.Euler(frontLeftWheel.localRotation.eulerAngles.x, (turnInput * maxWheelTurn) - 180, frontLeftWheel.localRotation.eulerAngles.z);
            //frontLeftWheel.localRotation = Quaternion.Euler(frontLeftWheel.localRotation.eulerAngles.x, (maxWheelTurn * turnInput) - 180, frontLeftWheel.localRotation.eulerAngles.z);

            frontRightWheel.localRotation = Quaternion.Euler(frontRightWheel.localRotation.eulerAngles.x, (turnInput * maxWheelTurn), frontRightWheel.localRotation.eulerAngles.z);
            //frontRightWheel.localRotation = Quaternion.Euler(frontRightWheel.localRotation.eulerAngles.x, (maxWheelTurn * turnInput), frontRightWheel.localRotation.eulerAngles.z);

            //transform.position = theRB.position;

            emissionRate = Mathf.MoveTowards(emissionRate, 0f, emissionFadeSpeed * Time.deltaTime);

            if (grounded && (Mathf.Abs(turnInput) > .5f || (theRB.linearVelocity.magnitude < maxSpeed * .5f && theRB.linearVelocity.magnitude != 0)))
            {
                emissionRate = maxEmission;
            }

            if (theRB.linearVelocity.magnitude < 0.5f)
            {
                emissionRate = 0f;
            }

            for (int i = 0; i < dustTrail.Length; i++)
            {
                var emissionModule = dustTrail[i].emission;
                emissionModule.rateOverTime = emissionRate;
            }

            if (engineSFX != null)
            {
                engineSFX.pitch = 1f + ((theRB.linearVelocity.magnitude / maxSpeed) * 1.5f);
            }

            if (skidSoundSFX != null)
            {
                if (grounded && Mathf.Abs(turnInput) > 0.5f && theRB.linearVelocity.magnitude >= .5f)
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

    public void LateUpdate()
    {
        // (2026-12-25 #DT-SMOOTH1) The sphere's Transform is where it is drawn between two physics steps (its Interpolate is on);
        // theRB.position only moves 50 times a second.
        transform.position = DeltaTimeSettings.SmoothMotionOn ? theRB.transform.position : theRB.position;
    }

    public void FixedUpdate()
    {
        if (DeltaTimeSettings.SmoothMotionOn) transform.position = theRB.position;   // (#DT-SMOOTH1) the ground rays start where the physics has the car
        grounded = false;

        RaycastHit hit;
        Vector3 normalTarget = Vector3.zero;

        if (Physics.Raycast(groundRayPoint.position, -transform.up, out hit, groundRayLength, groundLayer))
        {
            grounded = true;

            normalTarget = hit.normal;
        }

        if (Physics.Raycast(angleRayPoint.position, -transform.up, out hit, groundRayLength, groundLayer))
        {
            grounded = true;

            normalTarget = (normalTarget + hit.normal) / 2f;
        }

        //when on ground rotate to match the normal
        if (grounded)
        {
            transform.rotation = Quaternion.FromToRotation(transform.up, normalTarget) * transform.rotation;
        }

        //accelerates the car
        if (grounded)
        {
            theRB.linearDamping = dragOnGround;

            theRB.AddForce(transform.forward * speedInput * 1000f);
            //theRB.AddForce(transform.forward * speedInput * 1f);
        }

        else
        {
            theRB.linearDamping = lowValueDrag;

            theRB.AddForce(-Vector3.up * gravityMod * 100f);
        }

        float topSpeed = isAI ? maxSpeed * DifficultySpeed : maxSpeed;   // (#DT-AI3) the difficulty also moves its top speed
        if (theRB.linearVelocity.magnitude > topSpeed)
        {
            theRB.linearVelocity = theRB.linearVelocity.normalized * topSpeed;
        }

        if (grounded && speedInput != 0)
        {
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + new Vector3(0f, turnInput * turnStrength * Time.deltaTime * Mathf.Sign(speedInput) * (theRB.linearVelocity.magnitude / maxSpeed), 0f));
        }

        //transform.position = theRB.position;

        //Debug.Log("Magnitude: " + theRB.linearVelocity.magnitude);
        //Debug.Log("Linear Velocity: " + theRB.linearVelocity);
        //Debug.Log("Speed Input: " + speedInput);
    }

    void OnDrawGizmos()
    {
        if (groundRayPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(groundRayPoint.position, groundRayPoint.position - transform.up * groundRayLength);
        }
    }

    /// <param name="cpNumberAI">(2026-12-19 #DT-AIKEY1) The road-point number of the checkpoint (Checkpoint Number AI).
    /// The computer car compared its next road point with the lap-gate number, which is a different count, so it could
    /// stop following the road. -2 = not given (as before).</param>
    public void CheckpointHit(int cpNumber, int cpNumberAI = -2)
    {
        if (cpNumber == nextCheckpoint)
        {
            nextCheckpoint++;

            if (nextCheckpoint == RaceManager.instance.allCheckpoints.Length)
            {
                nextCheckpoint = 0;
                LapCompleted();
            }
        }

        if (isAI)
        {
            if ((cpNumberAI != -2 ? cpNumberAI : cpNumber) == currentTarget)
            {
                SetNextAITarget();
            }
        }
    }
    public void SetNextAITarget()
    {
        currentTarget++;
        if (currentTarget >= RaceManager.instance.allCheckpointsAI.Length)
        {
            currentTarget = 0;
        }

        targetPoint = RaceManager.instance.allCheckpointsAI[currentTarget].transform.position;
        RandomiseAITarget();
    }

    public void LapCompleted()
    {
        currentLap++;

        if (lapTime < bestLapTime || bestLapTime == 0)
        {
            bestLapTime = lapTime;
        }

        if (currentLap <= RaceManager.instance.totalLaps)
        {
            lapTime = 0f;

            if (!isAI)
            {
                var ts = System.TimeSpan.FromSeconds(bestLapTime);
                UIManager.instance.bestLapTimeText.text = string.Format("{0:00}:{1:00}.{2:000}", ts.Minutes, ts.Seconds, ts.Milliseconds);

                //UIManager.instance.lapCounterText.text = currentLap + "/" + RaceManager.instance.totalLaps;
                UIManager.instance.lapCounterText.text = currentLap.ToString();
            }
        }

        else
        {
            if (!isAI)
            {
                isAI = true;
                aiSpeedMod = 1f;

                // (#DT-AILAP1) The road points, as everywhere else the car drives itself (the lap gates are only 4).
                targetPoint = RaceManager.instance.allCheckpointsAI[currentTarget].transform.position;
                RandomiseAITarget();

                var ts = System.TimeSpan.FromSeconds(bestLapTime);
                UIManager.instance.bestLapTimeText.text = string.Format("{0:00}:{1:00}.{2:000}", ts.Minutes, ts.Seconds, ts.Milliseconds);

                RaceManager.instance.FinishRace();
            }
        }
    }

    /// <summary>(#DT-AI2) Throttle cap before a sharp corner: the sharper the road turns at the point it drives to,
    /// the slower it goes in (down to AI Corner Speed); above that speed it lets off the throttle. 1 = no corner near.</summary>
    float CornerThrottle(float distanceToPoint)
    {
        Checkpoint[] road = RaceManager.instance.allCheckpointsAI;
        if (road == null || road.Length < 3 || distanceToPoint > aiCornerBrakeDistance)
            return 1f;
        Vector3 here = road[currentTarget].transform.position;
        Vector3 before = road[(currentTarget - 1 + road.Length) % road.Length].transform.position;
        Vector3 after = road[(currentTarget + 1) % road.Length].transform.position;
        Vector3 wayIn = here - before; wayIn.y = 0f;
        Vector3 wayOut = after - here; wayOut.y = 0f;
        float corner = Vector3.Angle(wayIn, wayOut);
        if (corner < aiCornerAngle)
            return 1f;
        float sharp = Mathf.InverseLerp(aiCornerAngle, 150f, corner);
        float cornerSpeed = aiCornerSpeed * DifficultyCorner;   // (#DT-AI3) by difficulty
        float allowed = Mathf.Lerp(Mathf.Lerp(1f, cornerSpeed, 0.4f), cornerSpeed, sharp) * maxSpeed * DifficultySpeed;
        if (theRB.linearVelocity.magnitude > allowed)
            return 0f;                                  // too fast for it: off the throttle (the ground drag slows it)
        return Mathf.Lerp(aiTurnSpeed, 0.6f, sharp);
    }

    /// <summary>(#DT-AI2) Back on the road when stuck (almost still for AI Stuck Seconds) or fallen off the map.</summary>
    void AIRecovery()
    {
        if (UIManager.instance != null && UIManager.instance.isPaused)
            return;
        bool fell = transform.position.y < aiFallResetY;
        if (aiStuckSeconds > 0f && theRB.linearVelocity.magnitude < 2f)
            aiStuckTimer += Time.deltaTime;
        else
            aiStuckTimer = 0f;
        if (!fell && (aiStuckSeconds <= 0f || aiStuckTimer < aiStuckSeconds))
            return;
        aiStuckTimer = 0f;
        Checkpoint[] road = RaceManager.instance.allCheckpointsAI;
        Vector3 from = road[(currentTarget - 1 + road.Length) % road.Length].transform.position;
        Vector3 to = road[currentTarget].transform.position;
        Vector3 facing = to - from; facing.y = 0f;
        transform.position = from;
        if (facing.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(facing);
        theRB.transform.position = from;
        theRB.linearVelocity = Vector3.zero;
        theRB.angularVelocity = Vector3.zero;
        speedInput = 0f; turnInput = 0f; aiSpeedInput = 0f;
        targetPoint = to;
        RandomiseAITarget();
        GameDiagnostics.Event("AI", (fell ? "Fell off the map" : "Stuck for " + aiStuckSeconds + " s") + ": back on road point " + ((currentTarget - 1 + road.Length) % road.Length + 1) + ", facing point " + (currentTarget + 1), this);
    }

    /// <summary>(#DT-AI3) Difficulty: Easy = slower and careful in corners, Normal, Hard = faster and braver.</summary>
    float DifficultySpeed
    {
        get
        {
            aiDifficultyNow = DeltaTimeSettings.AIDifficultyNow;
            switch (aiDifficultyNow)
            {
                case DeltaTimeSettings.AIDifficulty.Easy: return 0.8f;
                case DeltaTimeSettings.AIDifficulty.Hard: return 1.08f;
                default: return 0.93f;
            }
        }
    }

    /// <summary>(#DT-AI3) Corner speed scale by difficulty (Easy goes into corners slower).</summary>
    float DifficultyCorner
    {
        get
        {
            switch (DeltaTimeSettings.AIDifficultyNow)
            {
                case DeltaTimeSettings.AIDifficulty.Easy: return 0.85f;
                case DeltaTimeSettings.AIDifficulty.Hard: return 1.15f;
                default: return 1f;
            }
        }
    }

    /// <summary>(#DT-AI3) Three rays ahead (straight and Ai Whisker Angle to each side), longer at speed, against walls,
    /// rocks and cars (not the floor: a surface facing up is ignored, as are triggers and its own sphere). A side ray that
    /// hits steers it the other way; the straight one slows it and steers to the freer side. Returns the throttle cap (1 = clear).</summary>
    float AvoidWalls()
    {
        float speed = theRB.linearVelocity.magnitude;
        float length = aiWhiskerLength + speed * aiWhiskerPerSpeed;
        Vector3 origin = transform.position + transform.up * 1f;
        Vector3 fwd = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        float left = Whisker(origin, Quaternion.AngleAxis(-aiWhiskerAngle, Vector3.up) * fwd, length * 0.8f);
        float right = Whisker(origin, Quaternion.AngleAxis(aiWhiskerAngle, Vector3.up) * fwd, length * 0.8f);
        float ahead = Whisker(origin, fwd, length);
        // closeness 0 (nothing) .. 1 (touching)
        float steer = (left - right) * aiWhiskerSteer;            // a wall on the left pushes right (+)
        float cap = 1f;
        if (ahead > 0f)
        {
            steer += (right > left ? -1f : 1f) * ahead * aiWhiskerSteer;
            cap = Mathf.Lerp(0.8f, 0.2f, ahead);
        }
        if (steer != 0f)
            turnInput = Mathf.Clamp(turnInput + steer, -1f, 1f);
        return cap;
    }

    /// <summary>How close a wall is along one ray: 0 = none within Length, 1 = right there.</summary>
    float Whisker(Vector3 origin, Vector3 dir, float length)
    {
        RaycastHit[] hits = Physics.RaycastAll(origin, dir, length, ~0, QueryTriggerInteraction.Ignore);
        float best = 0f;
        foreach (RaycastHit h in hits)
        {
            if (h.rigidbody == theRB || h.collider.transform.IsChildOf(transform)) continue;   // itself
            if (h.normal.y > 0.6f) continue;                                                   // the floor or a gentle slope
            best = Mathf.Max(best, 1f - h.distance / length);
        }
        return best;
    }

    public void RandomiseAITarget()
    {
        targetPoint += new Vector3(Random.Range(-aiPointVariance, aiPointVariance), 0f, Random.Range(-aiPointVariance, aiPointVariance));
    }

    public void ResetToTrack()
    {
        int pointToGoTo = nextCheckpoint - 1;
        if (pointToGoTo < 0)
        {
            pointToGoTo = RaceManager.instance.allCheckpoints.Length - 1;
        }

        transform.position = RaceManager.instance.allCheckpoints[pointToGoTo].transform.position;
        theRB.transform.position = transform.position;
        theRB.linearVelocity = Vector3.zero;

        speedInput = 0f;
        turnInput = 0f;

        resetCounter = resetCooldown;
    }

    public void SwitchToAI()
    {
        aiSpeedMod = 1f;
        targetPoint = RaceManager.instance.allCheckpointsAI[currentTarget].transform.position;
        RandomiseAITarget();
    }
}
