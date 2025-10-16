using UnityEngine;
using System.Collections;

public class HeadGestureAnswer : MonoBehaviour
{
    [Header("References")]
    public Transform playerRoot;    // объект персонажа (вращается по Y)
    public Transform playerCamera;  // камера (вращается по X)

    [Header("Settings")]
    public float threshold = 20f;   // порог отклонения в градусах
    public float resetDelay = 1f;   // задержка перед новым жестом

    private float neutralPitch;     // нейтральный угол камеры (X)
    private float neutralYaw;       // нейтральный угол персонажа (Y)
    private bool gestureLocked = false;

    void Start()
    {
        neutralPitch = playerCamera.localEulerAngles.x;
        neutralYaw = playerRoot.eulerAngles.y;
    }

    void Update()
    {
        if (gestureLocked) return;

        if (Input.GetKeyDown(KeyCode.L))
        {
            StartCoroutine(ResetGesture());
        }

            float pitch = Mathf.DeltaAngle(neutralPitch, playerCamera.localEulerAngles.x); // вверх/вниз
        float yaw = Mathf.DeltaAngle(neutralYaw, playerRoot.eulerAngles.y);          // влево/вправо

        // --- Кивок "ДА" ---
        if (Mathf.Abs(pitch) > threshold && Mathf.Abs(pitch) > Mathf.Abs(yaw))
        {
            Debug.Log("Игрок кивнул = ДА");
            //StartCoroutine(ResetGesture());
        }
        // --- Поворот "НЕТ" ---
        else if (Mathf.Abs(yaw) > threshold && Mathf.Abs(yaw) > Mathf.Abs(pitch))
        {
            Debug.Log("Игрок покачал головой = НЕТ");
            //StartCoroutine(ResetGesture());
        }
    }

    private IEnumerator ResetGesture()
    {
        gestureLocked = true;
        //yield return new WaitForSeconds(resetDelay);
        yield return null;

        // Обновляем нейтральное положение (чтобы не требовалось возвращаться строго в центр)
        neutralPitch = playerCamera.localEulerAngles.x;
        neutralYaw = playerRoot.eulerAngles.y;

        gestureLocked = false;
    }
}
