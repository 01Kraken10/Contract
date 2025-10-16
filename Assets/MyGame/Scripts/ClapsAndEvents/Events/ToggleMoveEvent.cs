using UnityEngine;
using System.Collections;

public class ToggleMoveEvent : MonoBehaviour, IClapEvent
{
    public string eventName = "ToggleMove";   // ��� ������
    public PlayerMovement player;

    private void Start()
    {
        ClapsManager.clapsManager.RegisterEvent(eventName, this);
    }

    public void Trigger()
    {
        StartCoroutine(DoToggle());
    }

    private IEnumerator DoToggle()
    {
        yield return new WaitForSeconds(0.5f);

        player.enabled = !player.enabled;

        yield break;
    }
}
