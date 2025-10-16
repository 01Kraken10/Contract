using UnityEngine;
using Unity.Cinemachine;
using Unity.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = 9.81f;
    public float bobMoveFrequency, bobMoveAmplitude;
    public float bobStandFrequency, bobStandAmplitude;
    public float bobDamping = 5f;
    public AudioSource footstepSource;
    public AudioClip[] footstepSounds;
    public float StepInterval = 1f;
    public Animator Anim;
    public float ChangeAnimSpeed;
    public bool CanMove;

    float nextStepTime;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private CinemachineBasicMultiChannelPerlin cinemachinePerlin;
    private float currentAmplitude = 0f;
    private float currentFrequency = 0f;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    float x, z;
    Vector3 move;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        // Получаем компонент из rig камеры
        cinemachinePerlin = cinemachineCamera.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>();

        if (cinemachinePerlin == null)
        {
            Debug.LogError("CinemachineBasicMultiChannelPerlin не найден. Убедись, что он добавлен в Rig камеры.");
        }
    }
    void Update()
    {
        // Проверка, на земле ли игрок
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Получаем ввод
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        move = transform.right * x + transform.forward * z;
        move = move.normalized;
        if(CanMove)
        {
            controller.Move(move * speed * Time.deltaTime);
        }

        // Применяем гравитацию
        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        //Анимация ходбы
        Anim.SetFloat("X_velocity", Mathf.Lerp(Anim.GetFloat("X_velocity"), x, ChangeAnimSpeed));
        Anim.SetFloat("Y_velocity", Mathf.Lerp(Anim.GetFloat("Y_velocity"), z, ChangeAnimSpeed));

        //Проигрываем звук шагов
        if (Time.time >= nextStepTime && move != Vector3.zero)
        {
            PlayFootstepSounds();
            nextStepTime = Time.time + StepInterval;
        }
    }
    void LateUpdate()
    {
        CameraBob();
    }
    void CameraBob()
    {
        float targetAmplitude = (move != Vector3.zero) ? bobMoveAmplitude : bobStandAmplitude;
        float targetFrequency = (move != Vector3.zero) ? bobMoveFrequency : bobStandFrequency;

        currentAmplitude = Mathf.Lerp(currentAmplitude, targetAmplitude, Time.deltaTime * bobDamping);
        currentFrequency = Mathf.Lerp(currentFrequency, targetFrequency, Time.deltaTime * bobDamping);

        cinemachinePerlin.AmplitudeGain = currentAmplitude;
        cinemachinePerlin.FrequencyGain = currentFrequency;
    }
    void PlayFootstepSounds()
    {
        footstepSource.PlayOneShot(footstepSounds[Random.Range(0, footstepSounds.Length)]);
    }
}
