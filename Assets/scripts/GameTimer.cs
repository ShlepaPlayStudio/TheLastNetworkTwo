using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionTimer : MonoBehaviour
{
    private float timer = 0f;
    
    // Настройки
    public float targetHour = 6f; // Час, когда наступает телепорт
    public float realMinutesPerHour = 1f; // 1 час = 1 минута
    public string nextSceneName = "YourSceneName"; // Имя следующей сцены

    void Update()
    {
        timer += Time.deltaTime;

        // Считаем текущий час: каждые 60 секунд (1 минута) — это 1 час
        float currentHour = timer / (realMinutesPerHour * 60f);

        // Если наступило 6 утра
        if (currentHour >= targetHour)
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
