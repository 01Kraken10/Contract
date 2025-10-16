using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ClickerButton : MonoBehaviour
{
    public Text ClickerText;
    public AudioSource ButtonSound;
    public Transform rayOrigin;
    public string targetTag;
    public float rayDistance;
    public Animator ButtonCircle;
    int clickerCounter;
    void Update()
    {
        Vector3 direction = rayOrigin.forward;

        if (Physics.Raycast(rayOrigin.position, direction, out RaycastHit hit, rayDistance))
        {
            Debug.DrawRay(rayOrigin.position, direction * hit.distance, Color.red);

            if (hit.collider.CompareTag(targetTag) && Input.GetMouseButtonDown(0))
            {
                ButtonCircle.SetTrigger("Click");
            }
        }
    }
    public void Click()
    {
        ButtonSound.pitch = Random.Range(0.9f, 1.1f);
        ButtonSound.Play();
        clickerCounter++;
        ClickerText.text = clickerCounter.ToString() + "/9999";
    }
}
