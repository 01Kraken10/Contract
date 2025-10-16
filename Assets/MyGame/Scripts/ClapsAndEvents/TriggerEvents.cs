using UnityEngine;
using System.Collections;

[System.Serializable]
public class TimedEvent
{
    public string eventName;
    public float delay;
    public bool DoClap;
}

public class TriggerEvents : MonoBehaviour
{
    public TimedEvent[] events; // массив ивентов

    private void Start()
    {
        if (events == null || events.Length == 0)
            return;

        StartCoroutine(EventRoutine());
    }

    private IEnumerator EventRoutine()
    {
        for (int i = 0; i < events.Length; i++)
        {
            yield return new WaitForSeconds(events[i].delay);
            
            if (!string.IsNullOrEmpty(events[i].eventName))
            {
                if(events[i].DoClap)
                    ClapsManager.clapsManager.Clap();
                Debug.Log($"[TimedEvents] Запускаем событие {events[i].eventName} на {events[i].delay} сек.");
                ClapsManager.clapsManager.TriggerEvent(events[i].eventName);
            }
        }
    }
}
