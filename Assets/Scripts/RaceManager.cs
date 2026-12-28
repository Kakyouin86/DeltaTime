using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Race rules for the stage: numbers the lap gates and the road points at Start, runs the start countdown (3, 2, 1,
/// GO) and, only while the old V1 player car and at least one computer car are on, the race position and the rubber
/// band, and ends the race after Total Laps (2026-12-19 #DT-RACEEND1: the results screen with the time). Other scripts
/// reach it through RaceManager.instance. In Stage 01 on "Race Manager".
/// </summary>
public class RaceManager : MonoBehaviour
{
    [Header("Checkpoint References")]
    public static RaceManager instance;
    [Tooltip("The lap gates in driving order. At Start each gets its place here as Checkpoint Number; a lap counts when the car has passed them all in order (on the last one). Reset puts the car back on the last gate passed.")]
    public Checkpoint[] allCheckpoints;
    [Tooltip("The road points in driving order that the computer car follows (the lap gates included). At Start each gets its place here as Checkpoint Number AI; those that are not lap gates get Checkpoint Number -1.")]
    public Checkpoint[] allCheckpointsAI;
    [Tooltip("(#DT-RACEEND1) Laps of the race: after the last one the race ends and the results screen shows the total time and the best lap, with Restart and Exit. The HUD shows lap/total. 0 = no end (a time trial: laps go on).")]
    [Min(0)] public int totalLaps = 3;
    [Tooltip("(#DT-RACEEND1) Runtime: on once the last lap is done; the car's controls and the clocks stop (read only, set by the game).")]
    public bool raceFinished;
    [Tooltip("(#DT-WIN1) Played once when the race is over (the win fanfare; through the mixer's SFX group, so the SFX slider sets it). Its clip is the one picked in Settings > Win Sound (#DT-WIN2).")]
    public AudioSource winSound;
    [Tooltip("(#DT-WIN1) Seconds the cars' engines (and skids) take to fade out when the race is over (real time).")]
    [Min(0.01f)] public float engineFadeSeconds = 1.5f;

    [Header("Position References")]
    [Tooltip("Old V1 player car used for the race position and the rubber band; both only run while it and at least one AI car are switched on.")]
    public CarController playerCar;
    [Tooltip("Runtime: the first active CarControllerV2 in the scene, found at Start (read only, set by the game).")]
    public CarControllerV2 playerCarV2;
    [Tooltip("Computer cars (V1) ranked against Player Car for the race position and slowed down or sped up by the rubber band.")]
    public List<CarController> allAICars = new List<CarController>();
    [Tooltip("Runtime: Player Car's race position, 1 = first (read only, set by the game).")]
    public int playerPosition;
    [Tooltip("Seconds between race position updates.")]
    public float timeBetweenPosCheck = 0.2f;
    [Tooltip("Runtime: seconds until the next race position update (read only, set by the game).")]
    public float posCheckCounter;

    [Header("Rubberband References")]
    [Tooltip("Base top speed in m/s that the rubber band moves the AI cars' Max Speed around.")]
    public float aiDefaultSpeed = 30f;
    [Tooltip("Base top speed in m/s that the rubber band moves Player Car's Max Speed around.")]
    public float playerDefaultSpeed = 30f;
    [Tooltip("Rubber band strength in m/s: with the player first, AI cars aim for base + this and the player for base - this; further back, AI cars get slower and the player faster, by up to this.")]
    public float rubberBandSpeedMod = 3.5f;
    [Tooltip("How fast the rubber band changes the top speeds, in m/s per second.")]
    public float rubBandAccel = 0.5f;

    [Header("Starting References")]
    [Tooltip("Runtime: on during the start countdown; the cars cannot drive and the lap clock waits (read only, set by the game).")]
    public bool isStarting;
    [Tooltip("Seconds each countdown number stays on screen.")]
    public float timeBetweenStartCount = 1f;
    [Tooltip("Runtime: seconds left on the current countdown number (read only, set by the game).")]
    public float startCounter;
    [Tooltip("Number the countdown starts from (3 = 3, 2, 1, then GO); it counts down during the start.")]
    public int countdownCurrent = 3;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        playerCarV2 = FindFirstObjectByType<CarControllerV2>();

        // (2026-12-19 #DT-GATES1) The computer cars' checkpoints share the tag and the trigger of the lap gates, and
        // their Checkpoint Number was 0: driving through any of the 22 of them counted as passing the finish line
        // gate, so R (reset) could send the car about 200 m ahead. They are not lap gates (-1); the four lap gates,
        // which are in both lists, get their numbers just below.
        for (int i = 0; i < allCheckpointsAI.Length; i++)
        {
            if (allCheckpointsAI[i] != null)
                allCheckpointsAI[i].checkpointNumber = -1;
        }

        for (int i = 0; i < allCheckpoints.Length; i++)
        {
            allCheckpoints[i].checkpointNumber = i;
        }

        for (int i = 0; i < allCheckpointsAI.Length; i++)
        {
            allCheckpointsAI[i].checkpointNumberAI = i;
        }

        isStarting = true;
        startCounter = timeBetweenStartCount;
        UIManager.instance.countDownText.text = countdownCurrent + "";
    }

    void Update()
    {
        if (isStarting)
        {
            startCounter -= Time.deltaTime;
            if (startCounter <= 0)
            {
                countdownCurrent--;
                startCounter = timeBetweenStartCount;

                UIManager.instance.countDownText.text = countdownCurrent + "";

                if (countdownCurrent == 0)
                {
                    isStarting = false;

                    UIManager.instance.countDownText.gameObject.SetActive(false);
                    UIManager.instance.goText.gameObject.SetActive(true);
                }
            }
        }

        else if (HasRivals())
        {
            posCheckCounter -= Time.deltaTime;

            if (posCheckCounter <= 0)
            {
                playerPosition = 1;

                foreach (CarController aiCar in allAICars)
                {
                    if (aiCar.currentLap > (playerCar.currentLap))
                    {
                        playerPosition++;
                    }

                    else if (aiCar.currentLap == playerCar.currentLap)
                    {
                        if (aiCar.nextCheckpoint > playerCar.nextCheckpoint)
                        {
                            playerPosition++;
                        }

                        else if (aiCar.nextCheckpoint == playerCar.nextCheckpoint)
                        {
                            if (Vector3.Distance(aiCar.transform.position, allCheckpoints[aiCar.nextCheckpoint].transform.position) < Vector3.Distance(playerCar.transform.position, allCheckpoints[aiCar.nextCheckpoint].transform.position))
                            {
                                playerPosition++;
                            }
                        }
                    }
                }

                posCheckCounter = timeBetweenPosCheck;

                UIManager.instance.positionText.text = playerPosition + "/" + (allAICars.Count + 1);
            }

            //manage rubber banding
            if (playerPosition == 1)
            {
                foreach (CarController aiCar in allAICars)
                {
                    aiCar.maxSpeed = Mathf.MoveTowards(aiCar.maxSpeed, aiDefaultSpeed + rubberBandSpeedMod, rubBandAccel * Time.deltaTime);
                }

                playerCar.maxSpeed = Mathf.MoveTowards(playerCar.maxSpeed, playerDefaultSpeed - rubberBandSpeedMod, rubBandAccel * Time.deltaTime);
            }

            else
            {
                foreach (CarController aiCar in allAICars)
                {
                    aiCar.maxSpeed = Mathf.MoveTowards(aiCar.maxSpeed, aiDefaultSpeed - (rubberBandSpeedMod * ((float)playerPosition / ((float)allAICars.Count + 1))), rubBandAccel * Time.deltaTime);
                }

                playerCar.maxSpeed = Mathf.MoveTowards(playerCar.maxSpeed, playerDefaultSpeed + (rubberBandSpeedMod * ((float)playerPosition / ((float)allAICars.Count + 1))), rubBandAccel * Time.deltaTime);
            }
        }
    }
 
    /// <summary>(2026-12-19 #DT-RIVALS1) The race position and the rubber band need the old player car and at least one
    /// computer car switched on. In this stage both are off (a time trial: the position display is hidden too), and
    /// this ran on the switched-off cars every frame.</summary>
    bool HasRivals()
    {
        if (playerCar == null || !playerCar.gameObject.activeInHierarchy)
            return false;
        foreach (CarController aiCar in allAICars)
            if (aiCar != null && aiCar.gameObject.activeInHierarchy)
                return true;
        return false;
    }

    /// <summary>(2026-12-19 #DT-RACEEND1) The race is over: the results screen with the player car's total time and best
    /// lap. It was empty (the race never ended).</summary>
    public void FinishRace()
    {
        if (raceFinished) return;
        raceFinished = true;

        float total = playerCarV2 != null ? playerCarV2.raceTime : 0f;
        float best = playerCarV2 != null ? playerCarV2.bestLapTime : 0f;
        GameDiagnostics.Event("Race", "Finished: " + totalLaps + " laps in " + total.ToString("F3") + " s, best lap " + best.ToString("F3") + " s", this);
        UIManager.instance.ShowResults(total, best);
        GameVibration.Play(playerCarV2 != null ? playerCarV2.playerId : 0, 0.5f, 0.3f);   // (2026-12-25 #VIBRATE1)
        if (winSound != null)   // (#DT-WIN1)
        {
            AudioClip pick = DeltaTimeSettings.WinSoundClip;   // (#DT-WIN2) the one picked in Settings
            if (pick != null) winSound.clip = pick;
            winSound.Play();
        }
        StartCoroutine(FadeEngines());   // (#DT-WIN2)
    }

    /// <summary>(2026-12-19 #DT-WIN2) Race over: every car's engine and skid fade to silence. The fade in the cars' own
    /// Update never ran (the player car's Update stops once the race is over), so the engine roared under the results.
    /// It runs after the cars' Update each frame, so a car that still sets its skid volume is held down too.</summary>
    System.Collections.IEnumerator FadeEngines()
    {
        var sources = new System.Collections.Generic.List<AudioSource>();
        var starts = new System.Collections.Generic.List<float>();
        foreach (CarControllerV2 car in FindObjectsByType<CarControllerV2>(FindObjectsSortMode.None))
        {
            if (car.engineSFX != null) sources.Add(car.engineSFX);
            if (car.skidSoundSFX != null) sources.Add(car.skidSoundSFX);
        }
        foreach (CarController car in FindObjectsByType<CarController>(FindObjectsSortMode.None))
        {
            if (car.engineSFX != null) sources.Add(car.engineSFX);
            if (car.skidSoundSFX != null) sources.Add(car.skidSoundSFX);
        }
        foreach (AudioSource s in sources) starts.Add(s.volume);
        float t = 0f;
        while (true)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(1f - t / engineFadeSeconds);
            for (int i = 0; i < sources.Count; i++)
            {
                if (sources[i] == null) continue;
                sources[i].volume = Mathf.Min(sources[i].volume, starts[i] * k);
                if (k <= 0f && sources[i].isPlaying) sources[i].Stop();
            }
            yield return null;
        }
    }

    /// <summary>(#DT-RACEEND1) Exit (results screen and pause): closes the game. The web build cannot close its page,
    /// so there it goes back to the start (the Osaka Studios logo). In the Editor it stops Play.
    /// (2026-12-25 #DT-EXITSFX1) It waits for the button's Confirm sound first: closing at once cut it.</summary>
    public void ExitRace()
    {
        if (leaving) return;   // a second press while the sound plays
        leaving = true;
        GameDiagnostics.Event("Race", "Exit", this);
        StartCoroutine(LeaveAfterConfirm());
    }

    private bool leaving;

    private System.Collections.IEnumerator LeaveAfterConfirm()
    {
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, UISounds.ConfirmSeconds - GameButtonPress.LastSeconds));   // (#MENU-BLINK1) the button blinked meanwhile
        Time.timeScale = 1f;
        AudioListener.pause = false;   // (#DT-PAUSE4)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
#else
        Application.Quit();
#endif
    }
}
