using UnityEngine;

public class four : MonoBehaviour
{
    [Header("Настройки взаимодействия")]
    [SerializeField] private float interactDistance = 5f; 
    
    private Camera playerCamera;
    private bool isLookingAtTarget = false; // Флаг: смотрит ли игрок на нужный объект

    private void Start()
    {
        playerCamera = Camera.main;
    }

    private void Update()
    {
        // Сбрасываем флаг каждый кадр
        isLookingAtTarget = false;

        if (playerCamera == null) return;

        // Создаем луч из центра экрана (куда направлен прицел)
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            // Проверяем: совпадает ли объект, на который мы смотрим, с объектом в синглтоне GameplayTimer
            if (GameplayTimer.Instance != null && GameplayTimer.Instance.objectToRemove == hit.collider.gameObject)
            {
                // Игрок смотрит точно на цель — разрешаем взаимодействие
                isLookingAtTarget = true;
            }
        }
    }

    // МЕТОД СТАЛ ПУБЛИЧНЫМ — вешаем его на мобильную UI-кнопку
    public void TryActivateTimer()
    {
        // Кнопка сработает только если игрок навел прицел на нужный объект
        if (isLookingAtTarget && GameplayTimer.Instance != null)
        {
            Debug.Log("<color=yellow>[Player] Кнопка нажата на объекте-активаторе!</color>");
            GameplayTimer.Instance.StartTimer();
        }
        else
        {
            Debug.Log("Взаимодействие невозможно: цель не в прицеле или GameplayTimer отсутствует.");
        }
    }
}
