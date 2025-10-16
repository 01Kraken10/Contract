using UnityEngine;
using System.Collections;

public class SetActiveSomething : MonoBehaviour, IClapEvent
{
    public string eventName = "SetActive";   // ��� ������
    public GameObject[] MyObject;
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

        for (int i = 0; i < MyObject.Length; i++)
            {
                MyObject[i].SetActive(!MyObject[i].activeSelf);
            }

        yield break;
    }
}
