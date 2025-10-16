using UnityEngine;

public class Rotate : MonoBehaviour
{
    public Vector3 RotateDirection;
    public float speed; 
    void Update()
    {
        transform.Rotate(RotateDirection * speed * Time.deltaTime);
    }
}
