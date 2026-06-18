using UnityEngine;

public class PlayerDarknessAdapter : MonoBehaviour
{
    [Header("Компоненты")]
    [SerializeField] private Light playerEyesLight;     // Ссылка на Point Light игрока
    [SerializeField] private Camera playerCamera;       // Ссылка на камеру игрока

    [Header("Настройки Яркости (Intensity)")]
    [SerializeField] private float maxIntensity = 3.0f; // Максимальная яркость
    [SerializeField] private float chargeSpeed = 0.5f;  // Скорость привыкания к темноте

    [Header("Настройки Дальности/Ранга (Range)")]
    [SerializeField] private float maxRange = 15.0f;    // Максимальный радиус/ранг обзора в темноте
    [SerializeField] private float rangeSpeed = 2.0f;   // Скорость увеличения радиуса обзора

    [Header("Настройки Сброса/Ослепления")]
    [SerializeField] private float resetSpeed = 10.0f;  // Скорость ослепления (чем выше, тем быстрее темнеет)
    [SerializeField] private float lookDistance = 20.0f;// Дальность взгляда до блоков

    [Header("Состояние (Для тестов)")]
    public bool IsInDarkness = true;                   // Находится ли игрок в темноте

    private float currentIntensity = 0.0f;
    private float currentRange = 0.0f;

    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        // В начале игры зрение на нуле
        if (playerEyesLight != null)
        {
            playerEyesLight.intensity = 0f;
            playerEyesLight.range = 0f;
        }
    }

    void Update()
    {
        if (playerEyesLight == null || playerCamera == null) return;

        // 1. Проверяем, смотрит ли игрок на ослепляющий блок
        if (IsLookingAtBlindingBlock())
        {
            // Мгновенно (очень быстро) сбрасываем яркость и ранг до 0
            currentIntensity = Mathf.MoveTowards(currentIntensity, 0.0f, resetSpeed * Time.deltaTime);
            currentRange = Mathf.MoveTowards(currentRange, 0.0f, resetSpeed * 3f * Time.deltaTime);
        }
        // 2. Если игрок в темноте — глаза постепенно адаптируются
        else if (IsInDarkness)
        {
            currentIntensity = Mathf.MoveTowards(currentIntensity, maxIntensity, chargeSpeed * Time.deltaTime);
            currentRange = Mathf.MoveTowards(currentRange, maxRange, rangeSpeed * Time.deltaTime);
        }
        // 3. Если игрок вышел на свет — зрение плавно возвращается в норму
        else
        {
            currentIntensity = Mathf.MoveTowards(currentIntensity, 0.0f, chargeSpeed * Time.deltaTime);
            currentRange = Mathf.MoveTowards(currentRange, 0.0f, rangeSpeed * Time.deltaTime);
        }

        // Применяем новые параметры к лампочке игрока
        playerEyesLight.intensity = currentIntensity;
        playerEyesLight.range = currentRange;
    }

    // Проверка взгляда через Raycast
    private bool IsLookingAtBlindingBlock()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, lookDistance))
        {
            // Проверяем, есть ли на объекте, куда мы смотрим, скрипт BlindingBlock
            if (hit.collider.GetComponent<BlindingBlock>() != null)
            {
                return true; // Нашли блок, ослепляем!
            }
        }
        return false;
    }
}
