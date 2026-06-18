using UnityEngine;

public class PlayerInteractionTwo : MonoBehaviour
{
    [Header("Настройки взаимодействия")]
    [SerializeField] private float interactDistance = 5f; 
    
    private Camera playerCamera;

    private void Start()
    {
        playerCamera = Camera.main;
    }

    private void Update()
    {
        if (playerCamera == null) return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            // Проверяем: совпадает ли объект, на который мы смотрим, с объектом удаления в таймере
            if (GameplayTimer.Instance != null && GameplayTimer.Instance.objectToRemove == hit.collider.gameObject)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    Debug.Log("<color=yellow>[Player] Нажата Е на объекте-активаторе!</color>");
                    GameplayTimer.Instance.StartTimer();
                }
            }
        }
    }
}