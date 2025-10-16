using UnityEngine;

public class LookingAt : MonoBehaviour
{
    public Transform target;
    public Vector3 offsetRotation; // в градусах, оффсет поворота

    void Update()
    {
        if (target == null) return;

        // направление до цели
        Vector3 dir = target.position - transform.position;

        // считаем поворот
        Quaternion lookRot = Quaternion.LookRotation(dir);

        // применяем оффсет (например, наклонить/повернуть)
        lookRot *= Quaternion.Euler(offsetRotation);

        // задаём объекту
        transform.rotation = lookRot;
    }
}
