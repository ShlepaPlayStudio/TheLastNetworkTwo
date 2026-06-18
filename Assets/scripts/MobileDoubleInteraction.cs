using UnityEngine;
using UnityEngine.InputSystem; // Для Unity 6 (New Input System)

public class MobileDoubleInteraction : MonoBehaviour
{
    [Header("Проверка предмета")]
    [SerializeField] private GameObject requiredItemInHand; // Предмет, который должен быть в руках игрока

    [Header("Что включится (Активация двух объектов)")]
    [SerializeField] private GameObject objectToActivate1;   // Первый объект
    [SerializeField] private GameObject objectToActivate2;   // Второй объект

    [Header("Что удалится")]
    [SerializeField] private GameObject objectToDestroy;    // Объект, который исчезнет

    [Header("Настройки")]
    [SerializeField] private float interactRadius = 3f;      // Дистанция взаимодействия

    private Transform playerTransform;

    private void Start()
    {
        // Автоматически находим игрока по тегу Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        // 1. Проверяем, держит ли игрок нужный предмет прямо сейчас
        if (requiredItemInHand == null || !requiredItemInHand.activeSelf)
        {
            return; // Если предмета нет в руках, код дальше не выполняется
        }

        // 2. Считаем расстояние до игрока
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        // 3. Если игрок подошел близко
        if (distance <= interactRadius)
        {
            // 4. Проверяем нажатие на "E" (код оптимизирован под Unity 6)
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                ExecuteAction();
            }
        }
    }

    private void ExecuteAction()
    {
        // Включаем первый объект
        if (objectToActivate1 != null)
        {
            objectToActivate1.SetActive(true);
        }

        // Включаем второй объект
        if (objectToActivate2 != null)
        {
            objectToActivate2.SetActive(true);
        }

        // Удаляем объект, который должен исчезнуть
        if (objectToDestroy != null)
        {
            Destroy(objectToDestroy);
        }
        else
        {
            // Если объект для удаления не указан, удаляем сам этот триггер взаимодействия
            Destroy(gameObject);
        }
    }
}