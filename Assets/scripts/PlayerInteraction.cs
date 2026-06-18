using UnityEngine;
using UnityEngine.UI; // Обязательно для работы с текстом

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 3f; // Расстояние подбора
    public GameObject gunInHand;        // Объект пистолета в руках
    public GameObject helpText;         // Объект текста "Нажмите Е" на экране

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Постоянно проверяем, куда смотрит игрок
        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            if (hit.collider.CompareTag("Pickup"))
            {
                if (helpText != null) helpText.SetActive(true); // Показываем надпись

                if (Input.GetKeyDown(KeyCode.E))
                {
                    PickUp(hit.collider.gameObject);
                }
            }
            else
            {
                if (helpText != null) helpText.SetActive(false); // Прячем, если смотрим не туда
            }
        }
        else
        {
            if (helpText != null) helpText.SetActive(false); // Прячем, если смотрим в пустоту
        }
    }

    void PickUp(GameObject groundObject)
    {
        gunInHand.SetActive(true); // Пистолет в руках появляется
        Destroy(groundObject);      // Пистолет на земле исчезает
        if (helpText != null) helpText.SetActive(false);
    }
}