using UnityEngine;
using System.Collections;

public class ToggleCameraEvent : MonoBehaviour, IClapEvent
{
    public string eventName = "CameraMove";   // ��� ������
    public CameraMove cameraMove;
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

        cameraMove.enabled = !cameraMove.enabled;

        yield break;
    }
}
