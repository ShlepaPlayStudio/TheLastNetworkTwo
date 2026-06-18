using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameplayTimer : MonoBehaviour
{
    public static GameplayTimer Instance { get; private set; }

    [Header("UI элементы")]
    public TextMeshProUGUI timerText; 

    [Header("Настройки времени и движения")]
    public float timeRemaining = 60f; 
    public float fallSpeed = 20f;     

    [Header("Подмена объектов при нажатии E")]
    public GameObject objectToRemove; // Твой объект-активатор (исчезнет)
    public GameObject objectToSpawn;  // Объект, который появится

    [Header("Объекты и сцены при финале")]
    public GameObject loseObject; 
    public string loseSceneName;   
    public string winSceneName;    

    private bool isTimerRunning = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartTimer()
    {
        if (isTimerRunning) return; 

        // 1. Спокойно выключаем активатор. Код не умрет, ведь Канвас работает всегда!
        if (objectToRemove != null) objectToRemove.SetActive(false); 
        if (objectToSpawn != null) objectToSpawn.SetActive(true);

        // 2. Включаем текст на экране
        if (timerText != null)
        {
            timerText.gameObject.SetActive(true);
            timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
        }

        // 3. Запускаем часы
        isTimerRunning = true;
        
        Debug.Log("<color=green>[GameplayTimer] Отсчет успешно запущен на бессмертном Canvas!</color>");
    }

    private void Update()
    {
        if (!isTimerRunning) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            if (timerText != null)
            {
                timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
                // Стабильное движение UI-текста вниз по экрану
                timerText.rectTransform.anchoredPosition += Vector2.down * fallSpeed * Time.deltaTime;
            }
        }
        else
        {
            timeRemaining = 0;
            if (timerText != null) timerText.text = "0";
            TimeIsUp();
        }
    }

    private void TimeIsUp()
    {
        isTimerRunning = false;
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (loseObject != null) loseObject.SetActive(true); 
        Invoke("LoadLoseScene", 1f);
    }

    private void LoadLoseScene()
    {
        if (!string.IsNullOrEmpty(loseSceneName)) SceneManager.LoadScene(loseSceneName);
    }

    public void PlayerWon()
    {
        isTimerRunning = false;
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (!string.IsNullOrEmpty(winSceneName)) SceneManager.LoadScene(winSceneName);
    }
}