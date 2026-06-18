using UnityEngine;
using System.Collections;

public class GunControllerTwo : MonoBehaviour
{
    [Header("Настройки луча")]
    public float range = 100f; 
    public string targetTag = "Target";

    [Header("Настройки вспышки (свет)")]
    public Light flashLight; 
    public float flashTime = 0.1f;

    // МЕТОД СТАЛ ПУБЛИЧНЫМ — теперь его видит UI-кнопка
    public void Shoot()
    {
        // 1. Вспышка света
        if (flashLight != null)
        {
            StartCoroutine(FlashRoutine());
        }

        // 2. Создаем луч из центра экрана
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            // Вариант А: Удаление по тегу
            if (hit.transform.CompareTag(targetTag))
            {
                Destroy(hit.transform.gameObject);
                Debug.Log("Удален блок с тегом Target");
            }

            // Вариант Б: Связанные объекты через триггер
            TargetTrigger trigger = hit.transform.GetComponent<TargetTrigger>();
            if (trigger != null)
            {
                trigger.ActivateTrigger();
                Debug.Log("Активирована спец-мишень");
            }
        }
    }

    IEnumerator FlashRoutine()
    {
        flashLight.gameObject.SetActive(true);
        flashLight.enabled = true;
        
        yield return new WaitForSeconds(flashTime);
        
        flashLight.enabled = false;
        flashLight.gameObject.SetActive(false);
    }
}
