using UnityEngine;
using System.Collections;

public class PlayParticleEvent : MonoBehaviour, IClapEvent
{
    public string eventName = "PlayParticle";
    public ParticleSystem MyParticle;
    private void Start()
    {
        ClapsManager.clapsManager.RegisterEvent(eventName, this);
    }

    public void Trigger()
    {
        StartCoroutine(DoPlay());
    }

    private IEnumerator DoPlay()
    {
        yield return new WaitForSeconds(0.5f);

        MyParticle.Play();

        yield break;
    }
}
