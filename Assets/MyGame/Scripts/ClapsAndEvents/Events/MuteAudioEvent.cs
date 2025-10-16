using UnityEngine;
using System.Collections;

public class MuteAudioEvent : MonoBehaviour, IClapEvent
{
    public string eventName = "MuteAudio";   // ��� ������
    public float duration = 2f;

    private void Start()
    {
        ClapsManager.clapsManager.RegisterEvent(eventName, this);
    }

    public void Trigger()
    {
        StartCoroutine(DoMute());
    }

    private IEnumerator DoMute()
    {
        AudioListener.volume = 0;
        yield return new WaitForSeconds(duration);
        AudioListener.volume = 1;
    }
}
