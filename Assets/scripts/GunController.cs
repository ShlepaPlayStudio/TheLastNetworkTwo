using UnityEngine;
using System.Collections;

public class GunController : MonoBehaviour
{
    [Header("Настройки луча")]
    public float range = 100f; 
    public string targetTag = "Target";

    [Header("Настройки вспышки (свет)")]
    public Light flashLight; 
    public float flashTime = 0.1f; // Увеличили для видимости

    void Update()
    {
        // Выстрел на ЛКМ
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // 1. Вспышка света (через включение объекта - так надежнее)
        if (flashLight != null)
        {
            StartCoroutine(FlashRoutine());
        }

        // 2. Создаем луч
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            // --- ВАРИАНТ А: Обычное удаление по тегу ---
            if (hit.transform.CompareTag(targetTag))
            {
                Destroy(hit.transform.gameObject);
                Debug.Log("Удален блок с тегом Target");
            }

            // --- ВАРИАНТ Б: Вторая разновидность (Связанные объекты) ---
            // Ищем на объекте скрипт TargetTrigger
            TargetTrigger trigger = hit.transform.GetComponent<TargetTrigger>();
            
            if (trigger != null)
            {
                trigger.ActivateTrigger(); // Удаляет тот объект, который привязан в инспекторе мишени
                Debug.Log("Активирована спец-мишень");
            }
        }
    }

    IEnumerator FlashRoutine()
    {
        // Включаем сам объект света (чтобы точно работало)
        flashLight.gameObject.SetActive(true);
        flashLight.enabled = true;
        
        yield return new WaitForSeconds(flashTime);
        
        flashLight.enabled = false;
        flashLight.gameObject.SetActive(false);
    }
}