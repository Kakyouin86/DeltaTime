using System.Collections;
using UnityEngine;

/// <summary>(2026-12-19 #DT-UISFX1) Removes a menu sound's object when it has played (real time, so it also ends in the pause).</summary>
public class UISoundEnd : MonoBehaviour
{
    public void Begin(float seconds) { StartCoroutine(End(seconds)); }

    IEnumerator End(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        Destroy(gameObject);
    }
}
