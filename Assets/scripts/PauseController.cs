using UnityEngine;

public class PauseController : MonoBehaviour
{
    // Сюда в инспекторе нужно будет перетащить панель PauseMenu
    public GameObject pauseMenu; 
    private bool isPaused = false;

    void Update()
    {
        // Проверяем нажатие Esc
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false); // Прячем меню
        Time.timeScale = 1f;        // Запускаем время
        isPaused = false;
        
        // Разблокируем курсор (если у вас шутер)
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
    }

    void PauseGame()
    {
        pauseMenu.SetActive(true);  // Показываем меню
        Time.timeScale = 0f;        // Ставим игру на паузу (замораживаем время)
        isPaused = true;

        // Показываем курсор, чтобы нажать кнопки
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}