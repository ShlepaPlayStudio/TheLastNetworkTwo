using UnityEngine;

public class CameraBobbing : MonoBehaviour
{
    [Header("ОБЯЗАТЕЛЬНО: Перетащи сюда Игрока из иерархии!")]
    public CharacterController playerController;

    [Header("Настройки (можно крутить в инспекторе)")]
    public float bobSpeed = 14f;   // Скорость шагов
    public float bobAmount = 0.1f;  // Сила тряски (увеличил, чтобы точно было видно!)

    private float startHeight; 
    private float waveTimer = 0f; 

    void Start()
    {
        // Запоминаем начальную высоту камеры
        startHeight = transform.localPosition.y;

        // Если забыл перетащить игрока, Unity сама напишет об этом в консоль красным!
        if (playerController == null)
        {
            Debug.LogError("КРИТИЧЕСКАЯ ОШИБКА: Ты не перетащил Игрока в поле Player Controller на Камере!");
        }
    }

    void Update()
    {
        if (playerController == null) return;

        // Проверяем нажатие клавиш WASD или стрелок
        bool isMoving = Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0;

        // Если игрок жмет кнопки И стоит на земле
        if (isMoving && playerController.isGrounded)
        {
            // Двигаем таймер тряски
            waveTimer += Time.deltaTime * bobSpeed; 

            // Считаем смещение по синусоиде
            float offset = Mathf.Sin(waveTimer) * bobAmount; 

            // Двигаем камеру вверх-вниз
            transform.localPosition = new Vector3(transform.localPosition.x, startHeight + offset, transform.localPosition.z);
        }
        else
        {
            // Если стоим — плавно возвращаем камеру на место
            waveTimer = 0f;
            float currentY = Mathf.Lerp(transform.localPosition.y, startHeight, Time.deltaTime * 10f);
            transform.localPosition = new Vector3(transform.localPosition.x, currentY, transform.localPosition.z);
        }
    }
}
