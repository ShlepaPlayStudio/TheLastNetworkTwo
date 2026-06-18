using UnityEngine;

public class five : MonoBehaviour
{
    [Header("Ссылки на объекты")]
    [SerializeField] private GameObject objectInHand;   // Объект в руке игрока
    [SerializeField] private GameObject interactionText; // UI текст подсказки ИЛИ сама мобильная кнопка

    [Header("Настройки")]
    [SerializeField] private float interactRadius = 3.5f; // Дистанция взаимодействия

    private Transform playerTransform;
    private bool isNearPlayer = false; // Флаг: находится ли игрок достаточно близко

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

        // Расчет расстояния между предметом на земле и игроком
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= interactRadius)
        {
            isNearPlayer = true;

            // Автоматически показываем UI-подсказку или саму кнопку подбора
            if (interactionText != null && !interactionText.activeSelf)
            {
                interactionText.SetActive(true);
            }
        }
        else
        {
            isNearPlayer = false;

            // Прячем кнопку/подсказку, если игрок отошел слишком далеко
            if (interactionText != null && interactionText.activeSelf)
            {
                interactionText.SetActive(false);
            }
        }
    }

    // МЕТОД СТАЛ ПУБЛИЧНЫМ — вешаем его на UI-кнопку
    public void TryPickup()
    {
        // Предмет можно подобрать только если игрок стоит в радиусе взаимодействия
        if (isNearPlayer)
        {
            if (objectInHand != null) objectInHand.SetActive(true); // Включаем предмет в руке
            if (interactionText != null) interactionText.SetActive(false); // Прячем UI

            Destroy(gameObject); // Уничтожаем предмет на земле, на котором висит скрипт
        }
        else
        {
            Debug.Log("Не удается подобрать предмет: игрок слишком далеко.");
        }
    }
}
