using UnityEngine;

public class SetCubePosition : MonoBehaviour
{
    public Vector3 Position;
    public Vector3 Scale;
    void LateUpdate()
    {
        transform.localScale = Scale;
        transform.position = Position;
    }
}
