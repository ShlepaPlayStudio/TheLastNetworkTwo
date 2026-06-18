using UnityEngine;

public class CamBobMob : MonoBehaviour
{
    [Header("ОБЯЗАТЕЛЬНО: Перетащи сюда Fixed Joystick из Canvas!")]
    public Joystick joystick;

    [Header("ОБЯЗАТЕЛЬНО: Перетащи сюда Игрока (player)!")]
    public CharacterController playerController;

    [Header("Настройки звуков шагов")]
    public AudioSource audioSource;
    public AudioClip[] grassFootsteps; 

    [Header("Настройки тряски")]
    public float bobSpeed = 14f;   
    public float bobAmount = 0.06f; 

    private float startHeight; 
    private float waveTimer = 0f; 
    private bool prevUnderZero = false; 
    private MobilePhysicsPlayer movementScript;

    void Start()
    {
        startHeight = transform.localPosition.y;

        if (playerController != null)
            movementScript = playerController.GetComponent<MobilePhysicsPlayer>();

        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (joystick == null) Debug.LogError("ОШИБКА: Забыл джойстик в CamBobMob!");
    }

    void Update()
    {
        if (joystick == null || playerController == null || movementScript == null) return;

        bool isJoystickMoving = joystick.Direction.sqrMagnitude > 0.01f;
        bool isKeyboardMoving = Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0;

        // Базовая высота с учетом приседания
        float currentBaseHeight = startHeight + movementScript.crouchOffset;

        if ((isJoystickMoving || isKeyboardMoving) && playerController.isGrounded)
        {
            float inputMagnitude = isJoystickMoving ? joystick.Direction.magnitude : 1f;
            waveTimer += Time.deltaTime * bobSpeed * inputMagnitude; 

            float sinValue = Mathf.Sin(waveTimer);
            float offset = sinValue * bobAmount; 

            // Приседание + Тряска шагов вместе
            transform.localPosition = new Vector3(transform.localPosition.x, currentBaseHeight + offset, transform.localPosition.z);

            if (sinValue < 0 && !prevUnderZero)
            {
                PlayRandomFootstep();
            }
            prevUnderZero = sinValue < 0;
        }
        else
        {
            waveTimer = 0f;
            prevUnderZero = false;
            // Плавно возвращаем к базовой высоте (приседания или стояния)
            float currentY = Mathf.Lerp(transform.localPosition.y, currentBaseHeight, Time.deltaTime * 10f);
            transform.localPosition = new Vector3(transform.localPosition.x, currentY, transform.localPosition.z);
        }
    }

    void PlayRandomFootstep()
    {
        if (audioSource == null || grassFootsteps == null || grassFootsteps.Length == 0) return;

        int randomIndex = Random.Range(0, grassFootsteps.Length);
        audioSource.PlayOneShot(grassFootsteps[randomIndex]);
    }
}
