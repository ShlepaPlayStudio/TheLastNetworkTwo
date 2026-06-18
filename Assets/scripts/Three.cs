using UnityEngine;

public class Three : MonoBehaviour
{
    public float interactDistance = 3f; // Расстояние подбора
    public GameObject gunInHand;        // Объект пистолета в руках
    public GameObject helpText;         // Объект текста "Нажмите Е" или сама UI-кнопка подбора

    private GameObject currentPickupObject; // Ссылка на предмет, на который сейчас смотрит игрок

    void Update()
    {
        // Направляем луч вперед из позиции объекта (например, камеры игрока)
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Постоянно проверяем, куда смотрит игрок
        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            if (hit.collider.CompareTag("Pickup"))
            {
                // Запоминаем объект, на который смотрим
                currentPickupObject = hit.collider.gameObject;

                // Показываем UI-кнопку или подсказку на экране
                if (helpText != null) helpText.SetActive(true); 
            }
            else
            {
                ClearSelection();
            }
        }
        else
        {
            ClearSelection();
        }
    }

    private void ClearSelection()
    {
        currentPickupObject = null;
        // Прячем кнопку/подсказку, если игрок отвел взгляд или отошел
        if (helpText != null) helpText.SetActive(false); 
    }

    // МЕТОД СТАЛ ПУБЛИЧНЫМ — вешаем его на UI-кнопку подбора
    public void TryPickUp()
    {
        // Подбираем только если в этот момент мы смотрим на предмет с нужным тегом
        if (currentPickupObject != null)
        {
            gunInHand.SetActive(true); // Пистолет в руках появляется
            Destroy(currentPickupObject); // Пистолет на земле исчезает
            ClearSelection(); // Сбрасываем ссылки и прячем интерфейс
        }
    }
}
