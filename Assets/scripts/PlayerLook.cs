using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public float sensitivity = 2f;
    public Transform playerBody; // Ссылка на самого игрока (родительский объект)
    
    private float xRotation = 0f;

    void Start()
    {
        // Ограничиваем курсор окном и оставляем его видимым
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;

        // Замораживаем физическое вращение Rigidbody кодом для страховки
        if (playerBody.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.freezeRotation = true;
        }
    }

    void Update()
    {
        // Получаем движение мыши
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        // 1. ВЕРТИКАЛЬНОЕ ВРАЩЕНИЕ (Только камера)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        // Применяем вращение только по оси X к камере
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 2. ГОРИЗОНТАЛЬНОЕ ВРАЩЕНИЕ (Только тело игрока)
        // Поворачиваем тело вокруг оси Y на величину mouseX
        playerBody.Rotate(Vector3.up * mouseX);
    }
}