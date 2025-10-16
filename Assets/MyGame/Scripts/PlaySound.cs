using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public AudioSource audioSource;
    public float MinPitch, MaxPitch;
    
    public void Play()
    {
        float RandomPitch = Random.Range(MinPitch, MaxPitch);
        audioSource.pitch = RandomPitch;
        audioSource.Play();
    }
}
