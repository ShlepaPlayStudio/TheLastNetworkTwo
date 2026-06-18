using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems; // Обязательно для работы с UI

public class TouchLook : MonoBehaviour, IDragHandler
{
    public Transform playerBody;  // Объект игрока (влево-вправо)
    public Transform cameraTransform; // Камера (вверх-вниз)
    public float sensitivity = 0.2f;

    private float xRotation = 0f;

    public void OnDrag(PointerEventData eventData)
    {
        // Получаем смещение пальца/мыши из eventData
        float mouseX = eventData.delta.x * sensitivity;
        float mouseY = eventData.delta.y * sensitivity;

        // Поворот по вертикали
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Поворот всего тела игрока по горизонтали
        playerBody.Rotate(Vector3.up * mouseX);
    }
}