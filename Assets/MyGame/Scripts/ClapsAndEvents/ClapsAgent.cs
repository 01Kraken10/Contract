using UnityEngine;

public class ClapsAgent : MonoBehaviour
{
    public void Clap(string EventName)
    {
        ClapsManager.clapsManager.TriggerEvent(EventName);
    }
}
