using UnityEngine;
using TMPro; // Для работы с UI текстом
using UnityEngine.InputSystem; // ОБЯЗАТЕЛЬНО для Unity 6 (New Input System)

public class Unity6DistancePickup : MonoBehaviour
{
    [Header("Ссылки на объекты")]
    [SerializeField] private GameObject objectInHand;   // Объект в руке игрока
    [SerializeField] private GameObject interactionText; // UI текст подсказки

    [Header("Настройки")]
    [SerializeField] private float interactRadius = 3.5f; // Дистанция взаимодействия

    private Transform playerTransform;
    private bool isTextActive = false;

    private void Start()
    {
        // Находим игрока на сцене по тегу "Player"
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        // Расчет расстояния без использования физических триггеров
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= interactRadius)
        {
            // Показываем подсказку
            if (!isTextActive && interactionText != null)
            {
                interactionText.SetActive(true);
                isTextActive = true;
            }

            // Проверка нажатия кнопки "E" в Unity 6 (подходит для New Input System)
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                Pickup();
            }
        }
        else
        {
            // Прячем подсказку, если игрок отошел
            if (isTextActive && interactionText != null)
            {
                interactionText.SetActive(false);
                isTextActive = false;
            }
        }
    }

    private void Pickup()
    {
        if (objectInHand != null) objectInHand.SetActive(true);
        if (interactionText != null) interactionText.SetActive(false);

        Destroy(gameObject);
    }
}