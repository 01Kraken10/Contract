using UnityEngine;

public class Radio : MonoBehaviour
{
    [Header("Ray settings")]
    public Transform rayOrigin;          // ����� ������ ������� ��� (��������, ������ ��� ������ ������)
    public Vector3 rayDirection = Vector3.forward; // ����������� (�� ��������� �����)
    public float rayDistance = 10f;      // ��������� ����

    [Header("Music")]
    public AudioSource[] AllMusic;
    public int MusicIndex;

    [Header("Cooldown")]
    public float clickCooldown = 1f;     // �������� ����� �������
    private float lastClickTime;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= lastClickTime + clickCooldown)
        {
            ShootRay();
        }
    }

    private void ShootRay()
    {
        if (rayOrigin == null)
        {
            rayOrigin = Camera.main.transform; // ���� �� ������� �������, ���� ������
        }

        Ray ray = new Ray(rayOrigin.position, rayOrigin.TransformDirection(rayDirection));
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            if (hit.collider.CompareTag("Radio"))
            {
                Animator anim = hit.collider.GetComponent<Animator>();
                if (anim != null)
                {
                    anim.SetTrigger("Click");

                    if(MusicIndex < AllMusic.Length - 1)
                        MusicIndex++;
                    else
                        MusicIndex = 0;

                    Invoke(nameof(SetMusic), 0.5f);
                }

                lastClickTime = Time.time; // ����� ��������
            }
        }
    }

    void SetMusic()
    {
        for (int i = 0; i < AllMusic.Length; i++)
        {
            AllMusic[i].mute = true;
        }
        AllMusic[MusicIndex].Play();
        AllMusic[MusicIndex].mute = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (rayOrigin != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(rayOrigin.position, rayOrigin.TransformDirection(rayDirection) * rayDistance);
        }
    }
}
