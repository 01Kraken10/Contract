using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public Transform playerBody; // Игрок, к которому прикреплена камера
    public float mouseSensitivity = 100f;
    public float verticalLimit = 90f;   // Ограничение по вертикали (вверх-вниз)
    public float horizontalLimit = 90f; // Ограничение по горизонтали (влево-вправо)
    public Vector3 StartRotation;

    private float xRotation = 0f; // Угол по вертикали
    private float yRotation = 0f; // Угол по горизонтали
    
    public bool CanMove;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Скрыть и зафиксировать курсор
    }

    void Update()
    {
        if (!CanMove) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // --- Вертикальное вращение камеры ---
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalLimit, verticalLimit);

        // --- Горизонтальное вращение игрока ---
        yRotation += mouseX;
        yRotation = Mathf.Clamp(yRotation, StartRotation.y-horizontalLimit, StartRotation.y+horizontalLimit);

        // Применяем вращение
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.localRotation = Quaternion.Euler(0f, yRotation, 0f);
    }
}
