using UnityEngine;
using DG.Tweening;

public class FaceAnim : MonoBehaviour
{
    public bool DoAnim;
    private Animator animator;

    [Header("Стартовые значения")]
    public Vector3 StartScale;
    public Vector3 StartRotation;

    [Header("Настройки анимации возврата")]
    public float returnDuration = 0.5f; // время плавного возврата

    private Tween scaleTween;
    private Tween rotTween;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (DoAnim)
        {
            // включаем аниматор
            if (!animator.enabled)
            {
                animator.enabled = true;
                // отменяем твины, чтобы не мешали
                scaleTween?.Kill();
                rotTween?.Kill();
            }
        }
        else
        {
            if (animator.enabled)
            {
                animator.enabled = false;
                // плавно возвращаем в стартовые значения
                scaleTween = transform.DOScale(StartScale, returnDuration);
                rotTween = transform.DOLocalRotate(StartRotation, returnDuration);
            }
        }
    }
}
