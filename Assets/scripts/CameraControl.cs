using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public float sensitivity = 2f;
    public Transform cameraTransform;
    private Rigidbody rb;
    private float xRotation = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Жесткая заморозка вращения кодом
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    void Update()
    {
        // ВРАЩЕНИЕ
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        // Вращаем камеру отдельно
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        // Вращаем тело отдельно через Rigidbody (так безопаснее)
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, mouseX, 0));
    }
    
    void FixedUpdate()
    {
        // Если вы двигаете игрока, делайте это ЗДЕСЬ через rb.velocity
        // Пример: rb.velocity = new Vector3(0, rb.velocity.y, 0); 
    }
}