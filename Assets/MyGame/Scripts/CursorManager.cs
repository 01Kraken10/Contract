using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public bool IsCursorLocked = true;
    public CameraMove cameraMove;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            IsCursorLocked = !IsCursorLocked;


        if(IsCursorLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            cameraMove.enabled = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            cameraMove.enabled = false;
        }
    }
}
