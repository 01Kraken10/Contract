using System.Collections.Generic;
using UnityEngine;

public class ClapsManager : MonoBehaviour
{
    public static ClapsManager clapsManager;
    AudioSource source;
    public AudioClip[] Claps;
    public float MinPitch, MaxPitch;

    public float ClapTime;
    float timer;

    private Dictionary<string, IClapEvent> events = new();
    private void Awake()
    {
        if (clapsManager == null)
        {
            clapsManager = this;
            source = GetComponent<AudioSource>();   
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if(ClapTime > 0)
        {
            timer += Time.deltaTime;
        }
        if(timer > ClapTime)
        {
            Clap();
            timer = 0f;
        }
    }

    public void Clap()
    {
        source.clip = Claps[Random.Range(0, Claps.Length)];
        source.pitch = Random.Range(MinPitch, MaxPitch);
        source.Play();
    }

    public void RegisterEvent(string name, IClapEvent clapEvent)
    {
        if (!events.ContainsKey(name))
            events.Add(name, clapEvent);
    }

    public void TriggerEvent(string name)
    {
        //Clap();
        if (events.TryGetValue(name, out var clapEvent))
        {
            clapEvent.Trigger();
        }
    }
}
