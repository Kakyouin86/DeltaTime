using Rewired;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Changes the view: the Rewired action "Camera Switcher" switches on the next object in Cameras and switches the
/// others off. Also holds the top-down camera and the Cinemachine camera for SeTarget / SeTargetV2 (no script calls
/// them now). In Stage 01 it is on "Camera Switcher & Sound Control", next to MusicSwitcher.
/// </summary>
public class CameraSwitcherV2 : MonoBehaviour
{
    public static CameraSwitcherV2 instance;
    [Header("Rewired")]
    [Tooltip("Rewired player whose \"Camera Switcher\" action changes the view (0 = the first player).")]
    public int playerId = 0;
    [Tooltip("Runtime: the Rewired player for Player Id, taken in Awake (read only, set by the game).")]
    public Player player;

    [Header("Cameras")]
    [Tooltip("Camera objects to cycle through: each press switches on the next one and switches off the rest (after the last comes the first).")]
    public GameObject[] cameras;
    [Tooltip("Index in Cameras of the view in use. It only changes on a press (nothing is switched at Start), so keep it matching the camera that is on in the scene.")]
    public int currentCam;
    [Tooltip("Top-down CameraController that SeTarget / SeTargetV2 point at a new car (only when it already follows one).")]
    public CameraController topDownCam;
    [Tooltip("Cinemachine camera that SeTarget / SeTargetV2 make follow and look at a new car.")]
    public CinemachineCamera cineCam;

    private void Awake()
    {
        instance = this;
        player = ReInput.players.GetPlayer(playerId);
    }

    void Start()
    {

    }

    void Update()
    {
        if (player.GetButtonDown("Camera Switcher"))
            NextCamera();
    }

    /// <summary>(#DT-KEYS1) The name of the camera in use, for the F2 button ("Follow", "Top Down": the object name without "Main Camera").</summary>
    public string CurrentName
    {
        get
        {
            if (cameras == null || cameras.Length == 0 || currentCam < 0 || currentCam >= cameras.Length || cameras[currentCam] == null)
                return "?";
            string n = cameras[currentCam].name;
            return n.StartsWith("Main Camera ") ? n.Substring("Main Camera ".Length) : n;
        }
    }

    /// <summary>Switches on the next camera of Cameras and off the rest (key C, and the F2 panel's Camera button, #DT-KEYS1).</summary>
    public void NextCamera()
    {
        if (cameras == null || cameras.Length == 0)
            return;
        {
            currentCam++;

            if (currentCam >= cameras.Length)
            {
                currentCam = 0;
            }

            for (int i = 0; i < cameras.Length; i++)
            {
                if (i == currentCam)
                {
                    cameras[i].SetActive(true);
                }
                else
                {
                    cameras[i].SetActive(false);
                }
            }
        }
    }

    public void SeTarget(CarController playerCar)
    {
        if (topDownCam.theCarController != null)
        {
            topDownCam.theCarController = playerCar;
            cineCam.Follow = playerCar.transform;
            cineCam.LookAt = playerCar.transform;
        }
    }

    public void SeTargetV2(CarControllerV2 playerCar)
    {
        if (topDownCam.theCarControllerV2 != null)
        {
            topDownCam.theCarControllerV2 = playerCar;
            cineCam.Follow = playerCar.transform;
            cineCam.LookAt = playerCar.transform;
        }
    }
}