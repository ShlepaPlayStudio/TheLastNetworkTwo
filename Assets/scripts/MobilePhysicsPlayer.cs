using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MobilePhysicsPlayer : MonoBehaviour
{
    public CharacterController controller;
    public Transform playerCamera;
    public Joystick joystick;

    [Header("Настройки движения")]
    public float walkSpeed = 5f;
    public float gravity = -20f; // Четкая гравитация
    public float sensitivity = 0.15f;

    [Header("Настройки Прыжка")]
    public float jumpHeight = 2f; 

    [Header("Настройки Приседания")]
    public float crouchSpeed = 2.5f;   
    public float crouchCameraYOffset = -0.8f; 

    [HideInInspector] public float currentSpeed;
    [HideInInspector] public float crouchOffset; 

    private bool isCrouching = false;
    private float targetCrouchOffset = 0f;
    private float xRotation = 0f;
    
    private Vector3 finalMoveDirection = Vector3.zero; // Единственный вектор для движения
    private float verticalVelocity = 0f; // Вертикальная скорость (прыжок/гравитация)
    private int lookFingerId = -1;
    private bool jumpRequested = false;

    void Start()
    {
        currentSpeed = walkSpeed;
        crouchOffset = 0f;
    }

    void Update()
    {
        HandleInputBackup(); // Проверка клавиатуры для ПК-тестов
        HandleMovement();
        HandleLook();
        SmoothCrouch();
    }

    void HandleMovement()
    {
        // 1. Считаем горизонтальное движение от джойстика
        float x = joystick.Horizontal;
        float z = joystick.Vertical;
        Vector3 inputMove = transform.right * x + transform.forward * z;

        // Применяем текущую скорость ходьбы (или приседания)
        finalMoveDirection = inputMove * currentSpeed;

        // 2. Обрабатываем приземление и гравитацию
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0)
            {
                verticalVelocity = -2f; // Слегка прижимаем к земле, чтобы isGrounded не слетал
            }

            // 3. ПРЫЖОК: Сработает идеально, так как мы точно на земле
            if (jumpRequested)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpRequested = false;
            }
        }
        else
        {
            // Если в воздухе — плавно тянем вниз
            verticalVelocity += gravity * Time.deltaTime;
        }

        // 4. Объединяем горизонтальную скорость и прыжок в ОДИН вектор
        finalMoveDirection.y = verticalVelocity;

        // 5. ДВИГАЕМ СТРОГО ОДИН РАЗ ЗА КАДР
        controller.Move(finalMoveDirection * Time.deltaTime);
    }

    void HandleInputBackup()
    {
        // Бэкап для проверок в самом редакторе Unity через КЛАВИАТУРУ
        if (Input.GetKeyDown(KeyCode.Space)) Jump();
        if (Input.GetKeyDown(KeyCode.LeftControl)) ToggleCrouch();
    }

    void HandleLook()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            // Ограничиваем зону поворота камеры, чтобы она не перекрывала кнопки снизу
            if (touch.phase == TouchPhase.Began && touch.position.x > Screen.width / 2 && touch.position.y > Screen.height * 0.25f)
            {
                if (!EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    lookFingerId = touch.fingerId;
            }

            if (touch.phase == TouchPhase.Moved && touch.fingerId == lookFingerId)
            {
                float lookX = touch.deltaPosition.x * sensitivity;
                float lookY = touch.deltaPosition.y * sensitivity;

                xRotation -= lookY;
                xRotation = Mathf.Clamp(xRotation, -90f, 90f);

                playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
                transform.Rotate(Vector3.up * lookX);
            }

            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                if (touch.fingerId == lookFingerId) lookFingerId = -1;
            }
        }
    }

    void SmoothCrouch()
    {
        crouchOffset = Mathf.Lerp(crouchOffset, targetCrouchOffset, Time.deltaTime * 8f);
    }

    // --- ПУБЛИЧНЫЕ МЕТОДЫ ДЛЯ ТВОИХ КНОПОК UI ---
    public void Jump()
    {
        jumpRequested = true; 
    }

    public void ToggleCrouch()
    {
        isCrouching = !isCrouching;

        if (isCrouching)
        {
            targetCrouchOffset = crouchCameraYOffset;
            currentSpeed = crouchSpeed; 
        }
        else
        {
            targetCrouchOffset = 0f;
            currentSpeed = walkSpeed;  
        }
    }
}
