using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuTwo : MonoBehaviour
{
    public Button autosaveButton; // Ваша кнопка Continue

    void Start()
    {
        // Показываем кнопку Continue, только если сохранение вообще существует
        if (PlayerPrefs.GetInt("HasAutosave", 0) == 1)
        {
            autosaveButton.gameObject.SetActive(true);
        }
        else
        {
            autosaveButton.gameObject.SetActive(false);
        }
    }

    // Этот метод привяжите к кнопке CONTINUE (Продолжить)
    public void LoadAutosave()
    {
        // ВАЖНО: Ставим маркер, что мы хотим именно ЗАГРУЗИТЬ сохранение
        PlayerPrefs.SetInt("IsLoadingFromSave", 1);
        PlayerPrefs.Save();

        string sceneToLoad = PlayerPrefs.GetString("SavedScene");
        SceneManager.LoadScene(sceneToLoad);
    }

    // Этот метод привяжите к кнопке NEW GAME (Новая игра)
    public void StartNewGame()
    {
        // ВАЖНО: Говорим игре, что это новая игра и загружать координаты НЕ НАДО
        PlayerPrefs.SetInt("IsLoadingFromSave", 0);
        PlayerPrefs.Save();

        // Замените "Имя_Вашей_Сцены_Игры" на реальное название сцены первого уровня
        SceneManager.LoadScene("game"); 
    }
}