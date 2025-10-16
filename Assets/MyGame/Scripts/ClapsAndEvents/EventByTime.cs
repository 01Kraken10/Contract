using UnityEngine;
using System.Collections;

public class EventByTime : MonoBehaviour
{
    public string[] eventNames;
    public float[] eventTimes;

    private void Start()
    {
        if (eventNames.Length != eventTimes.Length)
        {
            return;
        }

        StartCoroutine(EventRoutine());
    }

    private IEnumerator EventRoutine()
    {
        for (int i = 0; i < eventNames.Length; i++)
        {
            yield return new WaitForSeconds(eventTimes[i]);
            
            ClapsManager.clapsManager.TriggerEvent(eventNames[i]); //  
        }
    }
}
