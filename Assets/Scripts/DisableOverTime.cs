using UnityEngine;

/// <summary>
/// Switches its own object off a set time after it is switched on. In Stage 01 on the "Go" text that RaceManager
/// shows at the end of the start countdown.
/// </summary>
public class DisableOverTime : MonoBehaviour
{
    [Tooltip("Seconds (game time) the object stays on before it switches itself off. This value itself counts down and is not refilled, so switching the object on again later turns it off at once.")]
    public float timeToDisable = 1.5f;

    void Update()
    {
        timeToDisable -= Time.deltaTime;
        if(timeToDisable<= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
