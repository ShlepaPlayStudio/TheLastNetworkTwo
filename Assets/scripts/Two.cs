using UnityEngine;

public class Two : MonoBehaviour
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
    private bool canInteract = false; // Флаг: может ли игрок взаимодействовать прямо сейчас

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
        // Сбрасываем флаг доступности каждый кадр
        canInteract = false;

        if (playerTransform == null) return;

        // 1. Проверяем, держит ли игрок нужный предмет
        if (requiredItemInHand == null || !requiredItemInHand.activeSelf)
        {
            return; 
        }

        // 2. Считаем расстояние до игрока
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        // 3. Если игрок близко — разрешаем взаимодействие
        if (distance <= interactRadius)
        {
            canInteract = true;
        }
    }

    // МЕТОД СТАЛ ПУБЛИЧНЫМ — вешаем его на UI-кнопку
    public void TryInteract()
    {
        // Кнопка сработает только если игрок рядом и с нужным предметом
        if (canInteract)
        {
            ExecuteAction();
        }
        else
        {
            Debug.Log("Взаимодействие невозможно: далеко или нет предмета в руках.");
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
            // Если объект для удаления не указан, удаляем сам этот триггер
            Destroy(gameObject);
        }
    }
}
