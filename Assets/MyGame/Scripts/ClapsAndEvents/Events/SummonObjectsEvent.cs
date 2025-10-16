using UnityEngine;
using System.Collections;

public class SummonObjectsEvent : MonoBehaviour, IClapEvent
{
    public string eventName = "Summon";   // ��� ������
    public GameObject[] MyObject;
    public Transform[] SummonPosition;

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
            Instantiate(MyObject[i], SummonPosition[i].position, Quaternion.identity);
        }

        yield break;
    }
}
